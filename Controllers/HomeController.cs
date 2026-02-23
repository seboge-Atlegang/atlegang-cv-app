using Microsoft.AspNetCore.Mvc;
using OnlineCV.Models;

namespace OnlineCV.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var profile = new Profile
            {
                FullName = "Atlegang Keamogetswe Seboge",
                Title = "Final-Year Computer Science Student · Aspiring Software Developer",
                AboutMe = "I am a final-year Computer Science student passionate about building real-world applications and modern web technologies , software development and cloud computing .",
                Email = "Atlegangkeaseboge@gmail.com",
                LinkedIn = "https://www.linkedin.com/in/atlegang-keamogetswe-seboge-03b541345/",
                GitHub = "https://github.com/seboge-Atlegang"
            };

            var skills = new List<Skill>
            {
                new Skill { Category = "Languages", Items = new List<string> { "C#", "Java", "Python" } },
                new Skill { Category = "Frameworks", Items = new List<string> { "ASP.NET MVC", "Bootstrap" } },
                new Skill { Category = "Tools", Items = new List<string> { "Git", "Docker", "VS Code" } }
            };

            var projects = new List<Project>
            {
                new Project
                {
                    Name = "CV Application",
                    Description = "A database-driven CV management system built using ASP.NET MVC.",
                    TechStack = "C#, ASP.NET MVC, Entity Framework",
                    GitHubLink = "https://github.com/seboge-Atlegang/ContractClaims"
                }
            };

            var education = new Education
            {
                Degree = "Bachelor of Computer Scienece in Application Devlpopment ",
                Institution = "Emeris Ruimsig",
                Year = "Expected 2026"
            };

            ViewBag.Profile = profile;
            ViewBag.Skills = skills;
            ViewBag.Projects = projects;
            ViewBag.Education = education;

            return View();
        }
    }
}
