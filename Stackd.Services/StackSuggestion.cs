using Stackd.Entities;

namespace Stackd.Services
{
    /// <summary>
    /// AC 991786295
    /// one approach suggested by the LLM: a one-sentence summary and the database components it uses
    /// </summary>
    public class StackSuggestion
    {
        /// <summary>
        /// One-sentence summary of the approach.
        /// </summary>
        public string Summary { get; set; } = string.Empty;
        /// <summary>
        /// The database components the approach uses.
        /// </summary>
        public List<SuggestedComponent> Components { get; set; } = new();
    }

    /// <summary>
    /// one component inside a suggested approach, with why the LLM put it there
    /// </summary>
    public class SuggestedComponent
    {
        /// <summary>
        /// The suggested component.
        /// </summary>
        public Component Component { get; set; } = new();
        /// <summary>
        /// Why the LLM put it in this approach.
        /// </summary>
        public string Reason { get; set; } = string.Empty;
    }
}
