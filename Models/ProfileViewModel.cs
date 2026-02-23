namespace CVPortfolio.Models
{
    public class ProfileViewModel
    {
        public string FullName { get; set; } = "Mhlengi Penwell Mndebele";
        public string Title { get; set; } = "Final-Year Computer Science Student · Aspiring Software Developer";
        public string Email { get; set; } = "mndebelemhlengi668@gmail.com";
        public string Contact { get; set; } = "+27716092497";
        public string GitHub { get; set; } = "https://github.com/MndebeleMhlengi";
        public string Location { get; set; } = "Johannesburg, South Africa";
        public string AboutMe { get; set; } =
            "I'm a final-year Computer and Information Science student at IIE EMIRIS, " +
            "passionate about building clean, efficient software solutions. I specialize in full-stack " +
            "web development and mobile development, with a growing interest in cloud architecture " +
            "using Microsoft Azure.";

        public List<SkillGroup> Skills { get; set; } = new()
        {
            new SkillGroup { Category = "Languages",         Skills = new() { "C#", "Java", "Python", "JavaScript", "SQL", "HTML/CSS", "Kotlin" } },
            new SkillGroup { Category = "Frameworks",        Skills = new() { "ASP.NET MVC", "React", "Spring Boot", "Bootstrap 5", "NetBeans" } },
            new SkillGroup { Category = "Tools & Platforms", Skills = new() { "Git", "GitHub", "Azure", "Azure Functions", "Blob Storage", "VS Code", "Visual Studio", "Android Studio", "SSMS", "MongoDB" } },
            new SkillGroup { Category = "Soft Skills",       Skills = new() { "Problem Solving", "Team Collaboration", "Agile/Scrum", "Technical Writing" } }
        };

        public List<Project> Projects { get; set; } = new()
        {
            
            new Project
            {
                Name        = "Cybersecurity Awareness Chatbot",
                Description = "A C# console-based chatbot that educates users on cybersecurity best practices. " +
                              "Features natural-language keyword recognition, topic memory, sentiment detection, " +
                              "a quiz module, and an activity log — all built without external AI libraries.",
                TechStack   = new() { "C#", ".NET", "OOP", "Console Application" },
                GitHubUrl   = "https://github.com/MndebeleMhlengi/ST10384345_PROG6221POE",
                LiveUrl     = null
            },

            new Project
            {
                Name        = "Recipe Management App",
                Description = "A full-stack ASP.NET MVC web application for creating, scaling, and managing recipes. " +
                              "Features ingredient scaling, calorie calculation with food-group warnings, " +
                              "and full CRUD operations backed by a SQL Server database managed via SSMS.",
                TechStack   = new() { "C#", "ASP.NET MVC", "SQL Server", "SSMS", "Entity Framework", "Bootstrap" },
                GitHubUrl   = "https://github.com/MndebeleMhlengi/ST10384345_POE_PROG6212",
                LiveUrl     = null
            },
            
            new Project
            {
                Name        = "Time Management App",
                Description = "A native time management app built in Java that helps students track time spent on modules. " +
                              "Users log study sessions, set min/max hour goals per period, and view visual " +
                              "progress graphs.",
                TechStack   = new() { "Java", "NetBeans" },
                GitHubUrl   = "https://github.com/IIEMSA/group1-poe-part3-submission-MndebeleMhlengi",
                LiveUrl     = null
            },
           
            new Project
            {
                Name        = "Azure Event Booking Web App ",
                Description = "A cloud-hosted ASP.NET MVC web application deployed on Azure App Service. " +
                              "Users can browse and book events, upload profile photos to Azure Blob Storage, " +
                              "and manage their bookings — demonstrating core Azure PaaS services.",
                TechStack   = new() { "C#", "ASP.NET MVC", "Azure App Service", "Azure Blob Storage", "Azure SQL", "Bootstrap 5" },
                GitHubUrl   = "https://github.com/MndebeleMhlengi/CLDV6211_POE",
                LiveUrl     = null
            },
            
            new Project
            {
                Name        = "Serverless Event Platform",
                Description = "An advanced cloud solution extending the CLDV6211 platform using a serverless " +
                              "microservices architecture. Azure Functions handle backend logic via HTTP, Queue, " +
                              "and Blob triggers. Azure Service Bus manages async messaging between services.",
                TechStack   = new() { "C#", "ASP.NET MVC", "Azure Functions", "Azure Service Bus", "Azure Table Storage", "Azure Queue Storage", "Serverless" },
                GitHubUrl   = "https://github.com/MndebeleMhlengi/St10384345_CLDV6212_POE",
                LiveUrl     = null
            }
        };

        public List<Education> Education { get; set; } = new()
        {
            new Education
            {
                Degree      = "Bachelor of Computer and Information Science in Application Development",
                Institution = "IIE EMERIS",
                Period      = "2024 – 2026 (Expected)",
                Highlights  = new() { "Object-Oriented Programming", "Cloud Development (Azure)", "Mobile Development ", "Software Engineering", "Database Design" }
            }
        };

        public List<WorkExperience> Experience { get; set; } = new();

        public List<string> Certifications { get; set; } = new()
        {
            "Microsoft Azure Fundamentals (AZ-900) – In Progress"
        };

        public string Interests { get; set; } = "Open-source contributor, chess enthusiast, and passionate about cloud-native software development.";
    }

    public class SkillGroup
    {
        public string Category { get; set; } = "";
        public List<string> Skills { get; set; } = new();
    }

    public class Project
    {
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public List<string> TechStack { get; set; } = new();
        public string? GitHubUrl { get; set; }
        public string? LiveUrl { get; set; }
    }

    public class Education
    {
        public string Degree { get; set; } = "";
        public string Institution { get; set; } = "";
        public string Period { get; set; } = "";
        public List<string> Highlights { get; set; } = new();
    }

    public class WorkExperience
    {
        public string Role { get; set; } = "";
        public string Company { get; set; } = "";
        public string Period { get; set; } = "";
        public string Description { get; set; } = "";
    }
}
