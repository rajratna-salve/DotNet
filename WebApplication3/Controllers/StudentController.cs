using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{




    using Microsoft.AspNetCore.Mvc;
 
    using WebApplication2.Repositories;

    namespace StudentManagementSystem.Controllers
    {
        public class StudentController : Controller
        {
            private readonly IStudentRepository _studentRepository;

            // Constructor Injection
            public StudentController(IStudentRepository studentRepository)
            {
                _studentRepository = studentRepository;
            }

            // GET: /Student/Index
            [HttpGet]
            public IActionResult Index()
            {
                var students = _studentRepository.GetAll();

                return View(students);
            }

            // GET: /Student/Create
            [HttpGet]
            public IActionResult Create()
            {
                return View();
            }

            // POST: /Student/Create
            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Create(Student student)
            {
                if (ModelState.IsValid)
                {
                    _studentRepository.Add(student);

                    TempData["SuccessMessage"] = "Student added successfully!";

                    return RedirectToAction("Index");
                }

                return View(student);
            }

            // GET: /Student/Details/1
            public IActionResult Details(int id)
            {
                var student = _studentRepository.GetById(id);

                if (student == null)
                {
                    return NotFound();
                }

                return View(student);
            }
        }
    }










    /* public class StudentController : Controller
     {
         public IActionResult Index()
         {
             ViewData["Title"] = "Student Management System";

             ViewData["StudentName"] = "Rahul Sharma";

             ViewData["Course"] = "BCA";

             //ViewBag.Title = "Student Management System";

             //ViewBag.StudentName = "Rahul Sharma";

             //ViewBag.Course = "BCA";
             return View();
         }


         public IActionResult RazorSyntax()
         {

             return View();
         }
         public IActionResult ShowMyName()
         {
             return View();
         }
         public IActionResult GoToStudents()
         {
             return RedirectToAction("index");
         }
         public IActionResult ValidateStudent(int age)
         {
             if (age < 18)
             {
                 return BadRequest("Student age must be 18 or above");
             }

             return Content("Valid student");
         }
         //Ok – Returning HTTP 200
         public IActionResult CheckStatus()
         {
             return Ok("Application is running successfully");
         }
         public IActionResult FindStudent(int id)
         {
             if (id <= 0)
             {
                 return NotFound("Student not found");
             }

             return Content("Student ID: " + id);
         }
         public IActionResult Welcome()
         {
             TempData["Msg"] = "pass this infromation from welcome to index";
             return RedirectToAction("index");
         }


         public IActionResult HtmlHelperDemo()
         {
             Student student = new Student()
             {
                 StudentId = 101,
                 Name = "Sumit",
                 Email = "sumit@gmail.com",
                 Course = "BCA",
                 Age = 25
             };

             return View(student);
         }

         [HttpGet]
         public IActionResult Create()
         {
             return View();
         }

         // POST: Receive Student Form Data
         [HttpPost]
         public IActionResult Create(Student student)
         {
             if (ModelState.IsValid)
             {
                 return RedirectToAction("Index");
             }

             return View(student);
         }

         public IActionResult TagHelperDemo()
         {
             Student student = new Student()
             {
                 StudentId = 101,
                 Name = "Sumit",
                 Email = "sumit@gmail.com",
                 Course = "BCA",
                 Age = 25
             };

             return View(student);
         }

         public IActionResult StronglyTypedDemo()
         {
             Student student = new Student()
             {
                 StudentId = 101,
                 Name = "Sumit",
                 Email = "sumit@gmail.com",
                 Course = "BCA",
                 Age = 25
             };

             return View(student);
         }
         public IActionResult Details()
         {
             List<Student> students = new List<Student>();
             students.Add(new Student
             {
                 StudentId = 101,
                 Name = "Rahul",
                 Email = "rahul@gmail.com",
                 Course = "BCA",
                 Age = 21
             });

             students.Add(new Student
             {
                 StudentId = 102,
                 Name = "Amit",
                 Email = "amit@gmail.com",
                 Course = "MCA",
                 Age = 23
             });

             students.Add(new Student
             {
                 StudentId = 103,
                 Name = "Priya",
                 Email = "priya@gmail.com",
                 Course = "BBA",
                 Age = 20
             });


             return View(students);
         }
         public IActionResult GetStudent()
         {
             var student = new
             {
                 StudentId = 101,
                 Name = "Rahul Sharma",
                 Email = "rahul@gmail.com",
                 Course = "BCA"
             };

             return Json(student);
         }

         public IActionResult GetMydetails()
         {
             return View();
         }
         //   TempData["msg"] = "got welcome message successfully!";
     }*/
}
