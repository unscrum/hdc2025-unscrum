using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Identity;
using Azure.Storage.Blobs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Trility.Sample.Models;

namespace Trility.Sample.Services;

public interface IChatBlobService
{
    Task Upload(Guid id, List<Message> model);
    Task<List<Message>> Download(Guid id);
}

internal class ChatBlobService(IConfiguration configuration, ILogger<ChatBlobService> logger) : BlobServiceBase(configuration, logger), IChatBlobService
{
    protected override string ContainerName => "chat-db";
    private async Task<BlobClient> GetBlob(Guid id)
    { 
        return await GetBlobClientAsync($"{id:D}.json");
    }

    public async Task Upload(Guid id, List<Message> model)
    {
        var @ref = await GetBlob(id);
        var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(model));
        await @ref.UploadAsync(new BinaryData(bytes), true);
    }

    public async Task<List<Message>> Download(Guid id)
    {
        var @ref = await GetBlob(id);
        if (!await @ref.ExistsAsync())
            throw new ArgumentException($"A file with the id {id} does not exist.", nameof(id));

        using var ms = new MemoryStream();
        await @ref.DownloadToAsync(ms);
        var bytes = ms.ToArray();
        var json = Encoding.UTF8.GetString(bytes);
        return JsonSerializer.Deserialize(json, MessageContext.Default.ListMessage);
    }
}