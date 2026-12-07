using Microsoft.EntityFrameworkCore;
using Stackd.Entities;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace Stackd.Services.Seeding
{
    /// <summary>
    /// Anica Janjic 991799177
    /// This class is used to seed the data for the ticket database
    /// this is public data for users to see if their concerns are being addressed or if a similar concern has been reported
    /// </summary>
    public static  class TicketSeedExtension
    {
        /// <summary>
        /// Adds the sample tickets as seed data (HasData).
        /// </summary>
        public static void SeedTickets(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Ticket>().HasData(
                new Ticket
                {
                    TicketId = 1,
                    Title = "Missing language: F#",
                    Description = "Please add F# under functional and .NET programming languages for data processing and domain modeling.",
                    DateSubmitted = new DateTime(2026, 11, 20),
                    Status = "Open",
                    Type = "Missing Language",
                    UserId = 1
                },
                new Ticket
                {
                    TicketId = 2,
                    Title = "Missing Tool: Visual Studio",
                    Description = "Please add Visual Studio IDE to the development tools list with .NET and C# workflow details.",
                    DateSubmitted = new DateTime(2026, 11, 20),
                    Status = "In Progress",
                    Type = "Missing Tool",
                    UserId = 4
                },
                new Ticket
                {
                    TicketId = 3,
                    Title = "Missing Tool: MongoDb",
                    Description = "Please add MongoDB under databases along with document-model pros and cons.",
                    DateSubmitted = new DateTime(2026, 11, 20),
                    Status = "Resolved",
                    Type = "Missing Tool",
                    UserId = 1
                }

            );
        }
    }
}
