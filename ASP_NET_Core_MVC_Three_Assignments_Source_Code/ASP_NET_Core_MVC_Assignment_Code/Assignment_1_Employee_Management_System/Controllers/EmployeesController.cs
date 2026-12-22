using Microsoft.AspNetCore.Mvc;
using Assignment_1_Employee_Management_System.Models;

namespace Assignment_1_Employee_Management_System.Controllers
{
    public class EmployeesController : Controller
    {
        private static readonly List<Employee> employees = new()
        {
            new Employee { EmployeeId = 1, Name = "Raj", Email = "raj@example.com", MobileNumber = "9876543210", Age = 25, Gender = "Male", Designation = "Developer", Salary = 35000, JoiningDate = new DateTime(2025, 1, 10) },
            new Employee { EmployeeId = 2, Name = "Raja", Email = "raja@example.com", MobileNumber = "9876543211", Age = 28, Gender = "Male", Designation = "Tester", Salary = 30000, JoiningDate = new DateTime(2025, 3, 15) }
        };

        public IActionResult Index(string? searchName, string? designation)
        {
            var result = employees.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(searchName))
                result = result.Where(e => e.Name.Contains(searchName, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(designation))
                result = result.Where(e => e.Designation.Equals(designation, StringComparison.OrdinalIgnoreCase));

            ViewData["Title"] = "Employee List";
            ViewBag.Designations = employees.Select(e => e.Designation).Distinct().ToList();
            ViewBag.SearchName = searchName;
            ViewBag.SelectedDesignation = designation;
            return View(result.ToList());
        }

        [HttpGet("/Employees/Details/{id:int}")]
        public IActionResult Details(int id)
        {
            var employee = employees.FirstOrDefault(e => e.EmployeeId == id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadDesignations();
            ViewData["Title"] = "Register Employee";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                employee.EmployeeId = employees.Count == 0 ? 1 : employees.Max(e => e.EmployeeId) + 1;
                employees.Add(employee);
                TempData["SuccessMessage"] = "Employee registered successfully!";
                return RedirectToAction(nameof(Index));
            }

            LoadDesignations();
            return View(employee);
        }

        private void LoadDesignations()
        {
            ViewBag.Designations = new List<string> { "Developer", "Tester", "Manager", "HR", "Designer" };
        }
    }
}
