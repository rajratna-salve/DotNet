using System.ComponentModel.DataAnnotations;

namespace Assignment_3_Online_Course_Registration_System.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        [Required(ErrorMessage = "Student name is required")]
        public string Name { get; set; } = string.Empty;
        [Required, EmailAddress(ErrorMessage = "Enter a valid email")]
        public string Email { get; set; } = string.Empty;
        [Phone]
        public string MobileNumber { get; set; } = string.Empty;
        [Range(18, 100, ErrorMessage = "Minimum age is 18")]
        public int Age { get; set; }
    }
}
