using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Stackd.Entities
{
    //Anica Janjic 991799177
    //this class creates the fields we need for a user to post a project their working on
    public class Project
    {
        [Key]
        public int ProjectId { get; set; }

        [Required(ErrorMessage = "Project name is required.")]
        [StringLength(100, ErrorMessage = "Project name cannot exceed 100 characters.")]
        [DataType(DataType.Text)]
        public string ProjectName { get; set; } = string.Empty;

        [Required(ErrorMessage = "GitHub link is required.")]
        [Url(ErrorMessage = "Invalid GitHub URL format.")]
        [RegularExpression(@"^https:\/\/github\.com\/.+$", ErrorMessage = "Link must be a valid GitHub URL (https://github.com/...).")]
        [StringLength(250, ErrorMessage = "GitHub URL cannot exceed 250 characters.")]
        [DataType(DataType.Url)]
        public string GitHubLink { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tools used is required.")]
        [StringLength(100, ErrorMessage = "Tools used cannot exceed 100 characters.")]
        [DataType(DataType.Text)]
        public string Tools { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please provide a rating from 1 to 10.")]
        [Range(1, 10, ErrorMessage = "Rating must be between 1 and 10.")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "A valid User must be assigned to this project.")]
        [ForeignKey("User")]
        public int UserId { get; set; }
        public User? User { get; set; }

    }
}
