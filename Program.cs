using EmployeeNote;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);

// You can add global configurations or dependency injection here 
// e.g., builder.Services.AddSingleton<IMyService, MyService>();

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication().
    ConfigureServices(services =>
    {
        services.AddSingleton<IEmployeeService, EmployeeService>();
    }).Build();

host.Run();

//builder.Build().Run();
