using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Assignment3_CourseRegistration.Models;
using Assignment3_CourseRegistration.Repositories;
using Assignment3_CourseRegistration.ViewModels;
namespace Assignment3_CourseRegistration.Controllers;
[Route("Registration")]
public class RegistrationController : Controller
{
    private readonly ICourseRepository repository;
    public RegistrationController(ICourseRepository repository) { this.repository = repository; }
    [HttpGet("Register")]
    public IActionResult Register()
    {
        var model = new CourseRegistrationViewModel();
        LoadCourses(model);
        ViewData["Instructions"] = "Enter your details and select one course to register.";
        return View(model);
    }
    [HttpPost("Register")]
    [ValidateAntiForgeryToken]
    public IActionResult Register(CourseRegistrationViewModel model)
    {
        LoadCourses(model);
        ViewData["Instructions"] = "Enter your details and select one course to register.";
        if (!ModelState.IsValid) return View(model);
        if (repository.GetCourse(model.SelectedCourseId) == null)
        {
            ModelState.AddModelError("SelectedCourseId", "Please select a valid course.");
            return View(model);
        }
        var student = new Student { Name=model.Name, Email=model.Email, MobileNumber=model.MobileNumber, Age=model.Age };
        repository.Register(student, model.SelectedCourseId, model.RegistrationDate);
        TempData["SuccessMessage"] = "Course registration completed successfully!";
        return RedirectToAction(nameof(Register));
    }
    private void LoadCourses(CourseRegistrationViewModel model)
    {
        model.AvailableCourses = repository.GetCourses()
            .Select(c => new SelectListItem { Value=c.CourseId.ToString(), Text=c.CourseName }).ToList();
    }
}
