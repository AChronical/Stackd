using Stackd.Entities;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace Stackd.Services
{
    /// <summary>
    /// Anica Janjic 991799177
    /// this is used to specify what methods exist for user feature
    /// </summary>
    public interface IUserServices
    {
        /// <summary>
        /// this is used to register a new user to the site
        /// </summary>
        User Register(User user);

        /// <summary>
        /// this is used for user to login and verify if correct
        /// </summary>
        User Login(string email, string password);

        /// <summary>
        /// this is used to finds the user and display the data if user is correct
        /// </summary>
        User GetUserById(int userId);

        /// <summary>
        /// this is used to allow users to update their profile information
        /// </summary>
        User UpdateUser(User updatedUser);

    }
}
