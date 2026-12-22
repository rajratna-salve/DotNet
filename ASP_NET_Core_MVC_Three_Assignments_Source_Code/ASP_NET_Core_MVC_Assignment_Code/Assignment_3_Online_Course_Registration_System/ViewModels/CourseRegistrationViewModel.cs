using System.ComponentModel.DataAnnotations;
using Assignment_3_Online_Course_Registration_System.Models;

namespace Assignment_3_Online_Course_Registration_System.ViewModels
{
    public class CourseRegistrationViewModel
    {
        [Required(ErrorMessage = "Student name is required")]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress(ErrorMessage = "Enter a valid email")]
        public string Email { get; set; } = string.Empty;

        [Phone]
        public string MobileNumber { get; set; } = string.Empty;

        [Range(18, 100, ErrorMessage = "Minimum age is 18")]
        public int Age { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a course")]
        public int SelectedCourseId { get; set; }

        public List<Course> AvailableCourses { get; set; } = new();
        public DateTime RegistrationDate { get; set; } = DateTime.Today;
    }
}
