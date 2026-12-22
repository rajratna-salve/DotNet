using Assignment3_CourseRegistration.Models;
namespace Assignment3_CourseRegistration.Repositories;
public class InMemoryCourseRepository : ICourseRepository
{
    private static readonly List<Course> courses = new()
    {
        new Course { CourseId=1, CourseName="ASP.NET Core MVC", Description="Build web applications using MVC.", Duration="8 Weeks", Fees=6000 },
        new Course { CourseId=2, CourseName="Java Programming", Description="Core Java and object-oriented programming.", Duration="6 Weeks", Fees=4500 },
        new Course { CourseId=3, CourseName="Python Programming", Description="Python fundamentals and projects.", Duration="4 Weeks", Fees=3500 }
    };
    private static readonly List<(Student student, int courseId, DateTime date)> registrations = new();
    private static int nextStudentId = 1;
    public List<Course> GetCourses() => courses;
    public Course? GetCourse(int id) => courses.FirstOrDefault(c => c.CourseId == id);
    public void Register(Student student, int courseId, DateTime registrationDate)
    {
        student.StudentId = nextStudentId++;
        registrations.Add((student, courseId, registrationDate));
    }
}
