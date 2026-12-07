using Microsoft.EntityFrameworkCore;
using Stackd.Entities;

namespace Stackd.Services.Seeding
{
    /// <summary>
    /// Author: AC 991786295
    /// Seed data for Components, their child tables (pros/cons, links, tags, dependencies), and Reviews.
    /// Hook it up from the DbContext:
    ///
    /// protected override void OnModelCreating(ModelBuilder modelBuilder)
    /// {
    /// modelBuilder.SeedComponentsAndReviews();
    /// }
    /// </summary>
    public static class ComponentSeedExtension
    {
        /// <summary>
        /// Base URL of the devicon CDN the logos come from.
        /// </summary>
        private const string Icons = "https://cdn.jsdelivr.net/gh/devicons/devicon/icons/";

        /// <summary>
        /// Everything about one component in one place, so the seed stays readable.
        /// It gets expanded into rows for each table in SeedComponentsAndReviews.
        /// </summary>
        private class SeedEntry
        {
            /// <summary>
            /// The component row itself.
            /// </summary>
            public Component Component { get; set; } = new();
            /// <summary>
            /// Its pros.
            /// </summary>
            public string[] Pros { get; set; } = [];
            /// <summary>
            /// Its cons.
            /// </summary>
            public string[] Cons { get; set; } = [];
            /// <summary>
            /// Its tag names (tags are created once and shared).
            /// </summary>
            public string[] Tags { get; set; } = [];
            /// <summary>
            /// Ids of the components it depends on.
            /// </summary>
            public int[] DependsOn { get; set; } = [];
            /// <summary>
            /// Documentation links (name, url).
            /// </summary>
            public (string Name, string Url)[] Docs { get; set; } = [];
            /// <summary>
            /// Popular project links (name, url).
            /// </summary>
            public (string Name, string Url)[] Projects { get; set; } = [];
        }

