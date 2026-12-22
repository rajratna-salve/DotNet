using Microsoft.AspNetCore.Mvc;
using Assignment_3_Online_Course_Registration_System.Models;

namespace Assignment_3_Online_Course_Registration_System.Controllers
{
    public class CoursesController : Controller
    {
        public static readonly List<Course> Courses = new()
        {
            new Course { CourseId = 1, CourseName = "C# and .NET", Description = "Learn C# programming and ASP.NET Core MVC.", Duration = 3, Fees = 12000 },
            new Course { CourseId = 2, CourseName = "Java Programming", Description = "Learn core Java and object-oriented programming.", Duration = 4, Fees = 15000 },
            new Course { CourseId = 3, CourseName = "Web Development", Description = "Learn HTML, CSS, JavaScript and MVC basics.", Duration = 2, Fees = 9000 }
        };

        [HttpGet("/Courses")]
        public IActionResult Index(string? courseName, int? duration)
        {
            var result = Courses.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(courseName))
                result = result.Where(c => c.CourseName.Contains(courseName, StringComparison.OrdinalIgnoreCase));
            if (duration.HasValue)
                result = result.Where(c => c.Duration == duration.Value);
            ViewBag.CourseName = courseName;
            ViewBag.Duration = duration;
            return View(result.ToList());
        }

        [HttpGet("/Courses/Details/{id:int}")]
        public IActionResult Details(int id)
        {
            var course = Courses.FirstOrDefault(c => c.CourseId == id);
            if (course == null) return NotFound();
            return View(course);
        }
    }
}
