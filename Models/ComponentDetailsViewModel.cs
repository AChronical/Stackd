using Stackd.Entities;

namespace Stackd.Models
{
    /// <summary>
    /// AC 991786295
    /// everything the component page needs, each list loaded with its own query by ComponentId
    /// </summary>
    public class ComponentDetailsViewModel
    {
        /// <summary>
        /// The component being shown.
        /// </summary>
        public Component Component { get; set; } = new();

        /// <summary>
        /// The component's pros.
        /// </summary>
        public List<ComponentProCon> Pros { get; set; } = new();
        /// <summary>
        /// The component's cons.
        /// </summary>
        public List<ComponentProCon> Cons { get; set; } = new();
        /// <summary>
        /// Documentation and popular project links, shown together.
        /// </summary>
        public List<ComponentLink> Links { get; set; } = new();
        /// <summary>
        /// The component's tags (display only).
        /// </summary>
        public List<Tag> Tags { get; set; } = new();

        /// <summary>
        /// components this one depends on
        /// </summary>
        public List<Component> Dependencies { get; set; } = new();

        /// <summary>
        /// components that depend on this one
        /// </summary>
        public List<Component> UsedBy { get; set; } = new();

        /// <summary>
        /// Reviews of the component, newest first.
        /// </summary>
        public List<Review> Reviews { get; set; } = new();

        /// <summary>
        /// mean rating of the reviews, null when there are none
        /// </summary>
        public double? AverageRating => Reviews.Count > 0 ? Reviews.Average(r => r.Rating) : null;
    }
}
