#Requires -Version 7.2
<#
.SYNOPSIS
   Cleans up old versions of secrets in key-vaults
    
.DESCRIPTION
    This script manages secrets in Azure Key Vault through Azure Automation
    using a User Managed Identity for authentication. It can create new secrets
    or update existing ones with proper error handling and logging.
    
.PARAMETER KeyVaultName
    The name of the Azure Key Vault
#>

[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$KeyVaultName
)
# Function to write structured logs
function Write-Log {
    param(
        [string]$Message,
        [string]$Level = "INFO"
    )
    $timestamp = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
    Write-Output "[$timestamp] [$Level] $Message"
}

# Function to connect using User Managed Identity
function Connect-WithUserManagedIdentity {
    
    try {
        Write-Log "Connecting to Azure using User Managed Identity..."
        
        # Connect using User Managed Identity
        $connectParams = @{
            Identity = $true
            AccountId = "de9dc514-4ca1-4bbc-b0e9-76403b88ee79"
        }
        
        Connect-AzAccount @connectParams
        Write-Log "Successfully connected to Azure with User Managed Identity"
        return $true
    }
    catch {
        Write-Log "Failed to connect to Azure: $($_.Exception.Message)" -Level "ERROR"
        return $false
    }
}

# Function to test Key Vault access
function Test-KeyVaultAccess {
    param(
        [string]$VaultName
    )
    
    try {
        Write-Log "Testing access to Key Vault: $VaultName"
        $vault = Get-AzKeyVault -VaultName $VaultName -ErrorAction Stop
        Write-Log "Successfully accessed Key Vault: $($vault.VaultName)"
        return $true
    }
    catch {
        Write-Log "Failed to access Key Vault '$VaultName': $($_.Exception.Message)" -Level "ERROR"
        return $false
    }
}

# Main execution block
try {
    Write-Log "Starting Key Vault secret cleanup script"
    Write-Log "Target Key Vault: $KeyVaultName"
    
    # Import required modules
    Write-Log "Importing required Azure modules..."
    Import-Module Az.Accounts -Force
    Import-Module Az.KeyVault -Force
    
    # Connect to Azure using User Managed Identity
    if (-not (Connect-WithUserManagedIdentity)) {
        throw "Failed to authenticate with Azure"
    }
    
    # Test Key Vault access
    if (-not (Test-KeyVaultAccess -VaultName $KeyVaultName)) {
        throw "Cannot access the specified Key Vault"
    }
        
    $secrets = Get-AzKeyVaultSecret -VaultName $KeyVaultName
    
    foreach ($secret in $secrets) {
        $secretVersions = Get-AzKeyVaultSecret -VaultName $KeyVaultName -Name $secret.Name -IncludeVersions | Sort-Object Created -Descending
    
        # Keep the latest X versions (e.g., 2) and remove older ones
        if ($secretVersions.Count -gt 2) {
            $versionsToDelete = $secretVersions | Select-Object -Skip 2
            foreach ($version in $versionsToDelete) {
                Update-AzKeyVaultSecret -VaultName $KeyVaultName -Name $secret.Name -Version $version.version -Enable $false
                Write-Log "Disabled old secret version: $($version.Name) - $($version.Version)"
            }
        }
    }
}
catch {
    Write-Log "Script execution failed: $($_.Exception.Message)" -Level "ERROR"
    Write-Error $_.Exception.Message
    exit 1
}
finally {
    # Cleanup - disconnect from Azure
    try {
        Disconnect-AzAccount -ErrorAction SilentlyContinue
        Write-Log "Disconnected from Azure"
    }
    catch {
        # Ignore disconnect errors
    }
}
