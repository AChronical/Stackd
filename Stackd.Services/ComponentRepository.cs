using Stackd.Entities;
using System.Text.Json;

namespace Stackd.Services
{
    /// <summary>
    /// Author: AC 991786295
    /// Implements the component methods called by the controller, so the controller never touches the database directly.
    /// Each list (pros/cons, links, tags, dependencies) is its own query by ComponentId.
    /// </summary>
    public class ComponentRepository : IComponentServices
    {
        /// <summary>The database context.</summary>
        private readonly StackdDb _context;

        /// <summary>The external LLM (Gemini in production), injected so it can be swapped or faked.</summary>
        private readonly ILlmServices _llm;

        /// <summary>
        /// Constructor injection of the database context and the LLM service.
        /// </summary>
        /// <param name="context">The shared database context.</param>
        /// <param name="llm">The LLM used by "Ask an LLM".</param>
        public ComponentRepository(StackdDb context, ILlmServices llm)
        {
            _context = context;
            _llm = llm;
        }

        /// <summary>
        /// "Ask an LLM": sends the project description plus every component's id, name and description to the LLM,
        /// then turns the ids it picks back into real database components.
        /// </summary>
        /// <param name="description">What the user wants to build.</param>
        /// <returns>The suggested approaches (3-4), each with its components and a reason for each.</returns>
        public async Task<List<StackSuggestion>> SuggestStacksAsync(string description)
        {
            //the database context the LLM gets: one line per component, "id | name | description"
            var components = _context.Components.OrderBy(c => c.Id).ToList();
            var catalog = string.Join("\n", components.Select(c => $"{c.Id} | {c.Name} | {c.Description}"));

            var prompt = $"""
                You are helping a developer choose a tech stack. Their project:
                {description}

                Suggest 3 to 4 different approaches. Build every approach ONLY from components in this catalog (id | name | description):
                {catalog}

                For each approach, write a one-sentence summary. For each component it uses, give the component's id
                and a short reason why it is in this approach for this specific project.
                """;

            //forces the answer into exactly this shape: [ { summary, components: [ { id, reason } ] } ]
            var schema = new
            {
                type = "ARRAY",
                items = new
                {
                    type = "OBJECT",
                    properties = new
                    {
                        summary = new { type = "STRING" },
                        components = new
                        {
                            type = "ARRAY",
                            items = new
                            {
                                type = "OBJECT",
                                properties = new
                                {
                                    id = new { type = "INTEGER" },
                                    reason = new { type = "STRING" }
                                },
                                required = new[] { "id", "reason" }
                            }
                        }
                    },
                    required = new[] { "summary", "components" }
                }
            };

            var answer = await _llm.GenerateJsonAsync(prompt, schema);
            var approaches = JsonSerializer.Deserialize<List<LlmApproach>>(answer,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

            //turn the ids back into real database components; ids the LLM made up are dropped
            var byId = components.ToDictionary(c => c.Id);
            return approaches.Select(a => new StackSuggestion
            {
                Summary = a.Summary,
                Components = a.Components
                    .Where(p => byId.ContainsKey(p.Id))
                    .Select(p => new SuggestedComponent { Component = byId[p.Id], Reason = p.Reason })
                    .ToList()
            }).ToList();
        }

        /// <summary>The raw shape of one approach in the LLM's answer, before ids are swapped for components.</summary>
        private class LlmApproach
        {
            /// <summary>One-sentence summary of the approach.</summary>
            public string Summary { get; set; } = string.Empty;

            /// <summary>The components picked for this approach.</summary>
            public List<LlmPick> Components { get; set; } = new();
        }

        /// <summary>One component the LLM picked, by database id.</summary>
        private class LlmPick
        {
            /// <summary>The component's database id.</summary>
            public int Id { get; set; }

            /// <summary>Why the component is in this approach.</summary>
            public string Reason { get; set; } = string.Empty;
        }

        /// <summary>
        /// Returns every component, sorted by name.
        /// </summary>
        public IEnumerable<Component> GetComponents()
        {
            return _context.Components.OrderBy(c => c.Name).ToList();
        }

        /// <summary>
        /// Returns one component, or null if the id doesn't exist.
        /// </summary>
        public Component? GetComponentById(int componentId)
        {
            return _context.Components.FirstOrDefault(c => c.Id == componentId);
        }

        /// <summary>
        /// Returns a component's pros and cons.
        /// </summary>
        public IEnumerable<ComponentProCon> GetProsCons(int componentId)
        {
            return _context.ComponentProCons.Where(p => p.ComponentId == componentId).ToList();
        }

        /// <summary>
        /// Returns a component's documentation and popular project links.
        /// </summary>
        public IEnumerable<ComponentLink> GetLinks(int componentId)
        {
            return _context.ComponentLinks.Where(l => l.ComponentId == componentId).ToList();
        }

        /// <summary>
        /// Returns the tags a component has, through the ComponentTag join table.
        /// </summary>
        public IEnumerable<Tag> GetTags(int componentId)
        {
            //go through the ComponentTag link table to reach the shared Tag rows
            return _context.ComponentTags
                .Where(ct => ct.ComponentId == componentId)
                .Select(ct => ct.Tag!)
                .ToList();
        }

        /// <summary>
        /// Returns the components this component depends on.
        /// </summary>
        public IEnumerable<Component> GetDependencies(int componentId)
        {
            //go through the ComponentDependency table to reach the components it depends on
            return _context.ComponentDependencies
                .Where(d => d.ComponentId == componentId)
                .Select(d => d.DependsOnComponent!)
                .ToList();
        }

        /// <summary>
        /// Returns every tag, sorted by name.
        /// </summary>
        public IEnumerable<Tag> GetAllTags()
        {
            return _context.Tags.OrderBy(t => t.Name).ToList();
        }

        /// <summary>
        /// Returns the components that depend on this one ("Used by").
        /// </summary>
        public IEnumerable<Component> GetDependents(int componentId)
        {
            //same table as GetDependencies, read the other way around
            return _context.ComponentDependencies
                .Where(d => d.DependsOnComponentId == componentId)
                .Select(d => d.Component!)
                .OrderBy(c => c.Name)
                .ToList();
        }

        /// <summary>
        /// Returns every distinct component type.
        /// </summary>
        public IEnumerable<string> GetComponentTypes()
        {
            return _context.Components.Select(c => c.Type).Distinct().OrderBy(t => t).ToList();
        }

        /// <summary>
        /// Returns the tags of several components in one query, keyed by component id.
        /// </summary>
        public Dictionary<int, List<Tag>> GetTagsForComponents(IEnumerable<int> componentIds)
        {
            var ids = componentIds.ToList();
            return _context.ComponentTags
                .Where(ct => ids.Contains(ct.ComponentId))
                .Select(ct => new { ct.ComponentId, Tag = ct.Tag! })
                .ToList()
                .GroupBy(x => x.ComponentId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.Tag).ToList());
        }

