using Microsoft.AspNetCore.Mvc;
using StudentWebAPI.Models;

namespace StudentWebAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        static List<Student> students = new List<Student>()
        {
            new Student
            {
                Id = 1,
                Name = "Rahul",
                Course = "Dot Net",
                Age = 22
            },

            new Student
            {
                Id = 2,
                Name = "Priya",
                Course = "Java",
                Age = 21
            }
        };

        [HttpGet]
        public IActionResult GetStudents()
        {
            return Ok(students);
        }

        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            student.Id = students.Count + 1;

            students.Add(student);

            return Ok(student);
        }
    }
}