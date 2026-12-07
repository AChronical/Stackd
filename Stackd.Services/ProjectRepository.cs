using Microsoft.EntityFrameworkCore;
using Stackd.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Stackd.Services
{
    /// <summary>
    /// Anica Janjic 991799177
    /// This is used to implement our methods that are being called in the Controller class.
    /// Creating the methods here, so it doesn't directly interact with our database directly.
    /// </summary>
    public class ProjectRepository : IProjectServices
    {
        /// <summary>
        /// The database context.
        /// </summary>
        private readonly StackdDb _context;

        /// <summary>
        /// Constructor injection of the database context.
        /// </summary>
        public ProjectRepository(StackdDb context)
        {
            _context = context;
        }

        /// <summary>
        /// grabs all the submitted projects data from the database into a list
        /// </summary>
        public IEnumerable<Project> GetProjects()
        {
            return _context.Projects.Include(p => p.User).ToList();
        }
        
        /// <summary>
        /// this is used to grab a project that is posted by a specific user, so we can display in the profile page
        /// </summary>
        public IEnumerable<Project> GetProjectsByUserId(int userId)
        {
            return _context.Projects.Where(p => p.UserId == userId).ToList();
        }

        /// <summary>
        /// adds the new project to the database
        /// </summary>
        public Project AddProject(Project project)
        {
            _context.Projects.Add(project);
            _context.SaveChanges();
            return project;
        }
    }
}
