using Stackd.Entities;

namespace Stackd.Models
{
    /// <summary>
    /// AC 991786295
    /// everything the Discover (search) page needs: what the user searched for, the filter options, and the results
    /// </summary>
    public class DiscoverViewModel
    {
        /// <summary>
        /// what the user searched / picked (read back from the URL so the form stays filled in)
        /// </summary>
        public string? Query { get; set; }
        /// <summary>
        /// The component types ticked in the Type filter.
        /// </summary>
        public List<string> SelectedTypes { get; set; } = new();
        /// <summary>
        /// The tag ids ticked in the Tags filter.
        /// </summary>
        public List<int> SelectedTagIds { get; set; } = new();
        /// <summary>
        /// True = components need ALL selected tags (AND); false = ANY of them (OR).
        /// </summary>
        public bool MatchAllTags { get; set; }
        /// <summary>
        /// The selected sort option's value (see SortOptions).
        /// </summary>
        public string Sort { get; set; } = "popular";
        /// <summary>
        /// True leaves out unreviewed components in score sorts; false counts them as 5.
        /// </summary>
        public bool IgnoreUnreviewed { get; set; }
        /// <summary>
        /// How many results to show (grows by 100 with Load more).
        /// </summary>
        public int Show { get; set; }

        /// <summary>
        /// filter options to pick from
        /// </summary>
        public List<string> AllTypes { get; set; } = new();
        /// <summary>
        /// Every tag, for the Tags filter.
        /// </summary>
        public List<Tag> AllTags { get; set; } = new();

        /// <summary>
        /// results
        /// </summary>
        public List<ComponentCardViewModel> Results { get; set; } = new();
        /// <summary>
        /// How many components match in total, before the Show limit.
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// "Ask an LLM": the project description, and the suggested approaches (null = normal search, show Results)
        /// </summary>
        public string? AskDescription { get; set; }
        /// <summary>
        /// The LLM's suggested approaches; null means show the normal search results.
        /// </summary>
        public List<ApproachViewModel>? Suggestions { get; set; }

        /// <summary>
        /// the sort options shown in the dropdown (value, label)
        /// </summary>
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

    /// <summary>
    /// one card in the Discover grid
    /// </summary>
    public class ComponentCardViewModel
    {
        /// <summary>
        /// The component this card shows.
        /// </summary>
        public Component Component { get; set; } = new();

        /// <summary>
        /// tag names with the "Category:" part cut off
        /// </summary>
        public List<string> TagLabels { get; set; } = new();

        /// <summary>
        /// average review score, null when nobody has reviewed it yet
        /// </summary>
        public double? AverageRating { get; set; }

        /// <summary>
        /// cards show a tag without its "Category:" part, e.g. "Domain: Web" -&gt; "Web"
        /// </summary>
        public static string ShortTagName(string name) =>
            name.Contains(':') ? name[(name.IndexOf(':') + 1)..].Trim() : name;
    }

    /// <summary>
    /// Author: AC 991786295
    /// A component card suggested by "Ask an LLM". Inherits everything a normal card has (component, tags, rating)
    /// and adds why the LLM picked it, so the same _ComponentCard partial can draw both kinds.
    /// </summary>
    public class SuggestedCardViewModel : ComponentCardViewModel
    {
        /// <summary>
        /// Why the LLM put this component in the approach.
        /// </summary>
        public string Reason { get; set; } = string.Empty;
    }

    /// <summary>
    /// Author: AC 991786295
    /// One approach suggested by "Ask an LLM", ready for the view: its summary and its cards.
    /// </summary>
    public class ApproachViewModel
    {
        /// <summary>
        /// One-sentence summary of the approach.
        /// </summary>
        public string Summary { get; set; } = string.Empty;

        /// <summary>
        /// The approach's components, as suggested cards.
        /// </summary>
        public List<SuggestedCardViewModel> Cards { get; set; } = new();
    }
}
