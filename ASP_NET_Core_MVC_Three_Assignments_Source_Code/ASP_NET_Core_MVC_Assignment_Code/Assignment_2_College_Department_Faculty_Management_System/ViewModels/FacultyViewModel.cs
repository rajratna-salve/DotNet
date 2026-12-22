using System.ComponentModel.DataAnnotations;
using Assignment_2_College_Department_Faculty_Management_System.Models;

namespace Assignment_2_College_Department_Faculty_Management_System.ViewModels
{
    public class FacultyViewModel
    {
        public int FacultyId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress(ErrorMessage = "Enter a valid email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Designation is required")]
        public string Designation { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Select a department")]
        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; } = string.Empty;
        public List<Department> Departments { get; set; } = new();
    }
}
