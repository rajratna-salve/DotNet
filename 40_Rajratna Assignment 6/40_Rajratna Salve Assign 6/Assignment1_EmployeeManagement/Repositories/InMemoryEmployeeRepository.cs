using Assignment1_EmployeeManagement.Models;
namespace Assignment1_EmployeeManagement.Repositories;
public class InMemoryEmployeeRepository : IEmployeeRepository
{
    private static readonly List<Employee> employees = new()
    {
        new Employee { EmployeeId=1, Name="Amit Patil", Email="amit@example.com", MobileNumber="9876543210", Age=28, Gender="Male", Designation="Developer", Salary=45000, JoiningDate=new DateTime(2024,1,10) },
        new Employee { EmployeeId=2, Name="Priya Sharma", Email="priya@example.com", MobileNumber="9876501234", Age=30, Gender="Female", Designation="Manager", Salary=65000, JoiningDate=new DateTime(2023,6,15) }
    };
    private static int nextId = 3;
    public List<Employee> GetAll() => employees;
    public Employee? GetById(int id) => employees.FirstOrDefault(e => e.EmployeeId == id);
    public void Add(Employee employee) { employee.EmployeeId = nextId++; employees.Add(employee); }
}
