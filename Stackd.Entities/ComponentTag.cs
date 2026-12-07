using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Stackd.Entities
{
    /// <summary>
    /// Author: AC 991786295
    /// Link table: one row = "this component has this tag".
    /// </summary>
    public class ComponentTag
    {
        /// <summary>
        /// Primary key.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// The tagged component (foreign key to Components).
        /// </summary>
        [ForeignKey("Component")]
        public int ComponentId { get; set; }

        /// <summary>
        /// Navigation property
        /// </summary>
        public virtual Component? Component { get; set; }

        /// <summary>
        /// The tag (foreign key to Tags).
        /// </summary>
        [ForeignKey("Tag")]
        public int TagId { get; set; }

        /// <summary>
        /// Navigation property
        /// </summary>
        public virtual Tag? Tag { get; set; }
    }
}
