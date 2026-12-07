using Stackd.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Stackd.Services
{
    /// <summary>
    /// Anica Janjic 991799177
    /// this is used to specify what methods exist for project posting feature
    /// </summary>
    public interface IProjectServices
    {
        /// <summary>
        /// this is used to return a list of all posted projects
        /// </summary>
        IEnumerable<Project> GetProjects();

        /// <summary>
        /// this is used to return a list of projects posted by a specific user
        /// </summary>
        IEnumerable<Project> GetProjectsByUserId(int userId);

        /// <summary>
        /// this is used to add project and then save into the database
        /// </summary>
        Project AddProject(Project project);
    }
}
