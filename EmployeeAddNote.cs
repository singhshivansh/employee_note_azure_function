using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace EmployeeNote;

public class EmployeeAddNote
{
    private readonly ILogger<EmployeeAddNote> _logger;
    private readonly IEmployeeService _employeeService;

    public EmployeeAddNote(IEmployeeService employeeService, ILogger<EmployeeAddNote> logger)
    {
        _logger = logger;
        _employeeService = employeeService;
    }

    [Function("EmployeeAddNote")]
    public async Task<IActionResult> RunAsync([HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequest req)
    {
        string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        var data = JsonSerializer.Deserialize<Model.EmployeeNote>(requestBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var employee = new Model.EmployeeNote();
        if (data != null)
        {
            employee =  _employeeService.AddNote(data);
        }    
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return new OkObjectResult(employee);
    }
}
