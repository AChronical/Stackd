using Stackd.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Stackd.Services
{
    //Anica Janjic 991799177
    //this is used to specify what methods exist for project posting feature
    public interface IProjectServices
    {
        //this is used to return a list of all posted projects
        IEnumerable<Project> GetProjects();

        //this is used to return a list of projects posted by a specific user
        IEnumerable<Project> GetProjectsByUserId(int userId);

        //this is used to add project and then save into the database
        Project AddProject(Project project);
    }
}
