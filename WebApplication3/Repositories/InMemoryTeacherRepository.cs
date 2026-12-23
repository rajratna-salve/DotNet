
using WebApplication2.Models;

namespace WebApplication2.Repositories
{
    public class InMemoryTeacherRepository : ITeacherRepository
    {
        private static readonly List<Teacher> _teachers = new();
        private static int _nextId = 1;

        public List<Teacher> GetAll()
        {
            return _teachers;
        }

        public Teacher? GetById(int id)
        {
            return _teachers.FirstOrDefault(t => t.TeacherId == id);
        }

        public void Add(Teacher teacher)
        {
            teacher.TeacherId = _nextId++;
            _teachers.Add(teacher);
        }

        public void Update(Teacher teacher)
        {
            var existingTeacher = GetById(teacher.TeacherId);

            if (existingTeacher != null)
            {
                existingTeacher.Name = teacher.Name;
                existingTeacher.Email = teacher.Email;
                existingTeacher.Subject = teacher.Subject;
                existingTeacher.Age = teacher.Age;
            }
        }

        public void Delete(int id)
        {
            var teacher = GetById(id);

            if (teacher != null)
            {
                _teachers.Remove(teacher);
            }
        }
    }
}
