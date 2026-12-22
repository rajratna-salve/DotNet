using System.ComponentModel.DataAnnotations;
namespace Assignment3_CourseRegistration.Models;
public class Course
{
    public int CourseId { get; set; }
    [Required] public string CourseName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    [Required] public string Duration { get; set; } = string.Empty;
    [Range(typeof(decimal), "0", "9999999")] public decimal Fees { get; set; }
}
