using Stackd.Entities;

namespace Stackd.Services
{
    /// <summary>
    /// AC 991786295
    /// what a search returns: the components to show (already sorted and cut to the page size) and how many matched in total
    /// </summary>
    public class ComponentSearchResult
    {
        /// <summary>
        /// The page of results that was asked for.
        /// </summary>
        public List<Component> Components { get; set; } = new();

        /// <summary>
        /// How many components matched in total.
        /// </summary>
        public int TotalCount { get; set; }
    }
}
