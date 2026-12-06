using Stackd.Entities;

namespace Stackd.Models
{
    //AC 991786295
    //everything the Discover (search) page needs: what the user searched for, the filter options, and the results
    public class DiscoverViewModel
    {
        //what the user searched / picked (read back from the URL so the form stays filled in)
        public string? Query { get; set; }
        public List<string> SelectedTypes { get; set; } = new();
        public List<int> SelectedTagIds { get; set; } = new();
        public bool MatchAllTags { get; set; }
        public string Sort { get; set; } = "popular";
        public bool IgnoreUnreviewed { get; set; }
        public int Show { get; set; }

        //filter options to pick from
        public List<string> AllTypes { get; set; } = new();
        public List<Tag> AllTags { get; set; } = new();

        //results
        public List<ComponentCardViewModel> Results { get; set; } = new();
        public int TotalCount { get; set; }

        //"Ask an LLM": the project description, and the suggested approaches (null = normal search, show Results)
        public string? AskDescription { get; set; }
        public List<Stackd.Services.StackSuggestion>? Suggestions { get; set; }

        //the sort options shown in the dropdown (value, label)
        public static readonly (string Value, string Label)[] SortOptions =
        [
            ("relevance", "Relevance"),
            ("popular", "Popular"),
            ("score_desc", "Highest score"),
            ("score_asc", "Lowest score"),
            ("userscore_desc", "Highest user score"),
            ("userscore_asc", "Lowest user score")
        ];
    }

    //one card in the Discover grid
    public class ComponentCardViewModel
    {
        public Component Component { get; set; } = new();

        //tag names with the "Category:" part cut off
        public List<string> TagLabels { get; set; } = new();

        //average review score, null when nobody has reviewed it yet
        public double? AverageRating { get; set; }

        //cards show a tag without its "Category:" part, e.g. "Domain: Web" -> "Web"
        public static string ShortTagName(string name) =>
            name.Contains(':') ? name[(name.IndexOf(':') + 1)..].Trim() : name;
    }
}
