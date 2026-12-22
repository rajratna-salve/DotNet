using Assignment3_CourseRegistration.Models;
namespace Assignment3_CourseRegistration.Repositories;
public interface ICourseRepository
{
    List<Course> GetCourses();
    Course? GetCourse(int id);
    void Register(Student student, int courseId, DateTime registrationDate);
}
