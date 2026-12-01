using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Stackd.Services.Migrations
{
    /// <inheritdoc />
    public partial class AddedSeedProjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "ProjectId", "Description", "GitHubLink", "ProjectName", "Rating", "Tools", "UserId" },
                values: new object[,]
                {
                    { 1, "Full-stack web app for tracking software components, user profiles, and support tickets. EF Core with SQLite made local development fast and clean.", "https://github.com/anicajanjic/stackd-tracker", "Stackd Tech Stack Tracker", 9, "C#, ASP.NET Core MVC, Entity Framework Core, SQLite", 3 },
                    { 2, "Distributed streaming pipeline ingesting live sensor logs through Kafka topics directly into HDFS partitions. High throughput once broker configs were tuned.", "https://github.com/anicajanjic/kafka-weather-stream", "Real-Time Weather Streamer", 8, "Apache Kafka, Apache HDFS, Java, Scala", 1 },
                    { 3, "Dimensional data warehouse with indexed views, table partitioning, and a multi-dimensional OLAP cube for slicing quarterly sales performance.", "https://github.com/anicajanjic/ecommerce-olap-cube", "E-Commerce Sales Data Warehouse", 9, "SQL Server, SSAS, MDX, Star Schema", 2 },
                    { 4, "Data analysis pipeline comparing country-level temperature shifts against global hunger index changes with linear regression trendlines.", "https://github.com/anicajanjic/climate-hunger-analysis", "Climate & Global Hunger Correlation", 8, "Python, pandas, NumPy, Matplotlib", 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "ProjectId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "ProjectId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "ProjectId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "ProjectId",
                keyValue: 4);
        }
    }
}
