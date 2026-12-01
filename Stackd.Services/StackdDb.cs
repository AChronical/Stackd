using Microsoft.EntityFrameworkCore;
using Stackd.Entities;
using Stackd.Services.Seeding;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata;

namespace Stackd.Services
{
    //Anica Janjic 991799177
    //I implemented the User, Ticket, Projects Database and connected them to our application
    public class StackdDb : DbContext
    {

        public StackdDb(DbContextOptions<StackdDb> option) : base(option) { }
        public DbSet<User> Users { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Project> Projects { get; set; }

        //AC 991786295 - Component and Review tables
        public DbSet<Component> Components { get; set; }
        public DbSet<ComponentProCon> ComponentProCons { get; set; }
        public DbSet<ComponentLink> ComponentLinks { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<ComponentTag> ComponentTags { get; set; }
        public DbSet<ComponentDependency> ComponentDependencies { get; set; }
        public DbSet<Review> Reviews { get; set; }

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
