using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagement.Web.Pages
{
    public class EmployeeDetailsBase : ComponentBase
    {
        [Inject] public IEmployeeService EmployeeService { get; set; } = default!;
        [Parameter] public string? Id { get; set; }
        public Employee? Employee { get; set; }

        protected override async Task OnInitializedAsync()
        {
            Id ??= "1";
            Employee = await EmployeeService.GetEmployee(int.Parse(Id));
        }
    }
}
