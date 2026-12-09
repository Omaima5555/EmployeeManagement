using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Models.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext db;
        public EmployeeRepository(AppDbContext db) => this.db = db;

        public async Task<IEnumerable<Employee>> GetEmployees() =>
            await db.Employees.ToListAsync();

        public Task<Employee?> GetEmployee(int employeeId) =>
            db.Employees.Include(e => e.Department)
              .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);

        public Task<Employee?> GetEmployeeByEmail(string email) =>
            db.Employees.FirstOrDefaultAsync(e => e.Email == email);

        public async Task<Employee> AddEmployee(Employee employee)
        {
            employee.Department = null; // évite de recréer le département
            var result = await db.Employees.AddAsync(employee);
            await db.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<Employee?> UpdateEmployee(Employee employee)
        {
            var result = await db.Employees.FindAsync(employee.EmployeeId);
            if (result == null) return null;
            result.FirstName = employee.FirstName;
            result.LastName = employee.LastName;
            result.Email = employee.Email;
            result.DateOfBrith = employee.DateOfBrith;
            result.Gender = employee.Gender;
            result.DepartmentId = employee.DepartmentId;
            result.PhotoPath = employee.PhotoPath;
            await db.SaveChangesAsync();
            return result;
        }

        public async Task<Employee?> DeleteEmployee(int employeeId)
        {
            var result = await db.Employees.FindAsync(employeeId);
            if (result == null) return null;
            db.Employees.Remove(result);
            await db.SaveChangesAsync();
            return result;
        }

        public async Task<IEnumerable<Employee>> Search(string? name, Gender? gender)
        {
            IQueryable<Employee> query = db.Employees;
            if (!string.IsNullOrEmpty(name))
                query = query.Where(e => e.FirstName.Contains(name) || e.LastName.Contains(name));
            if (gender != null)
                query = query.Where(e => e.Gender == gender);
            return await query.ToListAsync();
        }
    }
}
