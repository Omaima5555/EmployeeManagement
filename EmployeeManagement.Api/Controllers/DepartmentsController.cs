using EmployeeManagement.Api.Models.Repositories;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentRepository repo;
        public DepartmentsController(IDepartmentRepository repo) => this.repo = repo;

        [HttpGet]
        public async Task<ActionResult> GetDepartments()
        {
            try { return Ok(await repo.GetDepartments()); }
            catch (Exception)
            { return StatusCode(500, "Error retrieving data from the database"); }
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Department>> GetDepartment(int id)
        {
            try
            {
                var result = await repo.GetDepartment(id);
                if (result == null) return NotFound();
                return result;
            }
            catch (Exception)
            { return StatusCode(500, "Error retrieving data from the database"); }
        }
    }
}
