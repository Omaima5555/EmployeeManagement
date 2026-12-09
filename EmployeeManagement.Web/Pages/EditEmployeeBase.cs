using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagement.Web.Pages
{
    public class EditEmployeeBase : ComponentBase
    {
        [Inject] public IEmployeeService EmployeeService { get; set; } = default!;
        [Inject] public IDepartmentService DepartmentService { get; set; } = default!;
        [Inject] public NavigationManager Navigation { get; set; } = default!;
        [Parameter] public string Id { get; set; } = "";

        public Employee Employee { get; set; } = new();
        public List<Department> Departments { get; set; } = new();
        public string DepartmentId { get; set; } = "";

        protected override async Task OnInitializedAsync()
        {
            Employee = await EmployeeService.GetEmployee(int.Parse(Id)) ?? new();
            Departments = (await DepartmentService.GetDepartments()).ToList();
            DepartmentId = Employee.DepartmentId.ToString();
        }

        public string? Message { get; set; }

        protected async Task Save()
        {
            Employee.DepartmentId = int.Parse(DepartmentId);
            Employee.Department = null;
            if (await EmployeeService.UpdateEmployee(Employee))
                Navigation.NavigateTo("EmployeeList");
            else
                Message = "Échec de l'enregistrement.";
        }
    }
}
