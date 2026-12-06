using Stackd.Entities;

namespace Stackd.Models
{
    //AC 991786295
    //everything the welcome page shows (decided in the Home Lab)
    public class HomeViewModel
    {
        //hero: component logos hidden in the square field
        public List<Component> Logos { get; set; } = new();

        //"By the numbers"
        public int ComponentCount { get; set; }
        public int ReviewCount { get; set; }
        public int TagCount { get; set; }
        public int ProjectCount { get; set; }

        //"Highest rated": same cards as Discover
        public List<ComponentCardViewModel> TopRated { get; set; } = new();

        //"Latest component reviews" (each with its Component loaded)
        public List<Review> LatestReviews { get; set; } = new();

        //"Built with Stackd": users' projects, newest first
        public List<Project> RecentProjects { get; set; } = new();
    }
}
