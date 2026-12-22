using Assignment1_EmployeeManagement.Models;
namespace Assignment1_EmployeeManagement.Repositories;
public interface IEmployeeRepository
{
    List<Employee> GetAll();
    Employee? GetById(int id);
    void Add(Employee employee);
}
