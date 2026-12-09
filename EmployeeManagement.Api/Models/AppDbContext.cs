using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }

        // Données de test
        protected override void OnModelCreating(ModelBuilder b)
        {
            string[] depts = { "IT", "HR", "Payroll", "Admin" };
            b.Entity<Department>().HasData(depts.Select((n, i) =>
                new Department { DepartmentId = i + 1, DepartmentName = n }));
            b.Entity<Employee>().HasData(
                E(1, "John", "Hastings", Gender.Male, 1),
                E(2, "Sam", "Galloway", Gender.Male, 2),
                E(3, "Mary", "Smith", Gender.Female, 3),
                E(4, "Sara", "Longway", Gender.Female, 4));
        }

        private static Employee E(int id, string first, string last, Gender g, int dept) => new()
        {
            EmployeeId = id, FirstName = first, LastName = last, Gender = g, DepartmentId = dept,
            Email = $"{first.ToLower()}@exemple.com",
            DateOfBrith = new DateTime(1990, 1, id),
            PhotoPath = $"images/{first.ToLower()}.svg"
        };
    }
}
