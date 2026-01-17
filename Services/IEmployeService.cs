using practiceForDlt.Models;

namespace practiceForDlt.Services
{
    public interface IEmployeService
    {
         List<Employee> GetAll();
        Employee Add(Employee employee);
        Employee? Update(int Id, Employee employee);
        bool Delete (int Id );

    }
}