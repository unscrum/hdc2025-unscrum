#Requires -Version 7.2
<#
.SYNOPSIS
    Creates or updates secrets in Azure Key Vault using User Managed Identity and 
    enforces setting expiration
    
.DESCRIPTION
    This script manages secrets in Azure Key Vault through Azure Automation
    using a User Managed Identity for authentication. It can create new secrets
    or update existing ones with proper error handling and logging.
    
.PARAMETER KeyVaultType
    The type of the Azure Key Vault - Deploy or Build
    
.PARAMETER SecretName
    The name of the secret to create or update
    
.PARAMETER SecretValue
    The value of the secret (will be converted to SecureString)
    
.PARAMETER ExpiresInDays
    How many days until expiration.
    
.PARAMETER ContentType
    Optional content type description for the secret
    
    #>

[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateSet("deploy", "build")]
    [string]$KeyVaultType,
    
    [Parameter(Mandatory = $true)]
    [string]$SecretName,
    
    [Parameter(Mandatory = $true)]
    [string]$SecretValue,
    
    [Parameter(Mandatory = $true)]
    [int]$ExpiresInDays,
    
    [Parameter(Mandatory = $false)]
    [string]$ContentType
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

# Function to create or update secret
function Set-KeyVaultSecret {
    param(
        [string]$VaultName,
        [string]$Name,
        [string]$Value,
        [int]$ExpiresInDays,
        [string]$Type,
        [hashtable]$SecretTags
    )
    
    try {
        Write-Log "Processing secret: $Name in vault: $VaultName"
        
        # Convert string to SecureString
        $secureValue = ConvertTo-SecureString -String $Value -AsPlainText -Force
        
        # Build parameters for Set-AzKeyVaultSecret
        $secretParams = @{
            VaultName = $VaultName
            Name = $Name
            SecretValue = $secureValue
        }
        $secretParams.Expires = (Get-Date -AsUTC).AddDays($ExpiresInDays)
        
        # Add optional parameters if provided
        if ($Type) {
            $secretParams.ContentType = $Type
            Write-Log "Setting content type: $Type"
        }
        
        if ($SecretTags -and $SecretTags.Count -gt 0) {
            $secretParams.Tag = $SecretTags
            Write-Log "Setting tags: $($SecretTags | ConvertTo-Json -Compress)"
        }
        
        # Check if secret already exists
        $existingSecret = Get-AzKeyVaultSecret -VaultName $VaultName -Name $Name -ErrorAction SilentlyContinue
        
        if ($existingSecret) {
            Write-Log "Secret '$Name' already exists. Updating..."
            $action = "Updated"
        }
        else {
            Write-Log "Secret '$Name' does not exist. Creating..."
            $action = "Created"
        }
        
        # Create or update the secret
        $result = Set-AzKeyVaultSecret @secretParams
        
        Write-Log "$action secret '$Name' successfully" -Level "SUCCESS"
        Write-Log "Secret ID: $($result.Id)"
        Write-Log "Secret Version: $($result.Version)"
        
        return @{
            Success = $true
            Action = $action
            SecretId = $result.Id
            Version = $result.Version
        }
    }
    catch {
        Write-Log "Failed to set secret '$Name': $($_.Exception.Message)" -Level "ERROR"
        return @{
            Success = $false
            Error = $_.Exception.Message
        }
    }
}

# Main execution block
try {
    $kt = $KeyVaultType.toLower()
    $KeyVaultName = "kvs-$kt-your-hdc-2025"
    Write-Log "Starting Key Vault secret management script"
    Write-Log "Target Key Vault: $KeyVaultName"
    Write-Log "Secret Name: $SecretName"
    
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
    
    # Create or update the secret
    $result = Set-KeyVaultSecret -VaultName $KeyVaultName -Name $SecretName -Value $SecretValue -ExpiresInDays $ExpiresInDays -Type $ContentType
    
    if ($result.Success) {
        Write-Log "Script completed successfully" -Level "SUCCESS"
        Write-Output @{
            Status = "Success"
            Action = $result.Action
            SecretName = $SecretName
            SecretId = $result.SecretId
            Version = $result.Version
            KeyVault = $KeyVaultName
        }
    }
    else {
        throw "Secret operation failed: $($result.Error)"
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
