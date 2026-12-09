using EmployeeManagement.Models;

namespace EmployeeManagement.Api.Models.Repositories
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<Department>> GetDepartments();
        Task<Department?> GetDepartment(int departmentId);
    }
}
