using Microsoft.AspNetCore.Mvc;
using practiceForDlt.Models;

namespace practiceForDlt.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private static List<Employee> employees = new List<Employee>
        {
            new Employee {Id=1 ,Name ="shafi" , Department = "It"},
            new Employee {Id=2 ,Name ="Majid" , Department = "Accounts"}
        };

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(employees);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Employee employee)
        {
            if(employee == null)
            {
                return BadRequest("Employee data is required");
            }

            employee.Id = employees.Count + 1;
            employees.Add(employee);

            return Ok(employee);
            
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id,[FromBody] Employee updateEmployee)
        {
            if(updateEmployee == null)
            {
                return BadRequest("Employee data is required");
            }
            var existingEmployee = employees.FirstOrDefault(e=> e.Id == id);

            if(existingEmployee == null)
            {
                return NotFound("Employe not Found");
            }
            existingEmployee.Name = updateEmployee.Name;
            existingEmployee.Department = updateEmployee.Department;

            return Ok(existingEmployee);  
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var employee = employees.FirstOrDefault(e => e.Id == id);

            if(employee == null)
            {
                return NotFound("employee not found ");
            }
            employees.Remove(employee);
            return Ok(employees);
        }


    }
}