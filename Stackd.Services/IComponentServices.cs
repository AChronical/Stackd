using Stackd.Entities;

namespace Stackd.Services
{
    //AC 991786295
    //this is used to specify what methods exist for the component feature (read-only for now)
    public interface IComponentServices
    {
        //returns every component
        IEnumerable<Component> GetComponents();

        //returns one component, or null if the id doesn't exist
        Component? GetComponentById(int componentId);

        //returns the pros and cons of a component (check IsPro to tell them apart)
        IEnumerable<ComponentProCon> GetProsCons(int componentId);

        //returns the documentation and popular project links of a component (check LinkType)
        IEnumerable<ComponentLink> GetLinks(int componentId);

        //returns the tags a component has
        IEnumerable<Tag> GetTags(int componentId);

        //returns the components that this component depends on
        IEnumerable<Component> GetDependencies(int componentId);

        //returns every tag
        IEnumerable<Tag> GetAllTags();

        //returns the components that depend on this component ("Used by")
        IEnumerable<Component> GetDependents(int componentId);

        //returns every distinct component type (e.g. "Language", "Library")
        IEnumerable<string> GetComponentTypes();

        //returns the tags of several components at once, keyed by component id (used by the search cards)
        Dictionary<int, List<Tag>> GetTagsForComponents(IEnumerable<int> componentIds);

        //searches and sorts components.
        //query: text matched against name, description, and tag names (empty = everything)
        //types: only components of one of these types (empty = any type)
        //tagIds + matchAllTags: components with ALL of these tags (true) or ANY of them (false) (empty = any tags)
        //sort: "relevance", "popular", "score_desc", "score_asc", "userscore_desc", "userscore_asc"
        //ignoreUnreviewed: for score sorts, leave out components with no reviews (otherwise they count as 5)
        //take: how many results to return (the total count is returned too)
        ComponentSearchResult SearchComponents(string? query, IEnumerable<string> types, IEnumerable<int> tagIds,
            bool matchAllTags, string sort, bool ignoreUnreviewed, int take);

        //"Ask an LLM": sends the project description plus every component's id, name and description to Gemini,
        //and returns its 3-4 suggested approaches built only from components in the database
        Task<List<StackSuggestion>> SuggestStacksAsync(string description);
    }
}