        private static readonly SeedEntry[] Entries =
        [
            new SeedEntry
            {
                Component = new Component { Id = 1, Name = "Python", Type = "Language", LogoUrl = Icons + "python/python-original.svg",
                    Description = "A high-level, dynamically typed language known for readable syntax and a huge ecosystem for scripting, web, automation, and data science." },
                Pros = ["Very readable, beginner-friendly syntax", "Massive library ecosystem (PyPI)", "Dominant in data science and machine learning"],
                Cons = ["Slower than compiled languages", "Dynamic typing hides bugs until runtime", "The GIL limits true multithreading"],
                Tags = ["Scripting", "Backend", "Data Science", "Machine Learning", "Automation", "Cross-platform"],
                Docs = [("Python Documentation", "https://docs.python.org/3/")],
                Projects = [("Django", "https://github.com/django/django"), ("PyTorch", "https://github.com/pytorch/pytorch")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 2, Name = "C", Type = "Language", LogoUrl = Icons + "c/c-original.svg",
                    Description = "A low-level, compiled systems language that gives direct control over memory. The foundation of most operating systems and embedded software." },
                Pros = ["Extremely fast and lightweight", "Runs on virtually every platform", "Direct hardware and memory access"],
                Cons = ["Manual memory management", "No built-in safety against buffer overflows", "Small standard library"],
                Tags = ["Systems", "Embedded", "Operating Systems", "Performance", "Compiled"],
                Docs = [("C Reference (cppreference)", "https://en.cppreference.com/w/c")],
                Projects = [("Linux Kernel", "https://github.com/torvalds/linux"), ("Redis", "https://github.com/redis/redis")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 3, Name = "C++", Type = "Language", LogoUrl = Icons + "cplusplus/cplusplus-original.svg",
                    Description = "A compiled language that extends C with classes, templates, and a rich standard library. Used for games, engines, and performance-critical software." },
                Pros = ["Very high performance", "Zero-cost abstractions", "Industry standard for game engines"],
                Cons = ["Complex, huge language", "Long compile times", "Easy to write memory bugs"],
                Tags = ["Systems", "Game Dev", "Performance", "Desktop", "Compiled"],
                Docs = [("C++ Reference (cppreference)", "https://en.cppreference.com/w/cpp"), ("Get Started (isocpp.org)", "https://isocpp.org/get-started")],
                Projects = [("Godot Engine", "https://github.com/godotengine/godot"), ("Electron", "https://github.com/electron/electron")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 4, Name = "C#", Type = "Language", LogoUrl = Icons + "csharp/csharp-original.svg",
                    Description = "A modern, statically typed, object-oriented language by Microsoft running on .NET. Used for web, desktop, enterprise, and game development." },
                Pros = ["Strong typing with great tooling", "LINQ and async/await built in", "Used by both ASP.NET and Unity"],
                Cons = ["Mostly tied to the .NET ecosystem", "Verbose compared to scripting languages", "Larger runtime footprint"],
                Tags = ["Backend", "Web", "Desktop", "Game Dev", "Enterprise", "Object-Oriented"],
                Docs = [("C# Documentation", "https://learn.microsoft.com/dotnet/csharp/")],
                Projects = [("ASP.NET Core", "https://github.com/dotnet/aspnetcore"), ("Jellyfin", "https://github.com/jellyfin/jellyfin")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 5, Name = "Java", Type = "Language", LogoUrl = Icons + "java/java-original.svg",
                    Description = "A statically typed, object-oriented language that runs on the JVM. Widely used for enterprise backends and Android apps." },
                Pros = ["Write once, run anywhere (JVM)", "Mature, stable ecosystem", "Huge job market"],
                Cons = ["Verbose boilerplate", "Slow startup times", "Heavy memory usage"],
                Tags = ["Backend", "Enterprise", "Android", "Mobile", "Object-Oriented", "Cross-platform"],
                Docs = [("Java Documentation", "https://docs.oracle.com/en/java/")],
                Projects = [("Spring Boot", "https://github.com/spring-projects/spring-boot"), ("Elasticsearch", "https://github.com/elastic/elasticsearch")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 6, Name = "Go", Type = "Language", LogoUrl = Icons + "go/go-original.svg",
                    Description = "A simple, compiled language by Google designed for fast builds and easy concurrency. Popular for cloud services and CLI tools." },
                Pros = ["Goroutines make concurrency easy", "Very fast compile times", "Compiles to a single binary"],
                Cons = ["Verbose error handling", "Minimal language features by design", "Smaller GUI and game ecosystem"],
                Tags = ["Backend", "Cloud", "Concurrency", "CLI", "Compiled", "Microservices"],
                Docs = [("Go Documentation", "https://go.dev/doc/")],
                Projects = [("Kubernetes", "https://github.com/kubernetes/kubernetes"), ("Hugo", "https://github.com/gohugoio/hugo")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 7, Name = "Rust", Type = "Language", LogoUrl = Icons + "rust/rust-original.svg",
                    Description = "A compiled systems language that guarantees memory safety without a garbage collector through its ownership model." },
                Pros = ["Memory safety without garbage collection", "C/C++ level performance", "Excellent package manager (Cargo)"],
                Cons = ["Steep learning curve", "The borrow checker can slow you down", "Long compile times"],
                Tags = ["Systems", "Performance", "Memory Safety", "CLI", "WebAssembly", "Compiled"],
                Docs = [("The Rust Book", "https://doc.rust-lang.org/book/"), ("Rust Standard Library", "https://doc.rust-lang.org/std/")],
                Projects = [("Deno", "https://github.com/denoland/deno"), ("ripgrep", "https://github.com/BurntSushi/ripgrep")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 8, Name = "JavaScript", Type = "Language", LogoUrl = Icons + "javascript/javascript-original.svg",
                    Description = "The scripting language of the web. Runs in every browser and, through runtimes like Node.js, on servers too." },
                Pros = ["Runs in every browser", "Same language on frontend and backend", "Enormous npm ecosystem"],
                Cons = ["Loose typing and odd coercion rules", "Ecosystem churn", "Inconsistent legacy features"],
                Tags = ["Web", "Frontend", "Backend", "Scripting", "Cross-platform"],
                Docs = [("MDN JavaScript Docs", "https://developer.mozilla.org/docs/Web/JavaScript")],
                Projects = [("Vue.js", "https://github.com/vuejs/core"), ("Express", "https://github.com/expressjs/express")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 9, Name = "TypeScript", Type = "Language", LogoUrl = Icons + "typescript/typescript-original.svg",
                    Description = "A typed superset of JavaScript that compiles to plain JavaScript, adding static types to catch errors before runtime." },
                Pros = ["Catches type errors at compile time", "Great editor autocomplete", "Works with any JavaScript library"],
                Cons = ["Extra build step", "Complex type gymnastics", "Types can drift from runtime reality"],
                Tags = ["Web", "Frontend", "Backend", "Static Typing"],
                DependsOn = [8],
                Docs = [("TypeScript Documentation", "https://www.typescriptlang.org/docs/")],
                Projects = [("Visual Studio Code", "https://github.com/microsoft/vscode"), ("Angular", "https://github.com/angular/angular")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 10, Name = "HTML", Type = "Markup Language", LogoUrl = Icons + "html5/html5-original.svg",
                    Description = "The standard markup language for structuring content on the web." },
                Pros = ["Universal browser support", "Simple to learn", "Built-in semantics and accessibility"],
                Cons = ["Not a programming language (no logic)", "Needs CSS and JavaScript for anything dynamic"],
                Tags = ["Web", "Frontend", "Markup"],
                Docs = [("MDN HTML Docs", "https://developer.mozilla.org/docs/Web/HTML")],
                Projects = [("HTML5 Boilerplate", "https://github.com/h5bp/html5-boilerplate")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 11, Name = "CSS", Type = "Style Sheet Language", LogoUrl = Icons + "css3/css3-original.svg",
                    Description = "The language used to style and lay out web pages, from colors and fonts to responsive grids and animations." },
                Pros = ["Flexbox and Grid make layout powerful", "Variables and animations built in", "Supported everywhere"],
                Cons = ["Global scope causes conflicts", "Specificity rules get confusing", "Cross-browser quirks"],
                Tags = ["Web", "Frontend", "Styling", "Responsive Design"],
                DependsOn = [10],
                Docs = [("MDN CSS Docs", "https://developer.mozilla.org/docs/Web/CSS")],
                Projects = [("Animate.css", "https://github.com/animate-css/animate.css")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 12, Name = "SQL", Type = "Query Language", LogoUrl = Icons + "azuresqldatabase/azuresqldatabase-original.svg",
                    Description = "The standard language for creating, querying, and managing data in relational databases." },
                Pros = ["Declarative and readable", "Works across most relational databases", "Powerful joins and aggregation"],
                Cons = ["Dialects differ between databases", "Complex queries get hard to read", "Not suited to unstructured data"],
                Tags = ["Database", "Data", "Backend", "Querying"],
                Docs = [("W3Schools SQL Tutorial", "https://www.w3schools.com/sql/"), ("PostgreSQL SQL Reference", "https://www.postgresql.org/docs/current/sql.html")],
                Projects = [("PostgreSQL", "https://github.com/postgres/postgres")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 13, Name = "React", Type = "Library", LogoUrl = Icons + "react/react-original.svg",
                    Description = "A JavaScript library by Meta for building user interfaces out of reusable components." },
                Pros = ["Component-based and reusable", "Huge community and ecosystem", "Virtual DOM keeps updates fast"],
                Cons = ["Only the view layer (you pick routing, state, etc.)", "JSX has a learning curve", "Fast-changing best practices"],
                Tags = ["Web", "Frontend", "UI", "Single Page App"],
                DependsOn = [8, 10, 11],
                Docs = [("React Documentation", "https://react.dev/")],
                Projects = [("Next.js", "https://github.com/vercel/next.js"), ("Excalidraw", "https://github.com/excalidraw/excalidraw")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 14, Name = "ASP.NET Core", Type = "Framework", LogoUrl = Icons + "dotnetcore/dotnetcore-original.svg",
                    Description = "Microsoft's cross-platform framework for building web apps, MVC sites, and Web APIs with C#." },
                Pros = ["Very high performance", "Built-in dependency injection", "MVC, Razor Pages, and Web API in one framework"],
                Cons = ["Steeper learning curve than lightweight frameworks", "Mostly enterprise-focused community", "Lots of configuration"],
                Tags = ["Web", "Backend", "MVC", "Web API", "Enterprise", "Cross-platform"],
                DependsOn = [4],
                Docs = [("ASP.NET Core Documentation", "https://learn.microsoft.com/aspnet/core/")],
                Projects = [("Bitwarden Server", "https://github.com/bitwarden/server"), ("Orchard Core", "https://github.com/OrchardCMS/OrchardCore")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 15, Name = "SQLite", Type = "Database", LogoUrl = Icons + "sqlite/sqlite-original.svg",
                    Description = "A small, self-contained, serverless SQL database engine that stores the whole database in a single file." },
                Pros = ["No server to install or configure", "Whole database is one file", "Great for local and embedded apps"],
                Cons = ["Limited concurrent writes", "Not built for large multi-user systems", "Fewer data types than full databases"],
                Tags = ["Database", "Embedded", "Mobile", "Desktop", "Lightweight"],
                DependsOn = [12],
                Docs = [("SQLite Documentation", "https://www.sqlite.org/docs.html")],
                Projects = [("DB Browser for SQLite", "https://github.com/sqlitebrowser/sqlitebrowser")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 16, Name = "Unity", Type = "Game Engine", LogoUrl = Icons + "unity/unity-original.svg",
                    Description = "A cross-platform game engine using C# scripting, popular for indie, mobile, and VR/AR games." },
                Pros = ["Targets almost every platform", "Huge asset store", "Beginner-friendly editor"],
                Cons = ["Licensing and pricing changes", "Large projects get slow", "Weaker high-end graphics than Unreal"],
                Tags = ["Game Dev", "3D", "2D", "Mobile", "VR", "Cross-platform"],
                DependsOn = [4],
                Docs = [("Unity Manual", "https://docs.unity3d.com/Manual/")],
                Projects = [("Unity ML-Agents", "https://github.com/Unity-Technologies/ml-agents")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 17, Name = "Unreal Engine", Type = "Game Engine", LogoUrl = Icons + "unrealengine/unrealengine-original.svg",
                    Description = "Epic Games' high-end game engine using C++ and Blueprints visual scripting, known for cutting-edge graphics." },
                Pros = ["Top-tier graphics out of the box", "Blueprints allow coding without code", "Full engine source available"],
                Cons = ["Heavy hardware requirements", "C++ side is complex", "Royalty on high revenue"],
                Tags = ["Game Dev", "3D", "High Fidelity Graphics", "VR", "Film"],
                DependsOn = [3],
                Docs = [("Unreal Engine Documentation", "https://dev.epicgames.com/documentation/en-us/unreal-engine")],
                Projects = [("Unreal Engine Source", "https://github.com/EpicGames/UnrealEngine")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 18, Name = "Visual Studio Code", Type = "IDE", LogoUrl = Icons + "vscode/vscode-original.svg",
                    Description = "A free, lightweight, extensible code editor by Microsoft that supports almost every language through extensions." },
                Pros = ["Free and fast", "Massive extension marketplace", "Built-in Git and terminal"],
                Cons = ["Needs extensions to match a full IDE", "Electron app uses a lot of memory", "Extension conflicts"],
                Tags = ["Editor", "Tooling", "Cross-platform", "Extensions"],
                Docs = [("VS Code Documentation", "https://code.visualstudio.com/docs")],
                Projects = [("VS Code Source", "https://github.com/microsoft/vscode")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 19, Name = "Visual Studio", Type = "IDE", LogoUrl = Icons + "visualstudio/visualstudio-original.svg",
                    Description = "Microsoft's full-featured IDE for .NET and C++ development, with powerful debugging and designers." },
                Pros = ["Best-in-class debugger", "Deep .NET and C++ integration", "Built-in database and test tools"],
                Cons = ["Heavy and slow to start", "Windows-focused", "Paid tiers for teams"],
                Tags = ["IDE", "Tooling", "Debugging", ".NET", "Windows"],
                Docs = [("Visual Studio Documentation", "https://learn.microsoft.com/visualstudio/")],
                Projects = [("Roslyn (.NET Compiler)", "https://github.com/dotnet/roslyn")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 20, Name = "NumPy", Type = "Library", LogoUrl = Icons + "numpy/numpy-original.svg",
                    Description = "The core Python library for fast numerical computing with multi-dimensional arrays." },
                Pros = ["Fast array math backed by C", "Foundation of the Python data stack", "Clean vectorized syntax"],
                Cons = ["Only works within Python", "Arrays must fit in memory", "Broadcasting rules confuse beginners"],
                Tags = ["Data Science", "Math", "Machine Learning", "Scientific Computing"],
                DependsOn = [1],
                Docs = [("NumPy Documentation", "https://numpy.org/doc/stable/")],
                Projects = [("pandas", "https://github.com/pandas-dev/pandas"), ("scikit-learn", "https://github.com/scikit-learn/scikit-learn")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 21, Name = "Node.js", Type = "Runtime", LogoUrl = Icons + "nodejs/nodejs-original.svg",
                    Description = "A JavaScript runtime built on Chrome's V8 engine that lets JavaScript run on servers and the command line." },
                Pros = ["JavaScript on the backend", "Great for real-time and I/O-heavy apps", "npm has a package for everything"],
                Cons = ["Single-threaded CPU work blocks the loop", "Dependency bloat", "Callback/async complexity"],
                Tags = ["Backend", "Web API", "Real-time", "CLI", "Cross-platform"],
                DependsOn = [8],
                Docs = [("Node.js API Docs", "https://nodejs.org/docs/latest/api/")],
                Projects = [("Express", "https://github.com/expressjs/express"), ("NestJS", "https://github.com/nestjs/nest")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 22, Name = "Git", Type = "Tool", LogoUrl = Icons + "git/git-original.svg",
                    Description = "A distributed version control system for tracking changes in code and collaborating with others." },
                Pros = ["Industry standard", "Branching and merging are cheap", "Works fully offline"],
                Cons = ["Confusing commands for beginners", "Bad with large binary files", "Merge conflicts can be painful"],
                Tags = ["Version Control", "Tooling", "Collaboration", "CLI"],
                Docs = [("Git Documentation", "https://git-scm.com/doc")],
                Projects = [("Git Source", "https://github.com/git/git")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 23, Name = "Bootstrap", Type = "Framework", LogoUrl = Icons + "bootstrap/bootstrap-original.svg",
                    Description = "A popular CSS framework with a responsive grid and ready-made UI components." },
                Pros = ["Fast to prototype", "Responsive grid out of the box", "Consistent cross-browser styling"],
                Cons = ["Sites tend to look the same", "Heavy if you only need a little", "Overriding styles gets messy"],
                Tags = ["Web", "Frontend", "Styling", "Responsive Design", "UI"],
                DependsOn = [10, 11],
                Docs = [("Bootstrap Documentation", "https://getbootstrap.com/docs/")],
                Projects = [("Bootstrap Source", "https://github.com/twbs/bootstrap")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 24, Name = "Entity Framework Core", Type = "Library", LogoUrl = null,
                    Description = "Microsoft's object-relational mapper (ORM) for .NET that lets you work with a database using C# classes." },
                Pros = ["Work with data as C# objects", "Migrations keep schema in code", "LINQ queries instead of raw SQL"],
                Cons = ["Generated SQL can be inefficient", "Hides what the database is doing", "Migrations can get messy in teams"],
                Tags = ["Database", "ORM", "Backend", ".NET"],
                DependsOn = [4, 12],
                Docs = [("EF Core Documentation", "https://learn.microsoft.com/ef/core/")],
                Projects = [("EF Core Source", "https://github.com/dotnet/efcore")]
            },
            new SeedEntry
            {
                Component = new Component { Id = 25, Name = "Docker", Type = "Tool", LogoUrl = Icons + "docker/docker-original.svg",
                    Description = "A platform for packaging apps and their dependencies into containers that run the same everywhere." },
                Pros = ["Same environment on every machine", "Easy to spin up databases and services", "Industry standard for deployment"],
                Cons = ["Learning curve for networking and volumes", "Slower file access on Windows/macOS", "Images can get large"],
                Tags = ["DevOps", "Deployment", "Containers", "Cloud", "Tooling"],
                Docs = [("Docker Documentation", "https://docs.docker.com/")],
                Projects = [("Docker Compose", "https://github.com/docker/compose"), ("Moby", "https://github.com/moby/moby")]
            }
        ];

