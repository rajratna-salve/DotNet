using System.ComponentModel.DataAnnotations;
namespace Assignment3_CourseRegistration.Models;
public class Student
{
    public int StudentId { get; set; }
    [Required] public string Name { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, Phone] public string MobileNumber { get; set; } = string.Empty;
    [Range(18, 100, ErrorMessage = "Age must be at least 18")]
    public int Age { get; set; }
}
