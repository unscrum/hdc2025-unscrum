using System;
using System.Threading.Tasks;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.Extensions.Configuration;

namespace Trility.Sample.Services;

public interface ISecretService
{
    Task<(bool exists, string secret)> GetSecretAsync(string name);
    Task<(bool exists, string secret)> GetSecretThroughAppConfigAsync(string name);
}

internal class SecretService(IConfiguration configuration) : ISecretService
{
    public async Task<(bool exists, string secret)> GetSecretAsync(string name)
    {
        var kvName = configuration.GetConnectionString(Program.AzureKeyVaultName);
        var keyVaultUrl = new Uri($"https://{kvName}.vault.azure.net/");
        var secretClient = new SecretClient(keyVaultUrl, new DefaultAzureCredential());
        var secret = await secretClient.GetSecretAsync(name);
        
        if(secret.HasValue)
            return (true, secret.Value.Value);
        
        return (false, null);
    }
    
    
    public async Task<(bool exists, string secret)> GetSecretThroughAppConfigAsync(string name)
    {
        return await Task.Run(() =>
        {
            var value = configuration.GetValue<string>(name);

            if (!string.IsNullOrWhiteSpace(value))
                return (true, value);

            return (false, null);

        });
    }
}