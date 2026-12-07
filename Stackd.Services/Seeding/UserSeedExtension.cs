using Microsoft.EntityFrameworkCore;
using Stackd.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Stackd.Services.Seeding
{
    /// <summary>
    /// Anica Janjic 991799177
    /// This class is used to seed the data for the user database
    /// </summary>
    public static class UserSeedExtension
    {
        /// <summary>
        /// Adds the sample users as seed data (HasData).
        /// </summary>
        public static void SeedUsers(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    UserName = "Anica Janjic",
                    Email = "anicajanjic@gmail.com",
                    PhoneNumber = "905-123-4567",
                    Password = "Password123"
                },
                new User
                {
                    UserId = 2,
                    UserName = "Alex Rivera",
                    Email = "alexriv@hotmail.com",
                    PhoneNumber = "617-987-6543",
                    Password = "Secure657"
                },
                new User
                {
                    UserId = 3,
                    UserName = "John Doe",
                    Email = "johndoe@yahoo.com",
                    PhoneNumber = "416-956-6589",
                    Password = "Rainbow675"
                },
                new User
                {
                    UserId = 4,
                    UserName = "Connor Mccain",
                    Email = "connormccain@gmail.com",
                    PhoneNumber = "289-502-2759",
                    Password = "December2026"
                },
                new User
                {
                    UserId = 5,
                    UserName = "Jane Smith",
                    Email = "jane04smith@hotmail.com",
                    PhoneNumber = "905-854-4587",
                    Password = "Christmas2025"
                }
            );
        }
    }
}
