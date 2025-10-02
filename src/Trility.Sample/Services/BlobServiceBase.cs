using System;
using System.Threading.Tasks;
using Azure.Identity;
using Azure.Storage.Blobs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Trility.Sample.Services;

internal abstract class BlobServiceBase(IConfiguration configuration, ILogger logger)
{
    protected abstract string ContainerName { get; }

    protected async Task<BlobClient> GetBlobClientAsync(string name)
    {
        var storageSetting = configuration.GetSection(Program.AzureWebJobsStorageKey)
            .GetValue<string>("accountName");
        var endpointUri = new Uri($"https://{storageSetting}.blob.core.windows.net/");
        var cloudBlobClient = new BlobServiceClient(endpointUri, new DefaultAzureCredential());

        var container = cloudBlobClient.GetBlobContainerClient(ContainerName);
        if (!await container.ExistsAsync())
        {
            logger.LogInformation("Creating container {Container} on EndpointUri:{Uri}",
                ContainerName, endpointUri);

            await container.CreateIfNotExistsAsync();
        }

        return container.GetBlobClient(name);
    }
}