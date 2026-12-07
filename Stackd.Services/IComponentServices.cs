using Stackd.Entities;

namespace Stackd.Services
{
    /// <summary>
    /// AC 991786295
    /// this is used to specify what methods exist for the component feature (read-only for now)
    /// </summary>
    public interface IComponentServices
    {
        /// <summary>
        /// returns every component
        /// </summary>
        IEnumerable<Component> GetComponents();

        /// <summary>
        /// returns one component, or null if the id doesn't exist
        /// </summary>
        Component? GetComponentById(int componentId);

        /// <summary>
        /// returns the pros and cons of a component (check IsPro to tell them apart)
        /// </summary>
        IEnumerable<ComponentProCon> GetProsCons(int componentId);

        /// <summary>
        /// returns the documentation and popular project links of a component (check LinkType)
        /// </summary>
        IEnumerable<ComponentLink> GetLinks(int componentId);

        /// <summary>
        /// returns the tags a component has
        /// </summary>
        IEnumerable<Tag> GetTags(int componentId);

        /// <summary>
        /// returns the components that this component depends on
        /// </summary>
        IEnumerable<Component> GetDependencies(int componentId);

        /// <summary>
        /// returns every tag
        /// </summary>
        IEnumerable<Tag> GetAllTags();

        /// <summary>
        /// returns the components that depend on this component ("Used by")
        /// </summary>
        IEnumerable<Component> GetDependents(int componentId);

        /// <summary>
        /// returns every distinct component type (e.g. "Language", "Library")
        /// </summary>
        IEnumerable<string> GetComponentTypes();

        /// <summary>
        /// returns the tags of several components at once, keyed by component id (used by the search cards)
        /// </summary>
        Dictionary<int, List<Tag>> GetTagsForComponents(IEnumerable<int> componentIds);

        /// <summary>
        /// searches and sorts components.
        /// </summary>
        /// <param name="query">text matched against name, description, and tag names (empty = everything)</param>
        /// <param name="types">only components of one of these types (empty = any type)</param>
        /// <param name="tagIds">the tag ids to filter by (empty = any tags)</param>
        /// <param name="matchAllTags">true = ALL of the tags, false = ANY of them</param>
        /// <param name="sort">"relevance", "popular", "score_desc", "score_asc", "userscore_desc", "userscore_asc"</param>
        /// <param name="ignoreUnreviewed">for score sorts, leave out components with no reviews (otherwise they count as 5)</param>
        /// <param name="take">how many results to return (the total count is returned too)</param>
        /// <returns>The matching components and the total count.</returns>
        ComponentSearchResult SearchComponents(string? query, IEnumerable<string> types, IEnumerable<int> tagIds,
            bool matchAllTags, string sort, bool ignoreUnreviewed, int take);

        /// <summary>
        /// "Ask an LLM": sends the project description plus every component's id, name and description to Gemini,
        /// and returns its 3-4 suggested approaches built only from components in the database
        /// </summary>
        Task<List<StackSuggestion>> SuggestStacksAsync(string description);
    }
}
