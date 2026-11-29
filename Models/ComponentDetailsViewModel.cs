using Stackd.Entities;

namespace Stackd.Models
{
    //AC 991786295
    //everything the component page needs, each list loaded with its own query by ComponentId
    public class ComponentDetailsViewModel
    {
        public Component Component { get; set; } = new();

        public List<ComponentProCon> Pros { get; set; } = new();
        public List<ComponentProCon> Cons { get; set; } = new();
        public List<ComponentLink> Links { get; set; } = new();
        public List<Tag> Tags { get; set; } = new();

        //components this one depends on
        public List<Component> Dependencies { get; set; } = new();

        //components that depend on this one
        public List<Component> UsedBy { get; set; } = new();

        public List<Review> Reviews { get; set; } = new();

        //mean rating of the reviews, null when there are none
        public double? AverageRating => Reviews.Count > 0 ? Reviews.Average(r => r.Rating) : null;
    }
}
