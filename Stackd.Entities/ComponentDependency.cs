using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Stackd.Entities
{
    /// <summary>
    /// Author: AC 991786295
    /// One row = "Component depends on DependsOnComponent" (e.g. Unity depends on C#).
    /// Both columns point at the Components table.
    /// </summary>
    public class ComponentDependency
    {
        /// <summary>
        /// Primary key.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// The component that has the dependency (foreign key to Components).
        /// </summary>
        [ForeignKey("Component")]
        public int ComponentId { get; set; }

        /// <summary>
        /// Navigation property: the component that has the dependency
        /// </summary>
        public virtual Component? Component { get; set; }

        /// <summary>
        /// The component it depends on (foreign key to Components).
        /// </summary>
        [ForeignKey("DependsOnComponent")]
        public int DependsOnComponentId { get; set; }

        /// <summary>
        /// Navigation property: the component it depends on
        /// </summary>
        public virtual Component? DependsOnComponent { get; set; }
    }
}
