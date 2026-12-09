using EmployeeManagement.Web;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var api = new Uri("https://localhost:7147/"); // port de VOTRE API
builder.Services.AddHttpClient<IEmployeeService, EmployeeService>(c => c.BaseAddress = api);
builder.Services.AddHttpClient<IDepartmentService, DepartmentService>(c => c.BaseAddress = api);

await builder.Build().RunAsync();
