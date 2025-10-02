using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Trility.Sample.Services;

namespace Trility.Sample;

public class TodoFunction(ILoggerFactory logger, ITodoService todoService)
{
    private readonly ILogger _logger = logger.CreateLogger<TodoFunction>();

    [Function("GetTodos")]
    public async Task<HttpResponseData> GetAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "todo")] HttpRequestData req)
    {
        try
        {
            _logger.LogInformation("GetTodos Called");

            var todos = await todoService.GetTodos(false);
            
            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json");
            await response.WriteStringAsync(JsonConvert.SerializeObject(new { todos }));
            return response;

        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Unhandled exception occurred on function: {Message}", ex.Message);
            return req.CreateResponse(HttpStatusCode.Conflict);
        }
    }
}