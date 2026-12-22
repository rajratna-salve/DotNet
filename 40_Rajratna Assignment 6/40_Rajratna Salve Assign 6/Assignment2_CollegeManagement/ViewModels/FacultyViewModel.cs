using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Assignment2_CollegeManagement.Models;
namespace Assignment2_CollegeManagement.ViewModels;
public class FacultyViewModel
{
    public int FacultyId { get; set; }
    [Required] public string Name { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required] public string Designation { get; set; } = string.Empty;
    [Range(1, 100, ErrorMessage = "Please select a department")]
    public int DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public List<SelectListItem> Departments { get; set; } = new();
}
