using Microsoft.AspNetCore.Mvc;
using assignment5.Models;
using System.Collections.Generic;

namespace assignment5.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            List<Student> students = new List<Student>()
            {
                new Student { Id = 1, Name = "Het Patel", Course = "ASP.NET Core MVC" },
                new Student { Id = 2, Name = "Heli Patel", Course = "Web Development" },
                new Student { Id = 3, Name = "Sujal Tandel", Course = "C# Programming" }
            };

            return View(students);
        }
    }
}

