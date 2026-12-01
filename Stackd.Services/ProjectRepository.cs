using Microsoft.EntityFrameworkCore;
using Stackd.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Stackd.Services
{
    //Anica Janjic 991799177
    //This is used to implement our methods that are being called in the Controller class.
    //Creating the methods here, so it doesn't directly interact with our database directly.
    public class ProjectRepository : IProjectServices
    {
        private readonly StackdDb _context;

        public ProjectRepository(StackdDb context)
        {
            _context = context;
        }

        //grabs all the submitted projects data from the database into a list
        public IEnumerable<Project> GetProjects()
        {
            return _context.Projects.Include(p => p.User).ToList();
        }
        
        //this is used to grab a project that is posted by a specific user, so we can display in the profile page
        public IEnumerable<Project> GetProjectsByUserId(int userId)
        {
            return _context.Projects.Where(p => p.UserId == userId).ToList();
        }

        //adds the new project to the database 
        public Project AddProject(Project project)
        {
            _context.Projects.Add(project);
            _context.SaveChanges();
            return project;
        }
    }
}
