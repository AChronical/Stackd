using Microsoft.EntityFrameworkCore;
using Stackd.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Stackd.Services.Seeding
{
    /// <summary>
    /// Anica Janjic 991799177
    /// seed data for projects users posted to their profiles
    /// </summary>
    public static class ProjectSeedExtension
    {
        /// <summary>
        /// Adds the sample projects as seed data (HasData).
        /// </summary>
        public static void SeedProjects(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Project>().HasData(
                new Project
                {
                    ProjectId = 1,
                    ProjectName = "Stackd Tech Stack Tracker",
                    GitHubLink = "https://github.com/anicajanjic/stackd-tracker",
                    Tools = "C#, ASP.NET Core MVC, Entity Framework Core, SQLite",
                    Description = "Full-stack web app for tracking software components, user profiles, and support tickets. EF Core with SQLite made local development fast and clean.",
                    Rating = 9,
                    UserId = 3
                },
                new Project
                {
                    ProjectId = 2,
                    ProjectName = "Real-Time Weather Streamer",
                    GitHubLink = "https://github.com/anicajanjic/kafka-weather-stream",
                    Tools = "Apache Kafka, Apache HDFS, Java, Scala",
                    Description = "Distributed streaming pipeline ingesting live sensor logs through Kafka topics directly into HDFS partitions. High throughput once broker configs were tuned.",
                    Rating = 8,
                    UserId = 1
                },
                new Project
                {
                    ProjectId = 3,
                    ProjectName = "E-Commerce Sales Data Warehouse",
                    GitHubLink = "https://github.com/anicajanjic/ecommerce-olap-cube",
                    Tools = "SQL Server, SSAS, MDX, Star Schema",
                    Description = "Dimensional data warehouse with indexed views, table partitioning, and a multi-dimensional OLAP cube for slicing quarterly sales performance.",
                    Rating = 9,
                    UserId = 2
                },
                new Project
                {
                    ProjectId = 4,
                    ProjectName = "Climate & Global Hunger Correlation",
                    GitHubLink = "https://github.com/anicajanjic/climate-hunger-analysis",
                    Tools = "Python, pandas, NumPy, Matplotlib",
                    Description = "Data analysis pipeline comparing country-level temperature shifts against global hunger index changes with linear regression trendlines.",
                    Rating = 8,
                    UserId = 4
                }
            );
        }
    }
}
