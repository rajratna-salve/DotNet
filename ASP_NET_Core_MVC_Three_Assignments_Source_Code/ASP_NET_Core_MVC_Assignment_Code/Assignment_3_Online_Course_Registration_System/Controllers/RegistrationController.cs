using Microsoft.AspNetCore.Mvc;
using Assignment_3_Online_Course_Registration_System.ViewModels;
using Assignment_3_Online_Course_Registration_System.Models;

namespace Assignment_3_Online_Course_Registration_System.Controllers
{
    public class RegistrationController : Controller
    {
        private static readonly List<(int RegistrationId, Student Student, int CourseId, DateTime RegistrationDate)> registrations = new();

        [HttpGet("/Registration/Register")]
        public IActionResult Register()
        {
            var model = new CourseRegistrationViewModel
            {
                AvailableCourses = CoursesController.Courses,
                RegistrationDate = DateTime.Today
            };
            ViewBag.WelcomeMessage = "Welcome to Online Course Registration!";
            ViewData["Instructions"] = "Fill in your details and select one course to register.";
            return View(model);
        }

        [HttpPost("/Registration/Register")]
        [ValidateAntiForgeryToken]
        public IActionResult Register(CourseRegistrationViewModel model)
        {
            model.AvailableCourses = CoursesController.Courses;
            ViewBag.WelcomeMessage = "Welcome to Online Course Registration!";
            ViewData["Instructions"] = "Please correct the errors and submit again.";

            if (ModelState.IsValid)
            {
                var student = new Student
                {
                    StudentId = registrations.Count + 1,
                    Name = model.Name,
                    Email = model.Email,
                    MobileNumber = model.MobileNumber,
                    Age = model.Age
                };

                registrations.Add((student.StudentId, student, model.SelectedCourseId, DateTime.Today));
                TempData["SuccessMessage"] = "Course registration completed successfully!";
                return RedirectToAction(nameof(Register));
            }

            return View(model);
        }
    }
}
