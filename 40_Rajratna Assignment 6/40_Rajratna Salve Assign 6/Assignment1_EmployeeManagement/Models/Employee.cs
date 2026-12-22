using System.ComponentModel.DataAnnotations;
namespace Assignment1_EmployeeManagement.Models;
public class Employee
{
    public int EmployeeId { get; set; }
    [Required(ErrorMessage = "Name is required")]
    public string Name { get; set; } = string.Empty;
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required, Phone]
    [Display(Name = "Mobile Number")]
    public string MobileNumber { get; set; } = string.Empty;
    [Range(21, 60, ErrorMessage = "Age must be between 21 and 60")]
    public int Age { get; set; }
    [Required]
    public string Gender { get; set; } = string.Empty;
    [Required(ErrorMessage = "Designation is required")]
    public string Designation { get; set; } = string.Empty;
    [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "Salary must be greater than zero")]
    public decimal Salary { get; set; }
    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Joining Date")]
    public DateTime? JoiningDate { get; set; }
}
