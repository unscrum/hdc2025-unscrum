using System;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Trility.Sample.Db;
using Trility.Sample.Services;

namespace Trility.Sample;

public class ValidationFunction(ILoggerFactory logger, IConfiguration configuration, SampleDbContext ctx, ISecretService secretService)
{
    private readonly ILogger _logger = logger.CreateLogger<ValidationFunction>();

    [Function("ValidateDb")]
    public async Task<HttpResponseData> GetDbCountAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Validate/Db")] HttpRequestData req)
    {
        try
        {
            _logger.LogInformation("ValidateDb Called");

            var count = await ctx.Todos.CountAsync();
            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json; charset=utf-8");
            await response.WriteStringAsync(JsonConvert.SerializeObject(new { count }));

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Unhandled exception occurred on function: {Message}", ex.Message);
            return req.CreateResponse(HttpStatusCode.Conflict);
        }
    }
    
    [Function("UpdateDb")]
    public async Task<HttpResponseData> UpdateDbAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "Validate/Db")] HttpRequestData req)
    {
        try
        {
            _logger.LogInformation("UpdateDb Called");

            var migrations = (await ctx.Database.GetPendingMigrationsAsync()).ToArray();
            object payload;
            if (migrations.Any())
            {
 
                _logger.LogInformation("Migrating...");
                await ctx.Database.MigrateAsync();
                payload = new { status = "migration complete", migrations };

            }
            else
            {
                payload = new { status = "no migration needed" };
                _logger.LogInformation("No Migrations");
            }
            
            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json; charset=utf-8");
            await response.WriteStringAsync(JsonConvert.SerializeObject(payload));

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Unhandled exception occurred on function: {Message}", ex.Message);
            return req.CreateResponse(HttpStatusCode.Conflict);
        }
    }
    
    
    [Function("ValidateVersion")]
    public async Task<HttpResponseData> GetVersionAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Validate/Version")] HttpRequestData req)
    {
        try
        {
           
            _logger.LogInformation("ValidateVersion Called");
            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json; charset=utf-8");
            await response.WriteStringAsync(JsonConvert.SerializeObject(new
                { version = FileVersionInfo.GetVersionInfo(GetType().Assembly.Location).ProductVersion }));

            return response;

        }
        catch (Exception ex)
        {   _logger.LogCritical(ex, "Unhandled exception occurred on function: {Message}", ex.Message);
            return req.CreateResponse(HttpStatusCode.Conflict);
        }
    }
    

    [Function("ValidateSecret")]
    public async Task<HttpResponseData> GetSecretAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Validate/Secret/{id}")]
        HttpRequestData req, string id)
    {
        try
        {

            _logger.LogInformation("ValidateSecret Called");

            var (exists, secret) = await secretService.GetSecretAsync(id);
            if (exists)
            {
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json; charset=utf-8");
                await response.WriteStringAsync(JsonConvert.SerializeObject(new { name = id, value = secret }));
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
    
    [Function("ValidateConfigSecret")]
    public async Task<HttpResponseData> GetSecretFormConfigAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "Validate/ConfigSecret/{id}")]
        HttpRequestData req, string id)
    {
        try
        {

            _logger.LogInformation("ValidateConfigSecret Called");
            var (exists, secret) = await secretService.GetSecretThroughAppConfigAsync(id);
            if (exists)
            {
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json; charset=utf-8");
                await response.WriteStringAsync(JsonConvert.SerializeObject(new { name = id, value = secret }));
                return response;
            }

            return await Task.FromResult(req.CreateResponse(HttpStatusCode.BadRequest));

        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Unhandled exception occurred on function: {Message}", ex.Message);
            return req.CreateResponse(HttpStatusCode.Conflict);
        }
    }
}