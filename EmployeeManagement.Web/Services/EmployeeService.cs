using System.Net.Http.Json;
using EmployeeManagement.Models;

namespace EmployeeManagement.Web.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly HttpClient httpClient;
        public EmployeeService(HttpClient httpClient) => this.httpClient = httpClient;

        public async Task<IEnumerable<Employee>> GetEmployees() =>
            await httpClient.GetFromJsonAsync<Employee[]>("api/employees") ?? Array.Empty<Employee>();

        public Task<Employee?> GetEmployee(int id) =>
            httpClient.GetFromJsonAsync<Employee>($"api/employees/{id}");

        public async Task<bool> UpdateEmployee(Employee employee) =>
            (await httpClient.PutAsJsonAsync($"api/employees/{employee.EmployeeId}", employee)).IsSuccessStatusCode;

        public async Task<bool> DeleteEmployee(int id) =>
            (await httpClient.DeleteAsync($"api/employees/{id}")).IsSuccessStatusCode;
    }
}
