using System.ComponentModel.DataAnnotations;

namespace Stackd.Entities
{
    /// <summary>
    /// Author: AC 991786295
    /// One layer of a tech stack: a language, library, framework, API, IDE, engine, tool, etc.
    ///
    /// Every list that belongs to a component lives in its own table and points back here by ComponentId:
    /// ComponentProCon      - pros and cons
    /// ComponentLink        - documentation and popular project links
    /// ComponentTag         - which shared Tags this component has
    /// ComponentDependency  - which other components this one depends on
    /// Review               - reviews
    /// </summary>
    public class Component
    {
        /// <summary>
        /// Primary key.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Display name, e.g. "Python".
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// e.g. "Language", "Library", "Framework", "IDE", "Game Engine", "Database", "Tool"
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// Short description of what the component is.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// URL to the logo image.
        /// </summary>
        public string? LogoUrl { get; set; }
    }
}
