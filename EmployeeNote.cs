using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EmployeeNote.Model;

namespace EmployeeNote;

public class EmployeeNote
{
    private readonly ILogger<EmployeeNote> _logger;
    private readonly IEmployeeService _employeeService;

    public EmployeeNote(IEmployeeService employeeService, ILogger<EmployeeNote> logger)
    {
        _logger = logger;
        _employeeService = employeeService;
    }

    [Function("EmployeeNote")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequest req)
    {
        
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        List<Model.EmployeeNote> employees = _employeeService.GetAllNotes();

        return new OkObjectResult(employees);
    }

}
