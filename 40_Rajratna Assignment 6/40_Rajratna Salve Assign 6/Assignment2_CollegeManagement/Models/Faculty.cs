using System.ComponentModel.DataAnnotations;
namespace Assignment2_CollegeManagement.Models;
public class Faculty
{
    public int FacultyId { get; set; }
    [Required] public string Name { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required] public string Designation { get; set; } = string.Empty;
    [Range(1, 100, ErrorMessage = "Please select a department")]
    [Display(Name = "Department")]
    public int DepartmentId { get; set; }
}
