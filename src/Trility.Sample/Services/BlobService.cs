using System;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Trility.Sample.Services;

public interface IBlobService
{
    Task<(bool exists, string contents)> GetTextBlob(string name);
    Task PutTextBlob(string name, string content);
}

internal class BlobService(IConfiguration configuration, ILogger<BlobService> logger) : BlobServiceBase(configuration, logger), IBlobService
{
    protected override string ContainerName => "app-blobs";

    public async Task<(bool exists, string contents)> GetTextBlob(string name)
    {
        var blobClient = await GetBlobClientAsync(name);
        if (await blobClient.ExistsAsync())
        {
            var content = await blobClient.DownloadContentAsync();
            if(content.HasValue)
                return (true, Encoding.UTF8.GetString(content.Value.Content.ToArray()));
        }
        return (false, null);
    }

    public async Task PutTextBlob(string name, string content)
    {
        var blobClient = await GetBlobClientAsync(name);
        if (await blobClient.ExistsAsync())
        {
            await blobClient.DeleteAsync();
        }
        var b = new BinaryData(Encoding.UTF8.GetBytes(content), "text/plain");
        await blobClient.UploadAsync(b);
        
    }
}