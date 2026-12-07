using Stackd.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Stackd.Services;

namespace Stackd.Services
{
    /// <summary>
    /// Author: Anica Janjic 991799177
    /// This is used to implement our methods that are being called in the Controller class.
    /// Creating the methods here, so it doesn't directly interact with our database directly.
    /// </summary>
    public class UserRepository : IUserServices
    {
        /// <summary>
        /// holds the database context used for saving data
        /// </summary>
        private readonly StackdDb _context;

        /// <summary>
        /// constructor to pass all the StackdDb implementations (dependency injection)
        /// </summary>
        public UserRepository(StackdDb context)
        {
            _context = context;
        }

        /// <summary>
        /// adds the new user to the database
        /// </summary>
        public User Register(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
            return user;
        }

        /// <summary>
        /// this is used to allow user to login and confirm if they are correct
        /// </summary>
        public User Login(string email, string password)
        {
            //comfirms if the email ad password are correct then to allow to access profile page
            return _context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
        }

        /// <summary>
        /// this is used to find a user and return the data based off their Id
        /// </summary>
        public User GetUserById(int userId)
        {
            return _context.Users.FirstOrDefault(u => u.UserId == userId);
        }

        /// <summary>
        /// this is used to allow users to edit their current profile information
        /// </summary>
        public User UpdateUser(User updatedUser)
        {
            _context.Users.Update(updatedUser);
            _context.SaveChanges();
            return updatedUser;
        }
    }
}
