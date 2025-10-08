using EmployeeApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace EmployeeApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private static List<Employee> employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Maharth", Department = "Dotnet", Mobile = "9876543210", Email = "Maharth@gmail.com" },
            new Employee { Id = 2, Name = "John", Department = "IT", Mobile = "9123456789", Email = "john@gmail.com" }
        };

        [HttpGet("all")]
        public IActionResult GetAllEmployees() => Ok(employees);

        [HttpGet("{id}")]
        public IActionResult GetEmployeeById([FromRoute] int id)
        {
            var emp = employees.FirstOrDefault(e => e.Id == id);
            return emp != null ? Ok(emp) : NotFound();
        }

        [HttpGet("bydept")]
        public IActionResult GetEmployeesByDept([FromQuery] string department)
        {
            var result = employees.Where(e => e.Department == department).ToList();
            return Ok(result);
        }

        [HttpPost]
        public IActionResult AddEmployee([FromBody] Employee employee)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            employees.Add(employee);
            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.Id }, employee);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateEmployee([FromRoute] int id, [FromBody] Employee updated)
        {
            var emp = employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();

            emp.Name = updated.Name;
            emp.Department = updated.Department;
            emp.Mobile = updated.Mobile;
            emp.Email = updated.Email;
            return NoContent();
        }

        [HttpPatch("email/{id}")]
        public IActionResult UpdateEmployeeEmail([FromRoute] int id, [FromBody] string newEmail)
        {
            var emp = employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();

            if (!new EmailAddressAttribute().IsValid(newEmail))
                return BadRequest("Invalid email format.");

            emp.Email = newEmail;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee([FromRoute] int id)
        {
            var emp = employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();

            employees.Remove(emp);
            return NoContent();
        }

        [HttpOptions]
        public IActionResult Options()
        {
            Response.Headers.Add("Allow", "GET,POST,PUT,PATCH,DELETE,OPTIONS");
            return Ok();
        }
    }
}
