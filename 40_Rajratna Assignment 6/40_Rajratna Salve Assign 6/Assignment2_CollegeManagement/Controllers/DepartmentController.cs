using Microsoft.AspNetCore.Mvc;
using Assignment2_CollegeManagement.Repositories;
namespace Assignment2_CollegeManagement.Controllers;
[Route("College/Departments")]
public class DepartmentController : Controller
{
    private readonly ICollegeRepository repository;
    public DepartmentController(ICollegeRepository repository) { this.repository = repository; }
    [HttpGet("")]
    public IActionResult Index()
    {
        ViewData["Heading"] = "College Departments";
        return View("~/Views/Department/Index.cshtml", repository.GetDepartments());
    }
    [HttpGet("{id:int}")]
    public IActionResult Details(int id)
    {
        var department = repository.GetDepartment(id);
        if (department == null) return NotFound();
        ViewData["DepartmentInfo"] = "Department information";
        return View("~/Views/Department/Details.cshtml", department);
    }
}
