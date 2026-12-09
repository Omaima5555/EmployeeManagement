using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Models.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly AppDbContext db;
        public DepartmentRepository(AppDbContext db) => this.db = db;

        public async Task<IEnumerable<Department>> GetDepartments() =>
            await db.Departments.ToListAsync();

        public Task<Department?> GetDepartment(int departmentId) =>
            db.Departments.FirstOrDefaultAsync(d => d.DepartmentId == departmentId);
    }
}
