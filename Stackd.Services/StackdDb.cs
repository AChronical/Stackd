using Microsoft.EntityFrameworkCore;
using Stackd.Entities;
using Stackd.Services.Seeding;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata;

namespace Stackd.Services
{
    /// <summary>
    /// Anica Janjic 991799177
    /// I implemented the User, Ticket, Projects Database and connected them to our application
    /// </summary>
    public class StackdDb : DbContext
    {

        /// <summary>
        /// Constructor: receives the options (SQLite connection) from dependency injection.
        /// </summary>
        public StackdDb(DbContextOptions<StackdDb> option) : base(option) { }
        /// <summary>
        /// The Users table.
        /// </summary>
        public DbSet<User> Users { get; set; }
        /// <summary>
        /// The Tickets table.
        /// </summary>
        public DbSet<Ticket> Tickets { get; set; }
        /// <summary>
        /// The Projects table.
        /// </summary>
        public DbSet<Project> Projects { get; set; }

        /// <summary>
        /// AC 991786295 - Component and Review tables
        /// </summary>
        public DbSet<Component> Components { get; set; }
        /// <summary>
        /// AC 991786295 - the ComponentProCons table.
        /// </summary>
        public DbSet<ComponentProCon> ComponentProCons { get; set; }
        /// <summary>
        /// AC 991786295 - the ComponentLinks table.
        /// </summary>
        public DbSet<ComponentLink> ComponentLinks { get; set; }
        /// <summary>
        /// AC 991786295 - the Tags table.
        /// </summary>
        public DbSet<Tag> Tags { get; set; }
        /// <summary>
        /// AC 991786295 - the ComponentTags join table.
        /// </summary>
        public DbSet<ComponentTag> ComponentTags { get; set; }
        /// <summary>
        /// AC 991786295 - the ComponentDependencies table.
        /// </summary>
        public DbSet<ComponentDependency> ComponentDependencies { get; set; }
        /// <summary>
        /// AC 991786295 - the Reviews table.
        /// </summary>
        public DbSet<Review> Reviews { get; set; }

        /// <summary>
        /// Adds every seed extension's data to the model.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //AC 991786295 - seeds the components, their pros/cons, links, tags, dependencies, and reviews
            modelBuilder.SeedComponentsAndReviews();


            base.OnModelCreating(modelBuilder);

            // Anica Janjic 991799177
            //this is used to seed the ticket,user and project data
            modelBuilder.SeedUsers();
            modelBuilder.SeedTickets();
            modelBuilder.SeedProjects();
        }

    }
}
