using Stackd.Entities;

namespace Stackd.Services
{
    //AC 991786295
    //implements the component methods called by the controller, so the controller never touches the database directly.
    //each list (pros/cons, links, tags, dependencies) is its own query by ComponentId.
    public class ComponentRepository : IComponentServices
    {
        //holds the database context
        private readonly StackdDb _context;

        //constructor injection of the database context
        public ComponentRepository(StackdDb context)
        {
            _context = context;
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
