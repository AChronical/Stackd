using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Stackd.Entities
{
    /// <summary>
    /// Author: AC 991786295
    /// One hyperlink of a component. Documentation links and popular project links share this table;
    /// LinkType says which.
    /// </summary>
    public class ComponentLink
    {
        /// <summary>
        /// LinkType value for documentation links.
        /// </summary>
        public const string Documentation = "Documentation";
        /// <summary>
        /// LinkType value for links to popular projects built with the component.
        /// </summary>
        public const string PopularProject = "PopularProject";

        /// <summary>
        /// Primary key.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Text shown for the link, e.g. "Django"
        /// </summary>
        public string DisplayName { get; set; } = string.Empty;

        /// <summary>
        /// Where the link goes.
        /// </summary>
        public string Url { get; set; } = string.Empty;

        /// <summary>
        /// ComponentLink.Documentation or ComponentLink.PopularProject
        /// </summary>
        public string LinkType { get; set; } = string.Empty;

        /// <summary>
        /// The component this link belongs to (foreign key to Components).
        /// </summary>
        [ForeignKey("Component")]
        public int ComponentId { get; set; }

        /// <summary>
        /// Navigation property
        /// </summary>
        public virtual Component? Component { get; set; }
    }
}
