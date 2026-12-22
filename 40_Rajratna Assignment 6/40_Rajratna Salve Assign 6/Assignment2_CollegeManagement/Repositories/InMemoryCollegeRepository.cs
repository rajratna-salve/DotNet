using Assignment2_CollegeManagement.Models;
namespace Assignment2_CollegeManagement.Repositories;
public class InMemoryCollegeRepository : ICollegeRepository
{
    private static readonly List<Department> departments = new()
    {
        new Department { DepartmentId=1, DepartmentName="Computer Science", Description="Computing and software", HODName="Dr. Mehta" },
        new Department { DepartmentId=2, DepartmentName="Information Technology", Description="Information systems", HODName="Dr. Joshi" },
        new Department { DepartmentId=3, DepartmentName="Commerce", Description="Business and commerce", HODName="Dr. Shah" }
    };
    private static readonly List<Faculty> faculty = new()
    {
        new Faculty { FacultyId=1, Name="Neha Kulkarni", Email="neha@college.edu", Designation="Assistant Professor", DepartmentId=1 }
    };
    private static int nextId = 2;
    public List<Department> GetDepartments() => departments;
    public Department? GetDepartment(int id) => departments.FirstOrDefault(d => d.DepartmentId == id);
    public List<Faculty> GetFaculty() => faculty;
    public Faculty? GetFacultyById(int id) => faculty.FirstOrDefault(f => f.FacultyId == id);
    public void AddFaculty(Faculty item) { item.FacultyId = nextId++; faculty.Add(item); }
}
