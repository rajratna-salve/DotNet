using WebApplication2.Models;

namespace WebApplication2.Repositories
{
    public interface IStudentRepository
    {
        List<Student> GetAll();

        Student? GetById(int id);

        void Add(Student student);

        void Update(Student student);

        void Delete(int id);
    }
}
