using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace Assignment3_CourseRegistration.ViewModels;
public class CourseRegistrationViewModel
{
    [Required] public string Name { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, Phone] public string MobileNumber { get; set; } = string.Empty;
    [Range(18, 100, ErrorMessage = "Age must be at least 18")] public int Age { get; set; }
    [Range(1, 1000, ErrorMessage = "Please select a course")] public int SelectedCourseId { get; set; }
    public List<SelectListItem> AvailableCourses { get; set; } = new();
    public DateTime RegistrationDate { get; set; } = DateTime.Today;
}
