using System;
using System.Threading.Tasks;
using Azure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.AzureAppConfiguration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Trility.Sample.Db;
using Trility.Sample.Services;

namespace Trility.Sample;

internal static class Program
{
    public const string AzureWebJobsStorageKey = "AzureWebJobsStorage";
    public const string AzureKeyVaultName = "KeyVaultName";
    public static async Task Main(string[] args)
    {
        var host = new HostBuilder()
            .ConfigureFunctionsWorkerDefaults()
            .ConfigureAppConfiguration((ctx,builder) =>
            {

                var endpoint = ctx.Configuration.GetValue<string>("APP_CONFIG");
                builder.AddAzureAppConfiguration(options =>
                {
                    options
                        .Connect(new Uri(endpoint), new DefaultAzureCredential())
                        .ConfigureKeyVault(vaultOptions => vaultOptions.SetCredential(new DefaultAzureCredential()))
                        .ConfigureRefresh(refreshOptions =>
                        {
                            refreshOptions.RegisterAll();
                            refreshOptions.SetRefreshInterval(TimeSpan.FromHours(1));
                        })
                        .LoadBalancingEnabled = false;

                });
            })
            .ConfigureServices((context, s) =>
                s.AddSingleton(context.Configuration)
                    .AddSampleDbContext(context.Configuration)
                    .AddScoped<IBlobService, BlobService>()
                    .AddScoped<IChatBlobService, ChatBlobService>()
                    .AddScoped<ISecretService, SecretService>()
                    .AddScoped<ITodoService, TodoService>()
                    .AddScoped<IChatIntegrationService, ChatIntegrationService>()
                    .AddAzureAppConfiguration()
            ).Build();

        await host.RunAsync();
    }
}