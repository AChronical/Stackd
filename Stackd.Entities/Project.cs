using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Stackd.Entities
{
    /// <summary>
    /// Anica Janjic 991799177
    /// this class creates the fields we need for a user to post a project their working on
    /// </summary>
    public class Project
    {
        /// <summary>
        /// Primary key.
        /// </summary>
        [Key]
        public int ProjectId { get; set; }

        /// <summary>
        /// The project's name.
        /// </summary>
        [Required(ErrorMessage = "Project name is required.")]
        [StringLength(100, ErrorMessage = "Project name cannot exceed 100 characters.")]
        [DataType(DataType.Text)]
        public string ProjectName { get; set; } 
        /// <summary>
        /// Link to the project's GitHub repository.
        /// </summary>
        [Required(ErrorMessage = "GitHub link is required.")]
        [Url(ErrorMessage = "Invalid GitHub URL format.")]
        [RegularExpression(@"^https:\/\/github\.com\/.+$", ErrorMessage = "Link must be a valid GitHub URL (https://github.com/...).")]
        [StringLength(250, ErrorMessage = "GitHub URL cannot exceed 250 characters.")]
        [DataType(DataType.Url)]
        public string GitHubLink { get; set; } 

        /// <summary>
        /// What the project is about.
        /// </summary>
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } 

        /// <summary>
        /// The tools and technologies the project uses.
        /// </summary>
        [Required(ErrorMessage = "Tools used is required.")]
        [StringLength(100, ErrorMessage = "Tools used cannot exceed 100 characters.")]
        [DataType(DataType.Text)]
        public string Tools { get; set; }

        /// <summary>
        /// The project's rating.
        /// </summary>
        [Required(ErrorMessage = "Please provide a rating from 1 to 10.")]
        [Range(1, 10, ErrorMessage = "Rating must be between 1 and 10.")]
        public int Rating { get; set; }

        /// <summary>
        /// The user who posted the project (foreign key to Users).
        /// </summary>
        [Required(ErrorMessage = "A valid User must be assigned to this project.")]
        [ForeignKey("User")]
        public int UserId { get; set; }
        /// <summary>
        /// The user who posted the project (navigation property).
        /// </summary>
        public User? User { get; set; }

    }
}
