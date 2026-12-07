using System.ComponentModel.DataAnnotations;

namespace Stackd.Entities
{
    /// <summary>
    /// Author: AC 991786295
    /// A shared feature tag (e.g. "Web", "Game Dev"). Each tag exists once;
    /// components are connected to it through ComponentTag.
    /// </summary>
    public class Tag
    {
        /// <summary>
        /// Primary key.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// The tag's name, e.g. "Backend". Each name exists once and is shared.
        /// </summary>
        public string Name { get; set; } = string.Empty;
    }
}
