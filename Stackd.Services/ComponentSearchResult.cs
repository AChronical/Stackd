using Stackd.Entities;

namespace Stackd.Services
{
    //AC 991786295
    //what a search returns: the components to show (already sorted and cut to the page size) and how many matched in total
    public class ComponentSearchResult
    {
        public List<Component> Components { get; set; } = new();

        public int TotalCount { get; set; }
    }
}
