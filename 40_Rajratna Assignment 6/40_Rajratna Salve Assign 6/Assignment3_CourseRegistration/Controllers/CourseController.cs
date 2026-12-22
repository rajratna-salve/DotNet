using Microsoft.AspNetCore.Mvc;
using Assignment3_CourseRegistration.Repositories;
namespace Assignment3_CourseRegistration.Controllers;
[Route("Courses")]
public class CourseController : Controller
{
    private readonly ICourseRepository repository;
    public CourseController(ICourseRepository repository) { this.repository = repository; }
    [HttpGet("")]
    public IActionResult Index(string? search, string? duration)
    {
        ViewBag.WelcomeMessage = "Welcome! Explore our available courses.";
        var courses = repository.GetCourses();
        if (!string.IsNullOrWhiteSpace(search))
            courses = courses.Where(c => c.CourseName.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
        if (!string.IsNullOrWhiteSpace(duration))
            courses = courses.Where(c => c.Duration.Equals(duration, StringComparison.OrdinalIgnoreCase)).ToList();
        ViewBag.Search = search;
        ViewBag.Duration = duration;
        return View(courses);
    }
    [HttpGet("Details/{id:int}")]
    public IActionResult Details(int id)
    {
        var course = repository.GetCourse(id);
        if (course == null) return NotFound();
        return View(course);
    }
}
