using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Trility.Sample.Models;
using Trility.Sample.Services;

namespace Trility.Sample;

public class ConverseFunction(ILoggerFactory logger, IChatIntegrationService chatIntegrationService)
{
    private readonly ILogger _logger = logger.CreateLogger<ConverseFunction>();

    [Function("StartChat")]
    public async Task<HttpResponseData> GetStartChatAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "chat")] HttpRequestData req)
    {
        try
        {
            _logger.LogInformation("GetStartChatAsync Called");

            var model = await chatIntegrationService.StartConversation();
            
            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json");
            await response.WriteStringAsync(JsonConvert.SerializeObject(model));
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Unhandled exception occurred on function: {Message}", ex.Message);
            return req.CreateResponse(HttpStatusCode.Conflict);
        }
    }
    [Function("HydrateChat")]
    public async Task<HttpResponseData> GetHydrateChatAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "chat/{id:guid}")] HttpRequestData req, Guid id)
    {
        try
        {
            _logger.LogInformation("GetHydrateChatAsync Called");
            
            var (success, model) = await chatIntegrationService.HydrateCoversation(id);
            if (!success)
                return req.CreateResponse(HttpStatusCode.NotFound);

            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json");
            await response.WriteStringAsync(JsonConvert.SerializeObject(model));

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Unhandled exception occurred on function: {Message}", ex.Message);
            return req.CreateResponse(HttpStatusCode.Conflict);
        }
    }
    
    [Function("ContinueChat")]
    public async Task<HttpResponseData> PostChatAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "chat")] HttpRequestData req, [FromBody] ConversationRequestModel request)
    {
        try
        {
            _logger.LogInformation("PostChatAsync Called");
            var (success, model) = await chatIntegrationService.Converse(request);
            if (!success)
                return req.CreateResponse(HttpStatusCode.NotFound);

            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json");
            await response.WriteStringAsync(JsonConvert.SerializeObject(model));

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Unhandled exception occurred on function: {Message}", ex.Message);
            return req.CreateResponse(HttpStatusCode.Conflict);
        }
    }
}