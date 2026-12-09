using System.Net.Http.Json;
using EmployeeManagement.Models;

namespace EmployeeManagement.Web.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly HttpClient httpClient;
        public DepartmentService(HttpClient httpClient) => this.httpClient = httpClient;

        public async Task<IEnumerable<Department>> GetDepartments() =>
            await httpClient.GetFromJsonAsync<Department[]>("api/departments") ?? Array.Empty<Department>();

        public Task<Department?> GetDepartment(int id) =>
            httpClient.GetFromJsonAsync<Department>($"api/departments/{id}");
    }
}