        /// <summary>
        /// Adds every component, its child rows and the reviews as seed data (HasData).
        /// </summary>
        public static void SeedComponentsAndReviews(this ModelBuilder modelBuilder)
        {
            // Expand the entries into one list of rows per table, numbering the IDs in order.
            var proCons = new List<ComponentProCon>();
            var links = new List<ComponentLink>();
            var tags = new List<Tag>();
            var componentTags = new List<ComponentTag>();
            var dependencies = new List<ComponentDependency>();

            foreach (var entry in Entries)
            {
                int componentId = entry.Component.Id;

                foreach (var pro in entry.Pros)
                    proCons.Add(new ComponentProCon { Id = proCons.Count + 1, ComponentId = componentId, Text = pro, IsPro = true });
                foreach (var con in entry.Cons)
                    proCons.Add(new ComponentProCon { Id = proCons.Count + 1, ComponentId = componentId, Text = con, IsPro = false });

                foreach (var (name, url) in entry.Docs)
                    links.Add(new ComponentLink { Id = links.Count + 1, ComponentId = componentId, DisplayName = name, Url = url, LinkType = ComponentLink.Documentation });
                foreach (var (name, url) in entry.Projects)
                    links.Add(new ComponentLink { Id = links.Count + 1, ComponentId = componentId, DisplayName = name, Url = url, LinkType = ComponentLink.PopularProject });

                foreach (var tagName in entry.Tags)
                {
                    // Each tag name is created once and shared by every component that uses it.
                    var tag = tags.FirstOrDefault(t => t.Name == tagName);
                    if (tag == null)
                    {
                        tag = new Tag { Id = tags.Count + 1, Name = tagName };
                        tags.Add(tag);
                    }
                    componentTags.Add(new ComponentTag { Id = componentTags.Count + 1, ComponentId = componentId, TagId = tag.Id });
                }

                foreach (var dependsOnId in entry.DependsOn)
                    dependencies.Add(new ComponentDependency { Id = dependencies.Count + 1, ComponentId = componentId, DependsOnComponentId = dependsOnId });
            }

            modelBuilder.Entity<Component>().HasData(Entries.Select(e => e.Component));
            modelBuilder.Entity<ComponentProCon>().HasData(proCons);
            modelBuilder.Entity<ComponentLink>().HasData(links);
            modelBuilder.Entity<Tag>().HasData(tags);
            modelBuilder.Entity<ComponentTag>().HasData(componentTags);
            modelBuilder.Entity<ComponentDependency>().HasData(dependencies);

            modelBuilder.Entity<Review>().HasData(
                // Python
                new Review { Id = 1, ComponentId = 1, Rating = 9.2, Date = new DateTime(2026, 3, 14), Text = "My go-to for anything quick. Scripts that would take an hour in Java take ten minutes here." },
                new Review { Id = 2, ComponentId = 1, Rating = 7.8, Date = new DateTime(2026, 6, 2), Text = "Love it for data work, but performance hurt us on a backend service. Had to rewrite the hot path." },
                // C
                new Review { Id = 3, ComponentId = 2, Rating = 8.0, Date = new DateTime(2025, 11, 20), Text = "Taught me how memory actually works. Painful but worth it." },
                new Review { Id = 4, ComponentId = 2, Rating = 6.4, Date = new DateTime(2026, 2, 8), Text = "Great for embedded, but I spent more time chasing segfaults than writing features." },
                // C++
                new Review { Id = 5, ComponentId = 3, Rating = 7.5, Date = new DateTime(2026, 1, 17), Text = "Unmatched speed for our physics sim. Templates errors are still unreadable though." },
                new Review { Id = 6, ComponentId = 3, Rating = 6.9, Date = new DateTime(2026, 7, 29), Text = "Powerful, but the language is so big that every team uses a different subset." },
                // C#
                new Review { Id = 7, ComponentId = 4, Rating = 9.0, Date = new DateTime(2026, 9, 10), Text = "LINQ alone makes it worth it. Tooling in Visual Studio is excellent." },
                new Review { Id = 8, ComponentId = 4, Rating = 8.5, Date = new DateTime(2026, 4, 22), Text = "Used it for Unity and ASP.NET. Nice that one language covers both." },
                // Java
                new Review { Id = 9, ComponentId = 5, Rating = 7.0, Date = new DateTime(2025, 12, 5), Text = "Rock solid for enterprise, but the boilerplate gets old fast." },
                new Review { Id = 10, ComponentId = 5, Rating = 7.6, Date = new DateTime(2026, 5, 13), Text = "Modern Java (records, var, streams) is way nicer than what I learned in first year." },
                // Go
                new Review { Id = 11, ComponentId = 6, Rating = 8.7, Date = new DateTime(2026, 8, 1), Text = "Built a microservice in a weekend. Goroutines are as easy as everyone says." },
                new Review { Id = 12, ComponentId = 6, Rating = 7.1, Date = new DateTime(2026, 10, 3), Text = "Simple and fast, but writing if err != nil fifty times a file wears on you." },
                // Rust
                new Review { Id = 13, ComponentId = 7, Rating = 9.4, Date = new DateTime(2026, 7, 11), Text = "Once it compiles, it just works. Cargo is the best package manager I've used." },
                new Review { Id = 14, ComponentId = 7, Rating = 6.8, Date = new DateTime(2026, 3, 30), Text = "Fought the borrow checker for two weeks straight. Rewarding, but not for deadlines." },
                // JavaScript
                new Review { Id = 15, ComponentId = 8, Rating = 7.3, Date = new DateTime(2026, 2, 19), Text = "You can't avoid it on the web. Fine once you learn its quirks." },
                new Review { Id = 16, ComponentId = 8, Rating = 6.0, Date = new DateTime(2025, 10, 28), Text = "[] + {} is a string. Need I say more? Switched to TypeScript." },
                // TypeScript
                new Review { Id = 17, ComponentId = 9, Rating = 9.1, Date = new DateTime(2026, 6, 18), Text = "Caught so many bugs before runtime. Would never start a JS project without it now." },
                new Review { Id = 18, ComponentId = 9, Rating = 8.2, Date = new DateTime(2026, 9, 25), Text = "Great autocomplete. Some library types are a nightmare to read though." },
                // HTML
                new Review { Id = 19, ComponentId = 10, Rating = 8.0, Date = new DateTime(2025, 9, 14), Text = "Simple and does its job. Learning semantic tags made my sites way more accessible." },
                new Review { Id = 20, ComponentId = 10, Rating = 7.4, Date = new DateTime(2026, 1, 6), Text = "Easy to pick up, but useless alone. You always need CSS and JS with it." },
                // CSS
                new Review { Id = 21, ComponentId = 11, Rating = 7.7, Date = new DateTime(2026, 4, 9), Text = "Flexbox and Grid changed everything. CSS variables make theming easy." },
                new Review { Id = 22, ComponentId = 11, Rating = 5.9, Date = new DateTime(2026, 8, 21), Text = "Centering a div should not take this long. Specificity wars are real." },
                // SQL
                new Review { Id = 23, ComponentId = 12, Rating = 8.9, Date = new DateTime(2026, 5, 2), Text = "Every developer should learn it. Joins clicked for me in this course." },
                new Review { Id = 24, ComponentId = 12, Rating = 7.5, Date = new DateTime(2026, 10, 15), Text = "Powerful, but every database has its own dialect, which is annoying when switching." },
                // React
                new Review { Id = 25, ComponentId = 13, Rating = 8.6, Date = new DateTime(2026, 7, 4), Text = "Components make big UIs manageable. Hooks took a while to understand." },
                new Review { Id = 26, ComponentId = 13, Rating = 7.2, Date = new DateTime(2026, 2, 27), Text = "Great library, but you have to pick a router, state manager, and build tool yourself." },
                // ASP.NET Core
                new Review { Id = 27, ComponentId = 14, Rating = 8.4, Date = new DateTime(2026, 10, 30), Text = "Dependency injection built in is great. MVC structure keeps the project organized." },
                new Review { Id = 28, ComponentId = 14, Rating = 7.0, Date = new DateTime(2026, 11, 2), Text = "Solid and fast, but there's a lot of setup and config to learn before you're productive." },
                // SQLite
                new Review { Id = 29, ComponentId = 15, Rating = 9.0, Date = new DateTime(2026, 9, 30), Text = "Zero setup. Perfect for school projects and local apps." },
                new Review { Id = 30, ComponentId = 15, Rating = 7.3, Date = new DateTime(2026, 6, 11), Text = "Great until multiple users write at once. Moved to Postgres for production." },
                // Unity
                new Review { Id = 31, ComponentId = 16, Rating = 8.3, Date = new DateTime(2026, 3, 3), Text = "Made my first game in a month. The asset store saved me tons of time." },
                new Review { Id = 32, ComponentId = 16, Rating = 6.5, Date = new DateTime(2026, 8, 8), Text = "The pricing drama made me nervous to commit long term. Editor is still great." },
                // Unreal Engine
                new Review { Id = 33, ComponentId = 17, Rating = 8.8, Date = new DateTime(2026, 5, 27), Text = "Graphics are unbelievable straight out of the box. Blueprints are fun to prototype with." },
                new Review { Id = 34, ComponentId = 17, Rating = 6.7, Date = new DateTime(2026, 1, 29), Text = "My laptop could barely run the editor. C++ side has a steep curve." },
                // Visual Studio Code
                new Review { Id = 35, ComponentId = 18, Rating = 9.3, Date = new DateTime(2026, 4, 16), Text = "Use it for literally everything. Extensions cover any language I need." },
                new Review { Id = 36, ComponentId = 18, Rating = 8.1, Date = new DateTime(2026, 11, 10), Text = "Fast and flexible, but it gets sluggish once you install too many extensions." },
                // Visual Studio
                new Review { Id = 37, ComponentId = 19, Rating = 8.5, Date = new DateTime(2026, 10, 8), Text = "The debugger is unmatched for C#. Package Manager Console makes migrations easy." },
                new Review { Id = 38, ComponentId = 19, Rating = 6.6, Date = new DateTime(2026, 3, 21), Text = "Takes forever to load and eats RAM. Overkill for small projects." },
                // NumPy
                new Review { Id = 39, ComponentId = 20, Rating = 9.0, Date = new DateTime(2026, 6, 25), Text = "Replaced all my slow Python loops with vectorized ops. Massive speedup." },
                new Review { Id = 40, ComponentId = 20, Rating = 7.9, Date = new DateTime(2026, 2, 14), Text = "Essential for data science, but broadcasting errors confused me at first." },
                // Node.js
                new Review { Id = 41, ComponentId = 21, Rating = 8.2, Date = new DateTime(2026, 8, 14), Text = "Same language front and back made our small team way faster." },
                new Review { Id = 42, ComponentId = 21, Rating = 6.9, Date = new DateTime(2026, 4, 3), Text = "node_modules was 400MB for a to-do app. Works great otherwise." },
                // Git
                new Review { Id = 43, ComponentId = 22, Rating = 9.5, Date = new DateTime(2025, 12, 19), Text = "Can't imagine working on a team without it. Branches saved our project twice." },
                new Review { Id = 44, ComponentId = 22, Rating = 7.0, Date = new DateTime(2026, 9, 6), Text = "Essential, but merge conflicts on binary files were a nightmare for our group." },
                // Bootstrap
                new Review { Id = 45, ComponentId = 23, Rating = 7.8, Date = new DateTime(2026, 1, 23), Text = "Got a responsive layout running in an afternoon. Great for class projects." },
                new Review { Id = 46, ComponentId = 23, Rating = 6.2, Date = new DateTime(2026, 7, 19), Text = "Every site looks like a Bootstrap site unless you put real work into theming." },
                // Entity Framework Core
                new Review { Id = 47, ComponentId = 24, Rating = 8.3, Date = new DateTime(2026, 10, 21), Text = "Code-first with migrations is so convenient. Seeding with HasData is easy too." },
                new Review { Id = 48, ComponentId = 24, Rating = 6.8, Date = new DateTime(2026, 5, 19), Text = "Convenient, but I had to log the generated SQL to find out why a page was slow." },
                // Docker
                new Review { Id = 49, ComponentId = 25, Rating = 8.7, Date = new DateTime(2026, 9, 17), Text = "\"Works on my machine\" is finally not an excuse. Spinning up databases is trivial." },
                new Review { Id = 50, ComponentId = 25, Rating = 7.1, Date = new DateTime(2026, 3, 12), Text = "Great once it's set up, but networking between containers took me a full day to figure out." }
            );
        }
    }
}