        /// <summary>
        /// Filters, ranks and sorts components for the Discover page (see IComponentServices for each parameter).
        /// </summary>
        public ComponentSearchResult SearchComponents(string? query, IEnumerable<string> types, IEnumerable<int> tagIds,
            bool matchAllTags, string sort, bool ignoreUnreviewed, int take)
        {
            var typeList = types.ToList();
            var tagIdList = tagIds.Distinct().ToList();
            string text = (query ?? "").Trim().ToLower();

            IQueryable<Component> components = _context.Components;

            //type filter: a component has one type, so this is always "any of the picked types"
            if (typeList.Count > 0)
            {
                components = components.Where(c => typeList.Contains(c.Type));
            }

            //tag filter: AND = has every picked tag, OR = has at least one picked tag
            if (tagIdList.Count > 0)
            {
                if (matchAllTags)
                {
                    components = components.Where(c =>
                        _context.ComponentTags.Count(ct => ct.ComponentId == c.Id && tagIdList.Contains(ct.TagId)) == tagIdList.Count);
                }
                else
                {
                    components = components.Where(c =>
                        _context.ComponentTags.Any(ct => ct.ComponentId == c.Id && tagIdList.Contains(ct.TagId)));
                }
            }

            //text filter: keep components whose name, description, or any tag contains the text
            if (text.Length > 0)
            {
                components = components.Where(c =>
                    c.Name.ToLower().Contains(text) ||
                    c.Description.ToLower().Contains(text) ||
                    _context.ComponentTags.Any(ct => ct.ComponentId == c.Id && ct.Tag!.Name.ToLower().Contains(text)));
            }

            //relevance only makes sense with text; without text it falls back to popular
            if (sort == "relevance" && text.Length == 0)
            {
                sort = "popular";
            }

            //score sorts can leave out components that have no reviews
            if ((sort == "score_desc" || sort == "score_asc") && ignoreUnreviewed)
            {
                components = components.Where(c => _context.Reviews.Any(r => r.ComponentId == c.Id));
            }

            int totalCount = components.Count();

            IOrderedQueryable<Component> ordered;
            switch (sort)
            {
                case "relevance":
                    //rank: 0 = exact name, 1 = name contains, 2 = description contains, 3 = tag contains
                    ordered = components
                        .OrderBy(c =>
                            c.Name.ToLower() == text ? 0 :
                            c.Name.ToLower().Contains(text) ? 1 :
                            c.Description.ToLower().Contains(text) ? 2 : 3)
                        .ThenBy(c => c.Name);
                    break;

                case "score_desc":
                case "score_asc":
                    //score = mean rating of the component's reviews; no reviews counts as 5
                    var withScore = components.Select(c => new
                    {
                        Component = c,
                        Score = _context.Reviews.Where(r => r.ComponentId == c.Id).Average(r => (double?)r.Rating) ?? 5.0
                    });
                    var sortedByScore = sort == "score_desc"
                        ? withScore.OrderByDescending(x => x.Score).ThenBy(x => x.Component.Name)
                        : withScore.OrderBy(x => x.Score).ThenBy(x => x.Component.Name);
                    return new ComponentSearchResult
                    {
                        Components = sortedByScore.Take(take).Select(x => x.Component).ToList(),
                        TotalCount = totalCount
                    };

                //user score sorts need reviews linked to users, which don't exist yet, so they use popular for now
                case "userscore_desc":
                case "userscore_asc":
                case "popular":
                default:
                    //popular = total number of reviews
                    ordered = components
                        .OrderByDescending(c => _context.Reviews.Count(r => r.ComponentId == c.Id))
                        .ThenBy(c => c.Name);
                    break;
            }

            return new ComponentSearchResult
            {
                Components = ordered.Take(take).ToList(),
                TotalCount = totalCount
            };
        }
    }
}
