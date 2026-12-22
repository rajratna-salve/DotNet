using Microsoft.AspNetCore.Mvc;
using Assignment1_EmployeeManagement.Models;
using Assignment1_EmployeeManagement.Repositories;
namespace Assignment1_EmployeeManagement.Controllers;
public class EmployeeController : Controller
{
    private readonly IEmployeeRepository repository;
    private readonly string[] designations = { "Developer", "Tester", "Manager", "HR", "Designer" };
    public EmployeeController(IEmployeeRepository repository) { this.repository = repository; }

    [HttpGet]
    public IActionResult Index(string? searchName, string? designation)
    {
        ViewData["Heading"] = "Employee List";
        var employees = repository.GetAll();
        if (!string.IsNullOrWhiteSpace(searchName))
            employees = employees.Where(e => e.Name.Contains(searchName, StringComparison.OrdinalIgnoreCase)).ToList();
        if (!string.IsNullOrWhiteSpace(designation))
            employees = employees.Where(e => e.Designation == designation).ToList();
        ViewBag.Designations = designations;
        ViewBag.SearchName = searchName;
        ViewBag.SelectedDesignation = designation;
        return View(employees);
    }

    [HttpGet]
    [Route("Employee/Details/{id:int}")]
    public IActionResult Details(int id)
    {
        var employee = repository.GetById(id);
        if (employee == null) return NotFound();
        return View(employee);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Designations = designations;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Employee employee)
    {
        ViewBag.Designations = designations;
        if (!ModelState.IsValid) return View(employee);
        repository.Add(employee);
        TempData["SuccessMessage"] = "Employee registered successfully!";
        return RedirectToAction(nameof(Index));
    }
}
