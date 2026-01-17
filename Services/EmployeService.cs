using practiceForDlt.Models;
using System.Linq;
namespace practiceForDlt.Services
{
    public class EmployeService : IEmployeService
    {
        private static List<Employee> _employees = new List<Employee>
        {
            new Employee {Id = 1, Name = "shafi" , Department="IT"}
        };

        public List<Employee> GetAll()
        {
            return _employees;
        }
        public Employee Add(Employee employee)
        {
            employee.Id = _employees.Count + 1;
            _employees.Add(employee);
            return employee;
        }

        public Employee? Update(int id ,Employee employee)
        {
            var existingEmployee = _employees.FirstOrDefault(e => e.Id == id);

            if(existingEmployee == null)
            {
                return null;
            }
            existingEmployee.Name = employee.Name;
            existingEmployee.Department = employee.Department;

            return existingEmployee;
        }

        public bool Delete(int id)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);

            if (employee == null)
            {
                return false;
            }

            _employees.Remove(employee);
            return true ;

        }
    }
}