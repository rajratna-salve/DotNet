using Assignment2_CollegeManagement.Models;
namespace Assignment2_CollegeManagement.Repositories;
public interface ICollegeRepository
{
    List<Department> GetDepartments();
    Department? GetDepartment(int id);
    List<Faculty> GetFaculty();
    Faculty? GetFacultyById(int id);
    void AddFaculty(Faculty faculty);
}
