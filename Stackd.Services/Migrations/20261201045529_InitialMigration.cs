using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Stackd.Services.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Components",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Type = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    LogoUrl = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Components", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "ComponentDependencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ComponentId = table.Column<int>(type: "INTEGER", nullable: false),
                    DependsOnComponentId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComponentDependencies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ComponentDependencies_Components_ComponentId",
                        column: x => x.ComponentId,
                        principalTable: "Components",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ComponentDependencies_Components_DependsOnComponentId",
                        column: x => x.DependsOnComponentId,
                        principalTable: "Components",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ComponentLinks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DisplayName = table.Column<string>(type: "TEXT", nullable: false),
                    Url = table.Column<string>(type: "TEXT", nullable: false),
                    LinkType = table.Column<string>(type: "TEXT", nullable: false),
                    ComponentId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComponentLinks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ComponentLinks_Components_ComponentId",
                        column: x => x.ComponentId,
                        principalTable: "Components",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ComponentProCons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Text = table.Column<string>(type: "TEXT", nullable: false),
                    IsPro = table.Column<bool>(type: "INTEGER", nullable: false),
                    ComponentId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComponentProCons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ComponentProCons_Components_ComponentId",
                        column: x => x.ComponentId,
                        principalTable: "Components",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Text = table.Column<string>(type: "TEXT", nullable: false),
                    Rating = table.Column<double>(type: "REAL", nullable: false),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ComponentId = table.Column<int>(type: "INTEGER", nullable: true),
                    ProjectName = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_Components_ComponentId",
                        column: x => x.ComponentId,
                        principalTable: "Components",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ComponentTags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ComponentId = table.Column<int>(type: "INTEGER", nullable: false),
                    TagId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComponentTags", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ComponentTags_Components_ComponentId",
                        column: x => x.ComponentId,
                        principalTable: "Components",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ComponentTags_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    ProjectId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProjectName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    GitHubLink = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Tools = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Rating = table.Column<int>(type: "INTEGER", nullable: false),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.ProjectId);
                    table.ForeignKey(
                        name: "FK_Projects_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    TicketId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    DateSubmitted = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Type = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.TicketId);
                    table.ForeignKey(
                        name: "FK_Tickets_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Components",
                columns: new[] { "Id", "Description", "LogoUrl", "Name", "Type" },
                values: new object[,]
                {
                    { 1, "A high-level, dynamically typed language known for readable syntax and a huge ecosystem for scripting, web, automation, and data science.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/python/python-original.svg", "Python", "Language" },
                    { 2, "A low-level, compiled systems language that gives direct control over memory. The foundation of most operating systems and embedded software.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/c/c-original.svg", "C", "Language" },
                    { 3, "A compiled language that extends C with classes, templates, and a rich standard library. Used for games, engines, and performance-critical software.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/cplusplus/cplusplus-original.svg", "C++", "Language" },
                    { 4, "A modern, statically typed, object-oriented language by Microsoft running on .NET. Used for web, desktop, enterprise, and game development.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/csharp/csharp-original.svg", "C#", "Language" },
                    { 5, "A statically typed, object-oriented language that runs on the JVM. Widely used for enterprise backends and Android apps.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/java/java-original.svg", "Java", "Language" },
                    { 6, "A simple, compiled language by Google designed for fast builds and easy concurrency. Popular for cloud services and CLI tools.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/go/go-original.svg", "Go", "Language" },
                    { 7, "A compiled systems language that guarantees memory safety without a garbage collector through its ownership model.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/rust/rust-original.svg", "Rust", "Language" },
                    { 8, "The scripting language of the web. Runs in every browser and, through runtimes like Node.js, on servers too.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/javascript/javascript-original.svg", "JavaScript", "Language" },
                    { 9, "A typed superset of JavaScript that compiles to plain JavaScript, adding static types to catch errors before runtime.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/typescript/typescript-original.svg", "TypeScript", "Language" },
                    { 10, "The standard markup language for structuring content on the web.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/html5/html5-original.svg", "HTML", "Markup Language" },
                    { 11, "The language used to style and lay out web pages, from colors and fonts to responsive grids and animations.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/css3/css3-original.svg", "CSS", "Style Sheet Language" },
                    { 12, "The standard language for creating, querying, and managing data in relational databases.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/azuresqldatabase/azuresqldatabase-original.svg", "SQL", "Query Language" },
                    { 13, "A JavaScript library by Meta for building user interfaces out of reusable components.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/react/react-original.svg", "React", "Library" },
                    { 14, "Microsoft's cross-platform framework for building web apps, MVC sites, and Web APIs with C#.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/dotnetcore/dotnetcore-original.svg", "ASP.NET Core", "Framework" },
                    { 15, "A small, self-contained, serverless SQL database engine that stores the whole database in a single file.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/sqlite/sqlite-original.svg", "SQLite", "Database" },
                    { 16, "A cross-platform game engine using C# scripting, popular for indie, mobile, and VR/AR games.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/unity/unity-original.svg", "Unity", "Game Engine" },
                    { 17, "Epic Games' high-end game engine using C++ and Blueprints visual scripting, known for cutting-edge graphics.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/unrealengine/unrealengine-original.svg", "Unreal Engine", "Game Engine" },
                    { 18, "A free, lightweight, extensible code editor by Microsoft that supports almost every language through extensions.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/vscode/vscode-original.svg", "Visual Studio Code", "IDE" },
                    { 19, "Microsoft's full-featured IDE for .NET and C++ development, with powerful debugging and designers.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/visualstudio/visualstudio-original.svg", "Visual Studio", "IDE" },
                    { 20, "The core Python library for fast numerical computing with multi-dimensional arrays.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/numpy/numpy-original.svg", "NumPy", "Library" },
                    { 21, "A JavaScript runtime built on Chrome's V8 engine that lets JavaScript run on servers and the command line.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/nodejs/nodejs-original.svg", "Node.js", "Runtime" },
                    { 22, "A distributed version control system for tracking changes in code and collaborating with others.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/git/git-original.svg", "Git", "Tool" },
                    { 23, "A popular CSS framework with a responsive grid and ready-made UI components.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/bootstrap/bootstrap-original.svg", "Bootstrap", "Framework" },
                    { 24, "Microsoft's object-relational mapper (ORM) for .NET that lets you work with a database using C# classes.", null, "Entity Framework Core", "Library" },
                    { 25, "A platform for packaging apps and their dependencies into containers that run the same everywhere.", "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/docker/docker-original.svg", "Docker", "Tool" }
                });

            migrationBuilder.InsertData(
                table: "Tags",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Scripting" },
                    { 2, "Backend" },
                    { 3, "Data Science" },
                    { 4, "Machine Learning" },
                    { 5, "Automation" },
                    { 6, "Cross-platform" },
                    { 7, "Systems" },
                    { 8, "Embedded" },
                    { 9, "Operating Systems" },
                    { 10, "Performance" },
                    { 11, "Compiled" },
                    { 12, "Game Dev" },
                    { 13, "Desktop" },
                    { 14, "Web" },
                    { 15, "Enterprise" },
                    { 16, "Object-Oriented" },
                    { 17, "Android" },
                    { 18, "Mobile" },
                    { 19, "Cloud" },
                    { 20, "Concurrency" },
                    { 21, "CLI" },
                    { 22, "Microservices" },
                    { 23, "Memory Safety" },
                    { 24, "WebAssembly" },
                    { 25, "Frontend" },
                    { 26, "Static Typing" },
                    { 27, "Markup" },
                    { 28, "Styling" },
                    { 29, "Responsive Design" },
                    { 30, "Database" },
                    { 31, "Data" },
                    { 32, "Querying" },
                    { 33, "UI" },
                    { 34, "Single Page App" },
                    { 35, "MVC" },
                    { 36, "Web API" },
                    { 37, "Lightweight" },
                    { 38, "3D" },
                    { 39, "2D" },
                    { 40, "VR" },
                    { 41, "High Fidelity Graphics" },
                    { 42, "Film" },
                    { 43, "Editor" },
                    { 44, "Tooling" },
                    { 45, "Extensions" },
                    { 46, "IDE" },
                    { 47, "Debugging" },
                    { 48, ".NET" },
                    { 49, "Windows" },
                    { 50, "Math" },
                    { 51, "Scientific Computing" },
                    { 52, "Real-time" },
                    { 53, "Version Control" },
                    { 54, "Collaboration" },
                    { 55, "ORM" },
                    { 56, "DevOps" },
                    { 57, "Deployment" },
                    { 58, "Containers" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Email", "Password", "PhoneNumber", "UserName" },
                values: new object[,]
                {
                    { 1, "anicajanjic@gmail.com", "Password123", "905-123-4567", "Anica Janjic" },
                    { 2, "alexriv@hotmail.com", "Secure657", "617-987-6543", "Alex Rivera" },
                    { 3, "johndoe@yahoo.com", "Rainbow675", "416-956-6589", "John Doe" },
                    { 4, "connormccain@gmail.com", "December2026", "289-502-2759", "Connor Mccain" },
                    { 5, "jane04smith@hotmail.com", "Christmas2025", "905-854-4587", "Jane Smith" }
                });

            migrationBuilder.InsertData(
                table: "ComponentDependencies",
                columns: new[] { "Id", "ComponentId", "DependsOnComponentId" },
                values: new object[,]
                {
                    { 1, 9, 8 },
                    { 2, 11, 10 },
                    { 3, 13, 8 },
                    { 4, 13, 10 },
                    { 5, 13, 11 },
                    { 6, 14, 4 },
                    { 7, 15, 12 },
                    { 8, 16, 4 },
                    { 9, 17, 3 },
                    { 10, 20, 1 },
                    { 11, 21, 8 },
                    { 12, 23, 10 },
                    { 13, 23, 11 },
                    { 14, 24, 4 },
                    { 15, 24, 12 }
                });

            migrationBuilder.InsertData(
                table: "ComponentLinks",
                columns: new[] { "Id", "ComponentId", "DisplayName", "LinkType", "Url" },
                values: new object[,]
                {
                    { 1, 1, "Python Documentation", "Documentation", "https://docs.python.org/3/" },
                    { 2, 1, "Django", "PopularProject", "https://github.com/django/django" },
                    { 3, 1, "PyTorch", "PopularProject", "https://github.com/pytorch/pytorch" },
                    { 4, 2, "C Reference (cppreference)", "Documentation", "https://en.cppreference.com/w/c" },
                    { 5, 2, "Linux Kernel", "PopularProject", "https://github.com/torvalds/linux" },
                    { 6, 2, "Redis", "PopularProject", "https://github.com/redis/redis" },
                    { 7, 3, "C++ Reference (cppreference)", "Documentation", "https://en.cppreference.com/w/cpp" },
                    { 8, 3, "Get Started (isocpp.org)", "Documentation", "https://isocpp.org/get-started" },
                    { 9, 3, "Godot Engine", "PopularProject", "https://github.com/godotengine/godot" },
                    { 10, 3, "Electron", "PopularProject", "https://github.com/electron/electron" },
                    { 11, 4, "C# Documentation", "Documentation", "https://learn.microsoft.com/dotnet/csharp/" },
                    { 12, 4, "ASP.NET Core", "PopularProject", "https://github.com/dotnet/aspnetcore" },
                    { 13, 4, "Jellyfin", "PopularProject", "https://github.com/jellyfin/jellyfin" },
                    { 14, 5, "Java Documentation", "Documentation", "https://docs.oracle.com/en/java/" },
                    { 15, 5, "Spring Boot", "PopularProject", "https://github.com/spring-projects/spring-boot" },
                    { 16, 5, "Elasticsearch", "PopularProject", "https://github.com/elastic/elasticsearch" },
                    { 17, 6, "Go Documentation", "Documentation", "https://go.dev/doc/" },
                    { 18, 6, "Kubernetes", "PopularProject", "https://github.com/kubernetes/kubernetes" },
                    { 19, 6, "Hugo", "PopularProject", "https://github.com/gohugoio/hugo" },
                    { 20, 7, "The Rust Book", "Documentation", "https://doc.rust-lang.org/book/" },
                    { 21, 7, "Rust Standard Library", "Documentation", "https://doc.rust-lang.org/std/" },
                    { 22, 7, "Deno", "PopularProject", "https://github.com/denoland/deno" },
                    { 23, 7, "ripgrep", "PopularProject", "https://github.com/BurntSushi/ripgrep" },
                    { 24, 8, "MDN JavaScript Docs", "Documentation", "https://developer.mozilla.org/docs/Web/JavaScript" },
                    { 25, 8, "Vue.js", "PopularProject", "https://github.com/vuejs/core" },
                    { 26, 8, "Express", "PopularProject", "https://github.com/expressjs/express" },
                    { 27, 9, "TypeScript Documentation", "Documentation", "https://www.typescriptlang.org/docs/" },
                    { 28, 9, "Visual Studio Code", "PopularProject", "https://github.com/microsoft/vscode" },
                    { 29, 9, "Angular", "PopularProject", "https://github.com/angular/angular" },
                    { 30, 10, "MDN HTML Docs", "Documentation", "https://developer.mozilla.org/docs/Web/HTML" },
                    { 31, 10, "HTML5 Boilerplate", "PopularProject", "https://github.com/h5bp/html5-boilerplate" },
                    { 32, 11, "MDN CSS Docs", "Documentation", "https://developer.mozilla.org/docs/Web/CSS" },
                    { 33, 11, "Animate.css", "PopularProject", "https://github.com/animate-css/animate.css" },
                    { 34, 12, "W3Schools SQL Tutorial", "Documentation", "https://www.w3schools.com/sql/" },
                    { 35, 12, "PostgreSQL SQL Reference", "Documentation", "https://www.postgresql.org/docs/current/sql.html" },
                    { 36, 12, "PostgreSQL", "PopularProject", "https://github.com/postgres/postgres" },
                    { 37, 13, "React Documentation", "Documentation", "https://react.dev/" },
                    { 38, 13, "Next.js", "PopularProject", "https://github.com/vercel/next.js" },
                    { 39, 13, "Excalidraw", "PopularProject", "https://github.com/excalidraw/excalidraw" },
                    { 40, 14, "ASP.NET Core Documentation", "Documentation", "https://learn.microsoft.com/aspnet/core/" },
                    { 41, 14, "Bitwarden Server", "PopularProject", "https://github.com/bitwarden/server" },
                    { 42, 14, "Orchard Core", "PopularProject", "https://github.com/OrchardCMS/OrchardCore" },
                    { 43, 15, "SQLite Documentation", "Documentation", "https://www.sqlite.org/docs.html" },
                    { 44, 15, "DB Browser for SQLite", "PopularProject", "https://github.com/sqlitebrowser/sqlitebrowser" },
                    { 45, 16, "Unity Manual", "Documentation", "https://docs.unity3d.com/Manual/" },
                    { 46, 16, "Unity ML-Agents", "PopularProject", "https://github.com/Unity-Technologies/ml-agents" },
                    { 47, 17, "Unreal Engine Documentation", "Documentation", "https://dev.epicgames.com/documentation/en-us/unreal-engine" },
                    { 48, 17, "Unreal Engine Source", "PopularProject", "https://github.com/EpicGames/UnrealEngine" },
                    { 49, 18, "VS Code Documentation", "Documentation", "https://code.visualstudio.com/docs" },
                    { 50, 18, "VS Code Source", "PopularProject", "https://github.com/microsoft/vscode" },
                    { 51, 19, "Visual Studio Documentation", "Documentation", "https://learn.microsoft.com/visualstudio/" },
                    { 52, 19, "Roslyn (.NET Compiler)", "PopularProject", "https://github.com/dotnet/roslyn" },
                    { 53, 20, "NumPy Documentation", "Documentation", "https://numpy.org/doc/stable/" },
                    { 54, 20, "pandas", "PopularProject", "https://github.com/pandas-dev/pandas" },
                    { 55, 20, "scikit-learn", "PopularProject", "https://github.com/scikit-learn/scikit-learn" },
                    { 56, 21, "Node.js API Docs", "Documentation", "https://nodejs.org/docs/latest/api/" },
                    { 57, 21, "Express", "PopularProject", "https://github.com/expressjs/express" },
                    { 58, 21, "NestJS", "PopularProject", "https://github.com/nestjs/nest" },
                    { 59, 22, "Git Documentation", "Documentation", "https://git-scm.com/doc" },
                    { 60, 22, "Git Source", "PopularProject", "https://github.com/git/git" },
                    { 61, 23, "Bootstrap Documentation", "Documentation", "https://getbootstrap.com/docs/" },
                    { 62, 23, "Bootstrap Source", "PopularProject", "https://github.com/twbs/bootstrap" },
                    { 63, 24, "EF Core Documentation", "Documentation", "https://learn.microsoft.com/ef/core/" },
                    { 64, 24, "EF Core Source", "PopularProject", "https://github.com/dotnet/efcore" },
                    { 65, 25, "Docker Documentation", "Documentation", "https://docs.docker.com/" },
                    { 66, 25, "Docker Compose", "PopularProject", "https://github.com/docker/compose" },
                    { 67, 25, "Moby", "PopularProject", "https://github.com/moby/moby" }
                });

            migrationBuilder.InsertData(
                table: "ComponentProCons",
                columns: new[] { "Id", "ComponentId", "IsPro", "Text" },
                values: new object[,]
                {
                    { 1, 1, true, "Very readable, beginner-friendly syntax" },
                    { 2, 1, true, "Massive library ecosystem (PyPI)" },
                    { 3, 1, true, "Dominant in data science and machine learning" },
                    { 4, 1, false, "Slower than compiled languages" },
                    { 5, 1, false, "Dynamic typing hides bugs until runtime" },
                    { 6, 1, false, "The GIL limits true multithreading" },
                    { 7, 2, true, "Extremely fast and lightweight" },
                    { 8, 2, true, "Runs on virtually every platform" },
                    { 9, 2, true, "Direct hardware and memory access" },
                    { 10, 2, false, "Manual memory management" },
                    { 11, 2, false, "No built-in safety against buffer overflows" },
                    { 12, 2, false, "Small standard library" },
                    { 13, 3, true, "Very high performance" },
                    { 14, 3, true, "Zero-cost abstractions" },
                    { 15, 3, true, "Industry standard for game engines" },
                    { 16, 3, false, "Complex, huge language" },
                    { 17, 3, false, "Long compile times" },
                    { 18, 3, false, "Easy to write memory bugs" },
                    { 19, 4, true, "Strong typing with great tooling" },
                    { 20, 4, true, "LINQ and async/await built in" },
                    { 21, 4, true, "Used by both ASP.NET and Unity" },
                    { 22, 4, false, "Mostly tied to the .NET ecosystem" },
                    { 23, 4, false, "Verbose compared to scripting languages" },
                    { 24, 4, false, "Larger runtime footprint" },
                    { 25, 5, true, "Write once, run anywhere (JVM)" },
                    { 26, 5, true, "Mature, stable ecosystem" },
                    { 27, 5, true, "Huge job market" },
                    { 28, 5, false, "Verbose boilerplate" },
                    { 29, 5, false, "Slow startup times" },
                    { 30, 5, false, "Heavy memory usage" },
                    { 31, 6, true, "Goroutines make concurrency easy" },
                    { 32, 6, true, "Very fast compile times" },
                    { 33, 6, true, "Compiles to a single binary" },
                    { 34, 6, false, "Verbose error handling" },
                    { 35, 6, false, "Minimal language features by design" },
                    { 36, 6, false, "Smaller GUI and game ecosystem" },
                    { 37, 7, true, "Memory safety without garbage collection" },
                    { 38, 7, true, "C/C++ level performance" },
                    { 39, 7, true, "Excellent package manager (Cargo)" },
                    { 40, 7, false, "Steep learning curve" },
                    { 41, 7, false, "The borrow checker can slow you down" },
                    { 42, 7, false, "Long compile times" },
                    { 43, 8, true, "Runs in every browser" },
                    { 44, 8, true, "Same language on frontend and backend" },
                    { 45, 8, true, "Enormous npm ecosystem" },
                    { 46, 8, false, "Loose typing and odd coercion rules" },
                    { 47, 8, false, "Ecosystem churn" },
                    { 48, 8, false, "Inconsistent legacy features" },
                    { 49, 9, true, "Catches type errors at compile time" },
                    { 50, 9, true, "Great editor autocomplete" },
                    { 51, 9, true, "Works with any JavaScript library" },
                    { 52, 9, false, "Extra build step" },
                    { 53, 9, false, "Complex type gymnastics" },
                    { 54, 9, false, "Types can drift from runtime reality" },
                    { 55, 10, true, "Universal browser support" },
                    { 56, 10, true, "Simple to learn" },
                    { 57, 10, true, "Built-in semantics and accessibility" },
                    { 58, 10, false, "Not a programming language (no logic)" },
                    { 59, 10, false, "Needs CSS and JavaScript for anything dynamic" },
                    { 60, 11, true, "Flexbox and Grid make layout powerful" },
                    { 61, 11, true, "Variables and animations built in" },
                    { 62, 11, true, "Supported everywhere" },
                    { 63, 11, false, "Global scope causes conflicts" },
                    { 64, 11, false, "Specificity rules get confusing" },
                    { 65, 11, false, "Cross-browser quirks" },
                    { 66, 12, true, "Declarative and readable" },
                    { 67, 12, true, "Works across most relational databases" },
                    { 68, 12, true, "Powerful joins and aggregation" },
                    { 69, 12, false, "Dialects differ between databases" },
                    { 70, 12, false, "Complex queries get hard to read" },
                    { 71, 12, false, "Not suited to unstructured data" },
                    { 72, 13, true, "Component-based and reusable" },
                    { 73, 13, true, "Huge community and ecosystem" },
                    { 74, 13, true, "Virtual DOM keeps updates fast" },
                    { 75, 13, false, "Only the view layer (you pick routing, state, etc.)" },
                    { 76, 13, false, "JSX has a learning curve" },
                    { 77, 13, false, "Fast-changing best practices" },
                    { 78, 14, true, "Very high performance" },
                    { 79, 14, true, "Built-in dependency injection" },
                    { 80, 14, true, "MVC, Razor Pages, and Web API in one framework" },
                    { 81, 14, false, "Steeper learning curve than lightweight frameworks" },
                    { 82, 14, false, "Mostly enterprise-focused community" },
                    { 83, 14, false, "Lots of configuration" },
                    { 84, 15, true, "No server to install or configure" },
                    { 85, 15, true, "Whole database is one file" },
                    { 86, 15, true, "Great for local and embedded apps" },
                    { 87, 15, false, "Limited concurrent writes" },
                    { 88, 15, false, "Not built for large multi-user systems" },
                    { 89, 15, false, "Fewer data types than full databases" },
                    { 90, 16, true, "Targets almost every platform" },
                    { 91, 16, true, "Huge asset store" },
                    { 92, 16, true, "Beginner-friendly editor" },
                    { 93, 16, false, "Licensing and pricing changes" },
                    { 94, 16, false, "Large projects get slow" },
                    { 95, 16, false, "Weaker high-end graphics than Unreal" },
                    { 96, 17, true, "Top-tier graphics out of the box" },
                    { 97, 17, true, "Blueprints allow coding without code" },
                    { 98, 17, true, "Full engine source available" },
                    { 99, 17, false, "Heavy hardware requirements" },
                    { 100, 17, false, "C++ side is complex" },
                    { 101, 17, false, "Royalty on high revenue" },
                    { 102, 18, true, "Free and fast" },
                    { 103, 18, true, "Massive extension marketplace" },
                    { 104, 18, true, "Built-in Git and terminal" },
                    { 105, 18, false, "Needs extensions to match a full IDE" },
                    { 106, 18, false, "Electron app uses a lot of memory" },
                    { 107, 18, false, "Extension conflicts" },
                    { 108, 19, true, "Best-in-class debugger" },
                    { 109, 19, true, "Deep .NET and C++ integration" },
                    { 110, 19, true, "Built-in database and test tools" },
                    { 111, 19, false, "Heavy and slow to start" },
                    { 112, 19, false, "Windows-focused" },
                    { 113, 19, false, "Paid tiers for teams" },
                    { 114, 20, true, "Fast array math backed by C" },
                    { 115, 20, true, "Foundation of the Python data stack" },
                    { 116, 20, true, "Clean vectorized syntax" },
                    { 117, 20, false, "Only works within Python" },
                    { 118, 20, false, "Arrays must fit in memory" },
                    { 119, 20, false, "Broadcasting rules confuse beginners" },
                    { 120, 21, true, "JavaScript on the backend" },
                    { 121, 21, true, "Great for real-time and I/O-heavy apps" },
                    { 122, 21, true, "npm has a package for everything" },
                    { 123, 21, false, "Single-threaded CPU work blocks the loop" },
                    { 124, 21, false, "Dependency bloat" },
                    { 125, 21, false, "Callback/async complexity" },
                    { 126, 22, true, "Industry standard" },
                    { 127, 22, true, "Branching and merging are cheap" },
                    { 128, 22, true, "Works fully offline" },
                    { 129, 22, false, "Confusing commands for beginners" },
                    { 130, 22, false, "Bad with large binary files" },
                    { 131, 22, false, "Merge conflicts can be painful" },
                    { 132, 23, true, "Fast to prototype" },
                    { 133, 23, true, "Responsive grid out of the box" },
                    { 134, 23, true, "Consistent cross-browser styling" },
                    { 135, 23, false, "Sites tend to look the same" },
                    { 136, 23, false, "Heavy if you only need a little" },
                    { 137, 23, false, "Overriding styles gets messy" },
                    { 138, 24, true, "Work with data as C# objects" },
                    { 139, 24, true, "Migrations keep schema in code" },
                    { 140, 24, true, "LINQ queries instead of raw SQL" },
                    { 141, 24, false, "Generated SQL can be inefficient" },
                    { 142, 24, false, "Hides what the database is doing" },
                    { 143, 24, false, "Migrations can get messy in teams" },
                    { 144, 25, true, "Same environment on every machine" },
                    { 145, 25, true, "Easy to spin up databases and services" },
                    { 146, 25, true, "Industry standard for deployment" },
                    { 147, 25, false, "Learning curve for networking and volumes" },
                    { 148, 25, false, "Slower file access on Windows/macOS" },
                    { 149, 25, false, "Images can get large" }
                });

            migrationBuilder.InsertData(
                table: "ComponentTags",
                columns: new[] { "Id", "ComponentId", "TagId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 1, 2 },
                    { 3, 1, 3 },
                    { 4, 1, 4 },
                    { 5, 1, 5 },
                    { 6, 1, 6 },
                    { 7, 2, 7 },
                    { 8, 2, 8 },
                    { 9, 2, 9 },
                    { 10, 2, 10 },
                    { 11, 2, 11 },
                    { 12, 3, 7 },
                    { 13, 3, 12 },
                    { 14, 3, 10 },
                    { 15, 3, 13 },
                    { 16, 3, 11 },
                    { 17, 4, 2 },
                    { 18, 4, 14 },
                    { 19, 4, 13 },
                    { 20, 4, 12 },
                    { 21, 4, 15 },
                    { 22, 4, 16 },
                    { 23, 5, 2 },
                    { 24, 5, 15 },
                    { 25, 5, 17 },
                    { 26, 5, 18 },
                    { 27, 5, 16 },
                    { 28, 5, 6 },
                    { 29, 6, 2 },
                    { 30, 6, 19 },
                    { 31, 6, 20 },
                    { 32, 6, 21 },
                    { 33, 6, 11 },
                    { 34, 6, 22 },
                    { 35, 7, 7 },
                    { 36, 7, 10 },
                    { 37, 7, 23 },
                    { 38, 7, 21 },
                    { 39, 7, 24 },
                    { 40, 7, 11 },
                    { 41, 8, 14 },
                    { 42, 8, 25 },
                    { 43, 8, 2 },
                    { 44, 8, 1 },
                    { 45, 8, 6 },
                    { 46, 9, 14 },
                    { 47, 9, 25 },
                    { 48, 9, 2 },
                    { 49, 9, 26 },
                    { 50, 10, 14 },
                    { 51, 10, 25 },
                    { 52, 10, 27 },
                    { 53, 11, 14 },
                    { 54, 11, 25 },
                    { 55, 11, 28 },
                    { 56, 11, 29 },
                    { 57, 12, 30 },
                    { 58, 12, 31 },
                    { 59, 12, 2 },
                    { 60, 12, 32 },
                    { 61, 13, 14 },
                    { 62, 13, 25 },
                    { 63, 13, 33 },
                    { 64, 13, 34 },
                    { 65, 14, 14 },
                    { 66, 14, 2 },
                    { 67, 14, 35 },
                    { 68, 14, 36 },
                    { 69, 14, 15 },
                    { 70, 14, 6 },
                    { 71, 15, 30 },
                    { 72, 15, 8 },
                    { 73, 15, 18 },
                    { 74, 15, 13 },
                    { 75, 15, 37 },
                    { 76, 16, 12 },
                    { 77, 16, 38 },
                    { 78, 16, 39 },
                    { 79, 16, 18 },
                    { 80, 16, 40 },
                    { 81, 16, 6 },
                    { 82, 17, 12 },
                    { 83, 17, 38 },
                    { 84, 17, 41 },
                    { 85, 17, 40 },
                    { 86, 17, 42 },
                    { 87, 18, 43 },
                    { 88, 18, 44 },
                    { 89, 18, 6 },
                    { 90, 18, 45 },
                    { 91, 19, 46 },
                    { 92, 19, 44 },
                    { 93, 19, 47 },
                    { 94, 19, 48 },
                    { 95, 19, 49 },
                    { 96, 20, 3 },
                    { 97, 20, 50 },
                    { 98, 20, 4 },
                    { 99, 20, 51 },
                    { 100, 21, 2 },
                    { 101, 21, 36 },
                    { 102, 21, 52 },
                    { 103, 21, 21 },
                    { 104, 21, 6 },
                    { 105, 22, 53 },
                    { 106, 22, 44 },
                    { 107, 22, 54 },
                    { 108, 22, 21 },
                    { 109, 23, 14 },
                    { 110, 23, 25 },
                    { 111, 23, 28 },
                    { 112, 23, 29 },
                    { 113, 23, 33 },
                    { 114, 24, 30 },
                    { 115, 24, 55 },
                    { 116, 24, 2 },
                    { 117, 24, 48 },
                    { 118, 25, 56 },
                    { 119, 25, 57 },
                    { 120, 25, 58 },
                    { 121, 25, 19 },
                    { 122, 25, 44 }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "ComponentId", "Date", "ProjectName", "Rating", "Text" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9.1999999999999993, "My go-to for anything quick. Scripts that would take an hour in Java take ten minutes here." },
                    { 2, 1, new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7.7999999999999998, "Love it for data work, but performance hurt us on a backend service. Had to rewrite the hot path." },
                    { 3, 2, new DateTime(2025, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8.0, "Taught me how memory actually works. Painful but worth it." },
                    { 4, 2, new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6.4000000000000004, "Great for embedded, but I spent more time chasing segfaults than writing features." },
                    { 5, 3, new DateTime(2026, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7.5, "Unmatched speed for our physics sim. Templates errors are still unreadable though." },
                    { 6, 3, new DateTime(2026, 7, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6.9000000000000004, "Powerful, but the language is so big that every team uses a different subset." },
                    { 7, 4, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9.0, "LINQ alone makes it worth it. Tooling in Visual Studio is excellent." },
                    { 8, 4, new DateTime(2026, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8.5, "Used it for Unity and ASP.NET. Nice that one language covers both." },
                    { 9, 5, new DateTime(2025, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7.0, "Rock solid for enterprise, but the boilerplate gets old fast." },
                    { 10, 5, new DateTime(2026, 5, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7.5999999999999996, "Modern Java (records, var, streams) is way nicer than what I learned in first year." },
                    { 11, 6, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8.6999999999999993, "Built a microservice in a weekend. Goroutines are as easy as everyone says." },
                    { 12, 6, new DateTime(2026, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7.0999999999999996, "Simple and fast, but writing if err != nil fifty times a file wears on you." },
                    { 13, 7, new DateTime(2026, 7, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9.4000000000000004, "Once it compiles, it just works. Cargo is the best package manager I've used." },
                    { 14, 7, new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6.7999999999999998, "Fought the borrow checker for two weeks straight. Rewarding, but not for deadlines." },
                    { 15, 8, new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7.2999999999999998, "You can't avoid it on the web. Fine once you learn its quirks." },
                    { 16, 8, new DateTime(2025, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6.0, "[] + {} is a string. Need I say more? Switched to TypeScript." },
                    { 17, 9, new DateTime(2026, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9.0999999999999996, "Caught so many bugs before runtime. Would never start a JS project without it now." },
                    { 18, 9, new DateTime(2026, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8.1999999999999993, "Great autocomplete. Some library types are a nightmare to read though." },
                    { 19, 10, new DateTime(2025, 9, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8.0, "Simple and does its job. Learning semantic tags made my sites way more accessible." },
                    { 20, 10, new DateTime(2026, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7.4000000000000004, "Easy to pick up, but useless alone. You always need CSS and JS with it." },
                    { 21, 11, new DateTime(2026, 4, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7.7000000000000002, "Flexbox and Grid changed everything. CSS variables make theming easy." },
                    { 22, 11, new DateTime(2026, 8, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5.9000000000000004, "Centering a div should not take this long. Specificity wars are real." },
                    { 23, 12, new DateTime(2026, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8.9000000000000004, "Every developer should learn it. Joins clicked for me in this course." },
                    { 24, 12, new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7.5, "Powerful, but every database has its own dialect, which is annoying when switching." },
                    { 25, 13, new DateTime(2026, 7, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8.5999999999999996, "Components make big UIs manageable. Hooks took a while to understand." },
                    { 26, 13, new DateTime(2026, 2, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7.2000000000000002, "Great library, but you have to pick a router, state manager, and build tool yourself." },
                    { 27, 14, new DateTime(2026, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8.4000000000000004, "Dependency injection built in is great. MVC structure keeps the project organized." },
                    { 28, 14, new DateTime(2026, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7.0, "Solid and fast, but there's a lot of setup and config to learn before you're productive." },
                    { 29, 15, new DateTime(2026, 9, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9.0, "Zero setup. Perfect for school projects and local apps." },
                    { 30, 15, new DateTime(2026, 6, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7.2999999999999998, "Great until multiple users write at once. Moved to Postgres for production." },
                    { 31, 16, new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8.3000000000000007, "Made my first game in a month. The asset store saved me tons of time." },
                    { 32, 16, new DateTime(2026, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6.5, "The pricing drama made me nervous to commit long term. Editor is still great." },
                    { 33, 17, new DateTime(2026, 5, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8.8000000000000007, "Graphics are unbelievable straight out of the box. Blueprints are fun to prototype with." },
                    { 34, 17, new DateTime(2026, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6.7000000000000002, "My laptop could barely run the editor. C++ side has a steep curve." },
                    { 35, 18, new DateTime(2026, 4, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9.3000000000000007, "Use it for literally everything. Extensions cover any language I need." },
                    { 36, 18, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8.0999999999999996, "Fast and flexible, but it gets sluggish once you install too many extensions." },
                    { 37, 19, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8.5, "The debugger is unmatched for C#. Package Manager Console makes migrations easy." },
                    { 38, 19, new DateTime(2026, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6.5999999999999996, "Takes forever to load and eats RAM. Overkill for small projects." },
                    { 39, 20, new DateTime(2026, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9.0, "Replaced all my slow Python loops with vectorized ops. Massive speedup." },
                    { 40, 20, new DateTime(2026, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7.9000000000000004, "Essential for data science, but broadcasting errors confused me at first." },
                    { 41, 21, new DateTime(2026, 8, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8.1999999999999993, "Same language front and back made our small team way faster." },
                    { 42, 21, new DateTime(2026, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6.9000000000000004, "node_modules was 400MB for a to-do app. Works great otherwise." },
                    { 43, 22, new DateTime(2025, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9.5, "Can't imagine working on a team without it. Branches saved our project twice." },
                    { 44, 22, new DateTime(2026, 9, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7.0, "Essential, but merge conflicts on binary files were a nightmare for our group." },
                    { 45, 23, new DateTime(2026, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7.7999999999999998, "Got a responsive layout running in an afternoon. Great for class projects." },
                    { 46, 23, new DateTime(2026, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6.2000000000000002, "Every site looks like a Bootstrap site unless you put real work into theming." },
                    { 47, 24, new DateTime(2026, 10, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8.3000000000000007, "Code-first with migrations is so convenient. Seeding with HasData is easy too." },
                    { 48, 24, new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6.7999999999999998, "Convenient, but I had to log the generated SQL to find out why a page was slow." },
                    { 49, 25, new DateTime(2026, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8.6999999999999993, "\"Works on my machine\" is finally not an excuse. Spinning up databases is trivial." },
                    { 50, 25, new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7.0999999999999996, "Great once it's set up, but networking between containers took me a full day to figure out." }
                });

            migrationBuilder.InsertData(
                table: "Tickets",
                columns: new[] { "TicketId", "DateSubmitted", "Description", "Status", "Title", "Type", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Please add F# under functional and .NET programming languages for data processing and domain modeling.", "Open", "Missing language: F#", "Missing Language", 1 },
                    { 2, new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Please add Visual Studio IDE to the development tools list with .NET and C# workflow details.", "In Progress", "Missing Tool: Visual Studio", "Missing Tool", 4 },
                    { 3, new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Please add MongoDB under databases along with document-model pros and cons.", "Resolved", "Missing Tool: MongoDb", "Missing Tool", 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ComponentDependencies_ComponentId",
                table: "ComponentDependencies",
                column: "ComponentId");

            migrationBuilder.CreateIndex(
                name: "IX_ComponentDependencies_DependsOnComponentId",
                table: "ComponentDependencies",
                column: "DependsOnComponentId");

            migrationBuilder.CreateIndex(
                name: "IX_ComponentLinks_ComponentId",
                table: "ComponentLinks",
                column: "ComponentId");

            migrationBuilder.CreateIndex(
                name: "IX_ComponentProCons_ComponentId",
                table: "ComponentProCons",
                column: "ComponentId");

            migrationBuilder.CreateIndex(
                name: "IX_ComponentTags_ComponentId",
                table: "ComponentTags",
                column: "ComponentId");

            migrationBuilder.CreateIndex(
                name: "IX_ComponentTags_TagId",
                table: "ComponentTags",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_UserId",
                table: "Projects",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ComponentId",
                table: "Reviews",
                column: "ComponentId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_UserId",
                table: "Tickets",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ComponentDependencies");

            migrationBuilder.DropTable(
                name: "ComponentLinks");

            migrationBuilder.DropTable(
                name: "ComponentProCons");

            migrationBuilder.DropTable(
                name: "ComponentTags");

            migrationBuilder.DropTable(
                name: "Projects");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "Tags");

            migrationBuilder.DropTable(
                name: "Components");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
