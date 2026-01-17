using Microsoft.AspNetCore.Mvc;
using practiceForDlt.Models;
using practiceForDlt.Services;

namespace practiceForDlt.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeController : ControllerBase
    {
        private readonly IEmployeService _service;

        public EmployeController (IEmployeService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpPost]
        public IActionResult Create([FromBody] Employee employee)
        {
            if(employee == null)
            {
                return BadRequest("Employee data is required");
            }
            var result = _service.Add(employee);
            return Ok(result);
           
            // employee.Id = employees.Count + 1;
            // employees.Add(employee);

            // return Ok(employee);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id,[FromBody] Employee employee)
        {
            var updated = _service.Update(id,employee);
            if(updated == null )
            return NotFound("Employee not found");

            return Ok(updated);
            // if(updateEmployee == null)
            // {
            //     return BadRequest("Employee data is required");
            // }
            // var existingEmployee = employees.FirstOrDefault(e=> e.Id == id);

            // if(existingEmployee == null)
            // {
            //     return NotFound("Employe not Found");
            // }
            // existingEmployee.Name = updateEmployee.Name;
            // existingEmployee.Department = updateEmployee.Department;

            // return Ok(existingEmployee);  
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _service.Delete(id);

            if(!deleted)
            {
                return NotFound("employee not found ");
            }
            // employees.Remove(employee);
            return Ok("employee deleted successfully");
        }
    }
}