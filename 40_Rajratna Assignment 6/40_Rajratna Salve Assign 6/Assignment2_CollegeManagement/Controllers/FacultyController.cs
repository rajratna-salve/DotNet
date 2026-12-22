using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Assignment2_CollegeManagement.Models;
using Assignment2_CollegeManagement.Repositories;
using Assignment2_CollegeManagement.ViewModels;
namespace Assignment2_CollegeManagement.Controllers;
[Route("College/Faculty")]
public class FacultyController : Controller
{
    private readonly ICollegeRepository repository;
    public FacultyController(ICollegeRepository repository) { this.repository = repository; }

    [HttpGet("")]
    public IActionResult Index()
    {
        var list = repository.GetFaculty().Select(f => new FacultyViewModel {
            FacultyId=f.FacultyId, Name=f.Name, Email=f.Email, Designation=f.Designation,
            DepartmentId=f.DepartmentId,
            DepartmentName=repository.GetDepartment(f.DepartmentId)?.DepartmentName
        }).ToList();
        ViewData["Heading"] = "Faculty Members";
        return View(list);
    }

    [HttpGet("Details/{id:int}")]
    public IActionResult Details(int id)
    {
        var f = repository.GetFacultyById(id);
        if (f == null) return NotFound();
        var model = new FacultyViewModel { FacultyId=f.FacultyId, Name=f.Name, Email=f.Email, Designation=f.Designation,
            DepartmentId=f.DepartmentId, DepartmentName=repository.GetDepartment(f.DepartmentId)?.DepartmentName };
        return View(model);
    }

    [HttpGet("Create")]
    public IActionResult Create()
    {
        var model = new FacultyViewModel();
        LoadDepartments(model);
        return View(model);
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public IActionResult Create(FacultyViewModel model)
    {
        if (!ModelState.IsValid) { LoadDepartments(model); return View(model); }
        repository.AddFaculty(new Faculty { Name=model.Name, Email=model.Email, Designation=model.Designation, DepartmentId=model.DepartmentId });
        TempData["SuccessMessage"] = "Faculty member registered successfully!";
        return RedirectToAction(nameof(Index));
    }

    private void LoadDepartments(FacultyViewModel model)
    {
        model.Departments = repository.GetDepartments()
            .Select(d => new SelectListItem { Value=d.DepartmentId.ToString(), Text=d.DepartmentName }).ToList();
        ViewBag.DepartmentMessage = "Select the department to which the faculty member belongs.";
    }
}
