using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Trility.Sample.Services;

namespace Trility.Sample;

public class BlobFunction(ILoggerFactory logger, IBlobService blobService)
{
    private readonly ILogger _logger = logger.CreateLogger<BlobFunction>();

    [Function("GetJson")]
    public async Task<HttpResponseData> GetAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jsonblob/{id}")] HttpRequestData req, string id)
    {
        try
        {
            _logger.LogInformation("GetJson Called");

            var (exists, contents) = await blobService.GetTextBlob(id);
            if (exists)
            {
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(contents);
                return response;
            }

            return req.CreateResponse(HttpStatusCode.BadRequest);
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Unhandled exception occurred on function: {Message}", ex.Message);
            return req.CreateResponse(HttpStatusCode.Conflict);
        }
    }
    [Function("PutJson")]
    public async Task<HttpResponseData> PutAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jsobblob/{id}")] HttpRequestData req, string id)
    {
        try
        {
            _logger.LogInformation("PutJson Called");
            using var sr = new StreamReader(req.Body);
            
            await blobService.PutTextBlob(id, await sr.ReadToEndAsync());
            return req.CreateResponse(HttpStatusCode.OK);
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Unhandled exception occurred on function: {Message}", ex.Message);
            return req.CreateResponse(HttpStatusCode.Conflict);
        }
    }
}