using System.Xml.Linq;
using WebApplication2.Models;

namespace WebApplication2.Repositories
{
    public class InMemoryStudentRepository : IStudentRepository
    {
        private static readonly List<Student> _students = new();

        private static int _nextId = 1;

        public List<Student> GetAll()
        {
            return _students;
        }

        public Student? GetById(int id)
        {
            return _students.FirstOrDefault(s => s.StudentId == id);
        }

        public void Add(Student student)
        {
            student.StudentId = _nextId++;

            _students.Add(student);
        }

        public void Update(Student student)
        {
            var existingStudent = GetById(student.StudentId);

            if (existingStudent != null)
            {
                existingStudent.Name = student.Name;
                existingStudent.Email = student.Email;
                existingStudent.Course = student.Course;
                existingStudent.Age = student.Age;
            }
        }

        public void Delete(int id)
        {
            var student = GetById(id);

            if (student != null)
            {
                _students.Remove(student);
            }
        }
    }
}
