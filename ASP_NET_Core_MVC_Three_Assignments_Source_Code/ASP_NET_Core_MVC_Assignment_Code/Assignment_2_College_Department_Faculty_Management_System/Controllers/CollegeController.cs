using Microsoft.AspNetCore.Mvc;
using Assignment_2_College_Department_Faculty_Management_System.Models;
using Assignment_2_College_Department_Faculty_Management_System.ViewModels;

namespace Assignment_2_College_Department_Faculty_Management_System.Controllers
{
    [Route("College")]
    public class CollegeController : Controller
    {
        private static readonly List<Department> departments = new()
        {
            new Department { DepartmentId = 1, DepartmentName = "Computer Science", Description = "Computer and software studies", HODName = "Raja" },
            new Department { DepartmentId = 2, DepartmentName = "Mechanical", Description = "Mechanical engineering studies", HODName = "Rajesh" },
            new Department { DepartmentId = 3, DepartmentName = "Electronics", Description = "Electronics engineering studies", HODName = "Amit" }
        };

        private static readonly List<Faculty> facultyMembers = new();

        [HttpGet("Departments")]
        public IActionResult Index()
        {
            ViewData["Heading"] = "College Departments";
            return View("Departments", departments);
        }

        [HttpGet("Departments/Details/{id:int}")]
        public IActionResult Details(int id)
        {
            var department = departments.FirstOrDefault(d => d.DepartmentId == id);
            if (department == null) return NotFound();
            ViewData["DepartmentInfo"] = "Department information and Head of Department";
            return View("DepartmentDetails", department);
        }

        [HttpGet("Faculty")]
        public IActionResult FacultyIndex()
        {
            var result = facultyMembers.Select(f => new FacultyViewModel
            {
                FacultyId = f.FacultyId,
                Name = f.Name,
                Email = f.Email,
                Designation = f.Designation,
                DepartmentId = f.DepartmentId,
                DepartmentName = departments.FirstOrDefault(d => d.DepartmentId == f.DepartmentId)?.DepartmentName ?? "Unknown"
            }).ToList();
            return View("FacultyIndex", result);
        }

        [HttpGet("Faculty/Details/{id:int}")]
        public IActionResult FacultyDetails(int id)
        {
            var f = facultyMembers.FirstOrDefault(x => x.FacultyId == id);
            if (f == null) return NotFound();
            var vm = new FacultyViewModel
            {
                FacultyId = f.FacultyId, Name = f.Name, Email = f.Email,
                Designation = f.Designation, DepartmentId = f.DepartmentId,
                DepartmentName = departments.FirstOrDefault(d => d.DepartmentId == f.DepartmentId)?.DepartmentName ?? "Unknown"
            };
            return View(vm);
        }

        [HttpGet("Faculty/Create")]
        public IActionResult Create()
        {
            var model = new FacultyViewModel { Departments = departments };
            ViewBag.Departments = departments;
            ViewData["DepartmentInfo"] = "Select the department to which the faculty member belongs.";
            return View(model);
        }

        [HttpPost("Faculty/Create")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(FacultyViewModel model)
        {
            model.Departments = departments;
            ViewBag.Departments = departments;
            if (ModelState.IsValid)
            {
                facultyMembers.Add(new Faculty
                {
                    FacultyId = facultyMembers.Count == 0 ? 1 : facultyMembers.Max(f => f.FacultyId) + 1,
                    Name = model.Name, Email = model.Email, Designation = model.Designation,
                    DepartmentId = model.DepartmentId
                });
                TempData["SuccessMessage"] = "Faculty registered successfully!";
                return RedirectToAction(nameof(FacultyIndex));
            }
            return View(model);
        }
    }
}
