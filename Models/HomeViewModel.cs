using Stackd.Entities;

namespace Stackd.Models
{
    /// <summary>
    /// AC 991786295
    /// everything the welcome page shows (decided in the Home Lab)
    /// </summary>
    public class HomeViewModel
    {
        /// <summary>
        /// hero: component logos hidden in the square field
        /// </summary>
        public List<Component> Logos { get; set; } = new();

        /// <summary>
        /// "By the numbers"
        /// </summary>
        public int ComponentCount { get; set; }
        /// <summary>
        /// Total number of reviews, for the stats row.
        /// </summary>
        public int ReviewCount { get; set; }
        /// <summary>
        /// Total number of tags, for the stats row.
        /// </summary>
        public int TagCount { get; set; }
        /// <summary>
        /// Total number of projects, for the stats row.
        /// </summary>
        public int ProjectCount { get; set; }

        /// <summary>
        /// "Highest rated": same cards as Discover
        /// </summary>
        public List<ComponentCardViewModel> TopRated { get; set; } = new();

        /// <summary>
        /// "Latest component reviews" (each with its Component loaded)
        /// </summary>
        public List<Review> LatestReviews { get; set; } = new();

        /// <summary>
        /// "Built with Stackd": users' projects, newest first
        /// </summary>
        public List<Project> RecentProjects { get; set; } = new();
    }
}
