
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;
using WebApplication2.Repositories;

namespace WebApplication2.Controllers
{
    public class TeacherController : Controller
    {
        private readonly ITeacherRepository _teacherRepository;

        // Constructor Injection
        public TeacherController(ITeacherRepository teacherRepository)
        {
            _teacherRepository = teacherRepository;
        }

        // GET: /Teacher/Index
        [HttpGet]
        public IActionResult Index()
        {
            var teachers = _teacherRepository.GetAll();
            return View(teachers);
        }

        // GET: /Teacher/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Teacher/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Teacher teacher)
        {
            if (ModelState.IsValid)
            {
                _teacherRepository.Add(teacher);

                TempData["SuccessMessage"] = "Teacher added successfully!";

                return RedirectToAction("Index");
            }

            return View(teacher);
        }

        // GET: /Teacher/Details/1
        public IActionResult Details(int id)
        {
            var teacher = _teacherRepository.GetById(id);

            if (teacher == null)
            {
                return NotFound();
            }

            return View(teacher);
        }
    }
}
