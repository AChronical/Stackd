using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Stackd.Entities
{
    /// <summary>
    /// Author: AC 991786295
    /// A review is about EITHER a component (ComponentId) OR a project (ProjectName), never both.
    /// </summary>
    public class Review
    {
        /// <summary>
        /// Primary key.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// What the reviewer wrote.
        /// </summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>
        /// 0 to 10, one decimal place (e.g. 7.5). Displayed as a 10-star bar.
        /// </summary>
        [Range(0, 10)]
        public double Rating { get; set; }

        /// <summary>
        /// When the review was written.
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Set when the review is about a component.
        /// </summary>
        [ForeignKey("Component")]
        public int? ComponentId { get; set; }

        /// <summary>
        /// Navigation property
        /// </summary>
        public virtual Component? Component { get; set; }

        /// <summary>
        /// Set when the review is about a project instead of a component.
        /// </summary>
        public string? ProjectName { get; set; }
    }
}
