using Microsoft.EntityFrameworkCore;
using Stackd.Entities;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace Stackd.Services.Seeding
{
    //Anica Janjic 991799177
    //This class is used to seed the data for the ticket database
    //this is public data for users to see if their concerns are being addressed or if a similar concern has been reported
    public static  class TicketSeedExtension
    {
        public static void SeedTickets(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Ticket>().HasData(
                new Ticket
                {
                    TicketId = 1,
                    Title = "Missing language: F#",
                    Description = "Please add F# under functional and .NET programming languages for data processing and domain modeling.",
                    Status = "Open",
                    UserId = 1
                },
                new Ticket
                {
                    TicketId = 2,
                    Title = "Missing Tool: Visual Studio",
                    Description = "Please add Visual Studio IDE to the development tools list with .NET and C# workflow details.",
                    Status = "In Progress",
                    UserId = 4
                },
                new Ticket
                {
                    TicketId = 3,
                    Title = "Missing Tool: MongoDb",
                    Description = "Please add MongoDB under NoSQL databases along with document-model pros and cons.",
                    Status = "Resolved",
                    UserId = 1
                }

            );
        }
    }
}
