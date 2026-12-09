using EmployeeManagement.Api.Models.Repositories;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository repo;
        public EmployeesController(IEmployeeRepository repo) => this.repo = repo;

        private ObjectResult Error(string message) =>
            StatusCode(StatusCodes.Status500InternalServerError, message);

        [HttpGet]
        public async Task<ActionResult> GetEmployees()
        {
            try { return Ok(await repo.GetEmployees()); }
            catch (Exception) { return Error("Error retrieving data from the database"); }
        }

        [HttpGet("search")]
        public async Task<ActionResult> Search(string? name, Gender? gender)
        {
            try
            {
                var result = await repo.Search(name, gender);
                return result.Any() ? Ok(result) : NotFound();
            }
            catch (Exception) { return Error("Error retrieving data from the database"); }
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Employee>> GetEmployee(int id)
        {
            try
            {
                var result = await repo.GetEmployee(id);
                if (result == null) return NotFound();
                return result;
            }
            catch (Exception) { return Error("Error retrieving data from the database"); }
        }

        [HttpPost]
        public async Task<ActionResult<Employee>> CreateEmployee(Employee employee)
        {
            try
            {
                if (await repo.GetEmployeeByEmail(employee.Email) != null)
                {
                    ModelState.AddModelError("email", "Employee email already in use");
                    return BadRequest(ModelState);
                }
                var created = await repo.AddEmployee(employee);
                return CreatedAtAction(nameof(GetEmployee), new { id = created.EmployeeId }, created);
            }
            catch (Exception) { return Error("Error creating new employee record"); }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Employee>> UpdateEmployee(int id, Employee employee)
        {
            try
            {
                if (id != employee.EmployeeId) return BadRequest("Employee ID mismatch");
                var result = await repo.UpdateEmployee(employee);
                if (result == null) return NotFound($"Employee with Id = {id} not found");
                return result;
            }
            catch (Exception) { return Error("Error updating data"); }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Employee>> DeleteEmployee(int id)
        {
            try
            {
                var result = await repo.DeleteEmployee(id);
                if (result == null) return NotFound($"Employee with Id = {id} not found");
                return result;
            }
            catch (Exception) { return Error("Error deleting data"); }
        }
    }
}
