using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Stackd.Entities
{
    /// <summary>
    /// Author: AC 991786295
    /// One pro or one con of a component. Pros and cons share this table; IsPro says which.
    /// </summary>
    public class ComponentProCon
    {
        /// <summary>
        /// Primary key.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// The pro or con itself.
        /// </summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>
        /// true = pro, false = con
        /// </summary>
        public bool IsPro { get; set; }

        /// <summary>
        /// The component this pro/con belongs to (foreign key to Components).
        /// </summary>
        [ForeignKey("Component")]
        public int ComponentId { get; set; }

        /// <summary>
        /// Navigation property
        /// </summary>
        public virtual Component? Component { get; set; }
    }
}
