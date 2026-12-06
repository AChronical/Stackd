using Microsoft.Extensions.Configuration;
using Stackd.Entities;
using System.Net.Http.Json;
using System.Text.Json;

namespace Stackd.Services
{
    //AC 991786295
    //implements the component methods called by the controller, so the controller never touches the database directly.
    //each list (pros/cons, links, tags, dependencies) is its own query by ComponentId.
    public class ComponentRepository : IComponentServices
    {
        //holds the database context
        private readonly StackdDb _context;

        //app settings: the Gemini model name (appsettings.json) and API key (user secrets)
        private readonly IConfiguration _config;

        //one shared HttpClient for the Gemini calls
        private static readonly HttpClient _http = new();

        //constructor injection of the database context and the configuration
        public ComponentRepository(StackdDb context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        //AC 991786295 - "Ask an LLM"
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

            //responseSchema forces Gemini to answer in exactly this JSON shape:
            //[ { summary, components: [ { id, reason } ] } ]
            var body = new
            {
                contents = new[] { new { parts = new[] { new { text = prompt } } } },
                generationConfig = new
                {
                    responseMimeType = "application/json",
                    responseSchema = new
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
                    }
                }
            };

            var request = new HttpRequestMessage(HttpMethod.Post,
                $"https://generativelanguage.googleapis.com/v1beta/models/{_config["Gemini:Model"]}:generateContent")
            {
                Content = JsonContent.Create(body)
            };
            request.Headers.Add("x-goog-api-key", _config["Gemini:ApiKey"]);

            var response = await _http.SendAsync(request);
            response.EnsureSuccessStatusCode();

            //Gemini wraps its answer: candidates[0].content.parts[0].text holds our JSON as a string
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var answer = json.RootElement.GetProperty("candidates")[0]
                .GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString() ?? "[]";

            var approaches = JsonSerializer.Deserialize<List<GeminiApproach>>(answer,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

            //turn the ids back into real database components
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

        //the raw shape Gemini answers with, before ids are swapped for components
        private class GeminiApproach
        {
            public string Summary { get; set; } = string.Empty;
            public List<GeminiPick> Components { get; set; } = new();
        }

        private class GeminiPick
        {
            public int Id { get; set; }
            public string Reason { get; set; } = string.Empty;
        }

        public IEnumerable<Component> GetComponents()
        {
            return _context.Components.OrderBy(c => c.Name).ToList();
        }

        public Component? GetComponentById(int componentId)
        {
            return _context.Components.FirstOrDefault(c => c.Id == componentId);
        }

        public IEnumerable<ComponentProCon> GetProsCons(int componentId)
        {
            return _context.ComponentProCons.Where(p => p.ComponentId == componentId).ToList();
        }

        public IEnumerable<ComponentLink> GetLinks(int componentId)
        {
            return _context.ComponentLinks.Where(l => l.ComponentId == componentId).ToList();
        }

        public IEnumerable<Tag> GetTags(int componentId)
        {
            //go through the ComponentTag link table to reach the shared Tag rows
            return _context.ComponentTags
                .Where(ct => ct.ComponentId == componentId)
                .Select(ct => ct.Tag!)
                .ToList();
        }

        public IEnumerable<Component> GetDependencies(int componentId)
        {
            //go through the ComponentDependency table to reach the components it depends on
            return _context.ComponentDependencies
                .Where(d => d.ComponentId == componentId)
                .Select(d => d.DependsOnComponent!)
                .ToList();
        }

        public IEnumerable<Tag> GetAllTags()
        {
            return _context.Tags.OrderBy(t => t.Name).ToList();
        }

        public IEnumerable<Component> GetDependents(int componentId)
        {
            //same table as GetDependencies, read the other way around
            return _context.ComponentDependencies
                .Where(d => d.DependsOnComponentId == componentId)
                .Select(d => d.Component!)
                .OrderBy(c => c.Name)
                .ToList();
        }

        public IEnumerable<string> GetComponentTypes()
        {
            return _context.Components.Select(c => c.Type).Distinct().OrderBy(t => t).ToList();
        }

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
