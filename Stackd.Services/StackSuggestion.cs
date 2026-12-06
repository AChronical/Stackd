using Stackd.Entities;

namespace Stackd.Services
{
    //AC 991786295
    //one approach suggested by the LLM: a one-sentence summary and the database components it uses
    public class StackSuggestion
    {
        public string Summary { get; set; } = string.Empty;
        public List<SuggestedComponent> Components { get; set; } = new();
    }

    //one component inside a suggested approach, with why the LLM put it there
    public class SuggestedComponent
    {
        public Component Component { get; set; } = new();
        public string Reason { get; set; } = string.Empty;
    }
}
