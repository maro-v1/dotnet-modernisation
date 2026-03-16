# Azure Key Vault Setup Guide

This guide walks you through setting up Azure Key Vault for secure secrets management with your .NET 8 application.

## Table of Contents

- [What is Azure Key Vault?](#what-is-azure-key-vault)
- [Prerequisites](#prerequisites)
- [Step 1: Create a Key Vault](#step-1-create-a-key-vault)
- [Step 2: Store Secrets in Key Vault](#step-2-store-secrets-in-key-vault)
- [Step 3: Enable Managed Identity](#step-3-enable-managed-identity)
- [Step 4: Grant Access to Key Vault](#step-4-grant-access-to-key-vault)
- [Step 5: Configure Your Application](#step-5-configure-your-application)
- [Step 6: Verify the Setup](#step-6-verify-the-setup)
- [Troubleshooting](#troubleshooting)
- [Secret Naming Conventions](#secret-naming-conventions)
- [Rotating Secrets](#rotating-secrets)

## What is Azure Key Vault?

Azure Key Vault is a cloud service for securely storing and accessing secrets, keys, and certificates.

**Benefits:**
- ✅ Centralized secrets storage (not in source control or config files)
- ✅ Access via Managed Identity (no passwords needed)
- ✅ Audit logging (know who accessed what and when)
- ✅ Easy secret rotation without code changes
- ✅ Role-based access control (RBAC)
- ✅ Secret versioning and soft delete

**What to store in Key Vault:**
- Database passwords
- API keys
- Client secrets (Azure AD, OAuth)
- Connection strings with credentials
- SSH private keys
- Encryption keys
- Any sensitive data

## Prerequisites

- Azure subscription
- Azure CLI installed (`az --version` to check)
- Owner or Contributor role on the Azure subscription or resource group
- Your application deployed to Azure (App Service, VM, Container Apps, etc.) OR running locally with Azure CLI authenticated

## Step 1: Create a Key Vault

### Option A: Using Azure Portal

1. Go to [Azure Portal](https://portal.azure.com)
2. Click "Create a resource"
3. Search for "Key Vault" and click "Create"
4. Fill in the details:
   - **Resource Group**: Select existing or create new
   - **Key Vault Name**: Must be globally unique (e.g., `ukhsa-keyvault-prod`)
   - **Region**: Same region as your application
   - **Pricing Tier**: Standard (sufficient for most cases)
5. Go to "Access configuration" tab
   - **Permission model**: Select "Vault access policy" or "Azure role-based access control (RBAC)" (RBAC recommended)
6. Click "Review + Create" → "Create"

### Option B: Using Azure CLI

```bash
# Set variables
RESOURCE_GROUP="ukhsa-rg"
LOCATION="uksouth"
KEY_VAULT_NAME="ukhsa-keyvault-prod"  # Must be globally unique

# Create resource group (if not exists)
az group create --name $RESOURCE_GROUP --location $LOCATION

# Create Key Vault
az keyvault create \
  --name $KEY_VAULT_NAME \
  --resource-group $RESOURCE_GROUP \
  --location $LOCATION \
  --enable-rbac-authorization true  # Use RBAC (recommended)

# Get the Key Vault URI (you'll need this later)
az keyvault show --name $KEY_VAULT_NAME --query properties.vaultUri -o tsv
# Output: https://ukhsa-keyvault-prod.vault.azure.net/
```

**Save the Key Vault URI!** You'll need it to configure your application.

## Step 2: Store Secrets in Key Vault

### Secret Naming Convention

.NET configuration uses hierarchical keys with `:` (colon) separators:
```
AzureAd:ClientSecret
Sftp:Password
ExternalApi:ApiKey
```

In Key Vault, replace `:` with `--` (double dash):
```
AzureAd--ClientSecret
Sftp--Password
ExternalApi--ApiKey
```

The .NET Key Vault configuration provider automatically converts `--` to `:`.

### Add Secrets via Azure Portal

1. Go to your Key Vault in Azure Portal
2. Click "Secrets" in the left menu
3. Click "+ Generate/Import"
4. Fill in:
   - **Upload options**: Manual
   - **Name**: `AzureAd--ClientSecret` (note the double dash)
   - **Value**: Your actual client secret
   - **Content type**: (optional) e.g., "Azure AD Client Secret"
   - **Enabled**: Yes
5. Click "Create"
6. Repeat for all your secrets

### Add Secrets via Azure CLI

```bash
KEY_VAULT_NAME="ukhsa-keyvault-prod"

# Azure AD Client Secret
az keyvault secret set \
  --vault-name $KEY_VAULT_NAME \
  --name "AzureAd--ClientSecret" \
  --value "your-actual-client-secret-value"

# SFTP Password
az keyvault secret set \
  --vault-name $KEY_VAULT_NAME \
  --name "Sftp--Password" \
  --value "your-sftp-password"

# SFTP Private Key (multi-line)
az keyvault secret set \
  --vault-name $KEY_VAULT_NAME \
  --name "Sftp--PrivateKey" \
  --value @path/to/private_key.pem  # @ reads from file

# External API Key
az keyvault secret set \
  --vault-name $KEY_VAULT_NAME \
  --name "ExternalApi--ApiKey" \
  --value "your-api-key"

# Database connection string (if using SQL auth instead of Managed Identity)
# Note: Managed Identity is preferred - only use this if necessary
az keyvault secret set \
  --vault-name $KEY_VAULT_NAME \
  --name "Database--ConnectionString" \
  --value "Server=myserver.database.windows.net;Database=mydb;User Id=admin;Password=..."
```

### Verify Secrets Were Created

```bash
# List all secrets
az keyvault secret list --vault-name $KEY_VAULT_NAME --query "[].name" -o tsv

# Get a secret value (to verify)
az keyvault secret show --vault-name $KEY_VAULT_NAME --name "AzureAd--ClientSecret" --query value -o tsv
```

## Step 3: Enable Managed Identity

Your application needs an identity to authenticate to Key Vault. Enable Managed Identity on your Azure resource.

### For Azure App Service

**Via Azure Portal:**
1. Go to your App Service
2. Click "Identity" in the left menu
3. Under "System assigned" tab, toggle "Status" to "On"
4. Click "Save"
5. **Copy the Object (principal) ID** - you'll need this for granting access

**Via Azure CLI:**
```bash
APP_NAME="ukhsa-webapp"
RESOURCE_GROUP="ukhsa-rg"

# Enable Managed Identity
az webapp identity assign \
  --name $APP_NAME \
  --resource-group $RESOURCE_GROUP

# Get the Principal ID (save this!)
PRINCIPAL_ID=$(az webapp identity show \
  --name $APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --query principalId -o tsv)

echo "Principal ID: $PRINCIPAL_ID"
```

### For Azure Virtual Machine

```bash
VM_NAME="ukhsa-vm"
RESOURCE_GROUP="ukhsa-rg"

# Enable Managed Identity
az vm identity assign \
  --name $VM_NAME \
  --resource-group $RESOURCE_GROUP

# Get the Principal ID
PRINCIPAL_ID=$(az vm identity show \
  --name $VM_NAME \
  --resource-group $RESOURCE_GROUP \
  --query principalId -o tsv)

echo "Principal ID: $PRINCIPAL_ID"
```

### For Azure Container Apps

```bash
CONTAINER_APP_NAME="ukhsa-containerapp"
RESOURCE_GROUP="ukhsa-rg"

# Enable Managed Identity
az containerapp identity assign \
  --name $CONTAINER_APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --system-assigned

# Get the Principal ID
PRINCIPAL_ID=$(az containerapp identity show \
  --name $CONTAINER_APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --query principalId -o tsv)

echo "Principal ID: $PRINCIPAL_ID"
```

### For Local Development

For local development, use your own Azure credentials:

```bash
# Sign in to Azure CLI
az login

# Verify you're signed in
az account show
```

When running locally, `DefaultAzureCredential` will use your Azure CLI credentials automatically.

## Step 4: Grant Access to Key Vault

Grant your Managed Identity (or your user account for local dev) permission to read secrets from Key Vault.

### Option A: Using RBAC (Recommended)

If you created Key Vault with `--enable-rbac-authorization true`:

```bash
KEY_VAULT_NAME="ukhsa-keyvault-prod"
PRINCIPAL_ID="your-managed-identity-principal-id"  # From Step 3

# Get Key Vault resource ID
KEY_VAULT_ID=$(az keyvault show --name $KEY_VAULT_NAME --query id -o tsv)

# Grant "Key Vault Secrets User" role
az role assignment create \
  --assignee $PRINCIPAL_ID \
  --role "Key Vault Secrets User" \
  --scope $KEY_VAULT_ID

echo "Access granted!"
```

**For local development** (grant to your user account):
```bash
# Get your user object ID
MY_USER_ID=$(az ad signed-in-user show --query id -o tsv)

# Grant yourself access for local development
az role assignment create \
  --assignee $MY_USER_ID \
  --role "Key Vault Secrets User" \
  --scope $KEY_VAULT_ID
```

### Option B: Using Access Policies (Legacy)

If you created Key Vault with vault access policies:

```bash
KEY_VAULT_NAME="ukhsa-keyvault-prod"
PRINCIPAL_ID="your-managed-identity-principal-id"  # From Step 3

# Grant "Get" and "List" permissions for secrets
az keyvault set-policy \
  --name $KEY_VAULT_NAME \
  --object-id $PRINCIPAL_ID \
  --secret-permissions get list

echo "Access granted!"
```

**For local development:**
```bash
# Get your user object ID
MY_USER_ID=$(az ad signed-in-user show --query id -o tsv)

# Grant yourself access
az keyvault set-policy \
  --name $KEY_VAULT_NAME \
  --object-id $MY_USER_ID \
  --secret-permissions get list
```

### Verify Access

```bash
# Try reading a secret using the Managed Identity / user credentials
az keyvault secret show \
  --vault-name $KEY_VAULT_NAME \
  --name "AzureAd--ClientSecret" \
  --query value -o tsv
```

If this works, your access is configured correctly!

## Step 5: Configure Your Application

### Update appsettings.json

Add the Key Vault URI (this is NOT a secret - it's safe to commit):

```json
{
  "KeyVaultUri": "https://ukhsa-keyvault-prod.vault.azure.net/"
}
```

### OR Set as Environment Variable (Recommended)

In Azure App Service, set as an Application Setting:

**Via Azure Portal:**
1. Go to App Service → Configuration → Application settings
2. Click "+ New application setting"
3. Name: `KeyVaultUri`
4. Value: `https://ukhsa-keyvault-prod.vault.azure.net/`
5. Click "OK" → "Save"

**Via Azure CLI:**
```bash
az webapp config appsettings set \
  --name $APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --settings KeyVaultUri=https://ukhsa-keyvault-prod.vault.azure.net/
```

### Verify Program.cs Configuration

Your `Program.cs` should have this code (already included in ModernizedApp):

```csharp
// Program.cs
if (builder.Environment.IsProduction())
{
    var keyVaultUri = builder.Configuration["KeyVaultUri"];

    if (!string.IsNullOrEmpty(keyVaultUri))
    {
        builder.Configuration.AddAzureKeyVault(
            new Uri(keyVaultUri),
            new DefaultAzureCredential());
    }
}
```

This automatically loads all secrets from Key Vault and makes them available via `IConfiguration`.

## Step 6: Verify the Setup

### Test Locally

```bash
cd ModernizedApp

# Ensure you're signed in to Azure CLI
az login
az account show

# Run the application
dotnet run
```

Check the logs. You should see the application start without errors. If it crashes with "KeyVault" errors, check:
- Azure CLI is authenticated (`az login`)
- You have "Key Vault Secrets User" role on the Key Vault
- KeyVaultUri is set correctly

### Test in Azure

1. Deploy your application to Azure App Service
2. Go to App Service → Log stream (or use Application Insights)
3. Watch for startup logs
4. Application should start successfully and load secrets from Key Vault

### Test Secret Access

Add a test endpoint to verify secrets are loaded:

```csharp
// Controllers/TestController.cs
[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private readonly IConfiguration _config;

    public TestController(IConfiguration config)
    {
        _config = config;
    }

    [HttpGet("config-check")]
    public IActionResult CheckConfig()
    {
        // SECURITY: Only check if secrets are present, never return actual values!
        return Ok(new
        {
            AzureAdClientSecretPresent = !string.IsNullOrEmpty(_config["AzureAd:ClientSecret"]),
            SftpPasswordPresent = !string.IsNullOrEmpty(_config["Sftp:Password"]),
            ApiKeyPresent = !string.IsNullOrEmpty(_config["ExternalApi:ApiKey"])
        });
    }
}
```

Call the endpoint:
```bash
curl https://your-app.azurewebsites.net/api/test/config-check
```

Expected response:
```json
{
  "azureAdClientSecretPresent": true,
  "sftpPasswordPresent": true,
  "apiKeyPresent": true
}
```

## Troubleshooting

### Error: "Client address is not authorized and caller is not a trusted service"

**Cause:** Key Vault firewall is blocking access.

**Fix:**
1. Go to Key Vault → Networking
2. Under "Firewalls and virtual networks", select "Allow public access from specific virtual networks and IP addresses"
3. Add your App Service's outbound IP addresses OR
4. Select "Allow public access from all networks" (less secure)

### Error: "The user, group or application does not have secrets get permission"

**Cause:** Managed Identity doesn't have permission to read secrets.

**Fix:** Grant access using Step 4 above. Verify:
```bash
az role assignment list --assignee $PRINCIPAL_ID --all -o table
```

### Error: "Azure.Identity.CredentialUnavailableException"

**Cause:** Locally, Azure credentials not found.

**Fix:**
```bash
# Sign in to Azure CLI
az login

# Verify
az account show
```

### Secrets Not Loading

**Check these:**
1. Is `KeyVaultUri` set correctly?
   ```bash
   az webapp config appsettings list --name $APP_NAME --resource-group $RESOURCE_GROUP --query "[?name=='KeyVaultUri']"
   ```

2. Is Managed Identity enabled?
   ```bash
   az webapp identity show --name $APP_NAME --resource-group $RESOURCE_GROUP
   ```

3. Does Managed Identity have access?
   ```bash
   KEY_VAULT_ID=$(az keyvault show --name $KEY_VAULT_NAME --query id -o tsv)
   PRINCIPAL_ID=$(az webapp identity show --name $APP_NAME --resource-group $RESOURCE_GROUP --query principalId -o tsv)

   az role assignment list --assignee $PRINCIPAL_ID --scope $KEY_VAULT_ID -o table
   ```

4. Are secrets named correctly (using `--` not `:`)?
   ```bash
   az keyvault secret list --vault-name $KEY_VAULT_NAME --query "[].name" -o tsv
   ```

## Secret Naming Conventions

| Configuration Path | Key Vault Secret Name |
|--------------------|----------------------|
| `AzureAd:ClientSecret` | `AzureAd--ClientSecret` |
| `AzureAd:TenantId` | `AzureAd--TenantId` |
| `Sftp:Password` | `Sftp--Password` |
| `Sftp:PrivateKey` | `Sftp--PrivateKey` |
| `ExternalApi:ApiKey` | `ExternalApi--ApiKey` |
| `Database:ConnectionString` | `Database--ConnectionString` |

**Rule:** Replace `:` with `--` in secret names.

## Rotating Secrets

One of the biggest benefits of Key Vault: rotate secrets without code changes!

### How to Rotate a Secret

1. **Create a new version of the secret**
   ```bash
   az keyvault secret set \
     --vault-name $KEY_VAULT_NAME \
     --name "ExternalApi--ApiKey" \
     --value "new-api-key-value"
   ```

2. **Restart your application** (to pick up the new value)
   ```bash
   az webapp restart --name $APP_NAME --resource-group $RESOURCE_GROUP
   ```

3. **Verify the new secret is loaded** (use the test endpoint from Step 6)

**Note:** The application loads secrets at startup. To pick up changes without restarting, implement `IOptionsSnapshot<T>` or `IOptionsMonitor<T>` for hot-reload.

### Implementing Hot-Reload (Advanced)

For configuration that reloads without app restart:

```csharp
// Program.cs - enable configuration reload
builder.Configuration.AddAzureKeyVault(
    new Uri(keyVaultUri),
    new DefaultAzureCredential(),
    new AzureKeyVaultConfigurationOptions
    {
        ReloadInterval = TimeSpan.FromMinutes(5) // Check for changes every 5 minutes
    });

// Service using IOptionsMonitor for hot-reload
public class DataService
{
    private readonly IOptionsMonitor<ExternalApiOptions> _options;

    public DataService(IOptionsMonitor<ExternalApiOptions> options)
    {
        _options = options;
    }

    public void DoSomething()
    {
        var apiKey = _options.CurrentValue.ApiKey;  // Always gets latest value
    }
}
```

## Next Steps

- ✅ Key Vault created and configured
- ✅ Secrets stored in Key Vault
- ✅ Managed Identity enabled and granted access
- ✅ Application configured to load secrets

**Now:**
1. Remove any secrets from appsettings.json or User Secrets (if in production)
2. Add `.gitignore` rules to prevent accidental secret commits
3. Implement secret rotation procedures
4. Set up monitoring and alerts for Key Vault access
5. Review `../MigrationPlaybooks/15-Secrets-Rotation-Procedures.md` for ongoing management

## Additional Resources

- [Azure Key Vault Documentation](https://learn.microsoft.com/azure/key-vault/)
- [Managed Identity Documentation](https://learn.microsoft.com/azure/active-directory/managed-identities-azure-resources/)
- [ASP.NET Core Key Vault Configuration Provider](https://learn.microsoft.com/aspnet/core/security/key-vault-configuration)
- [DefaultAzureCredential Documentation](https://learn.microsoft.com/dotnet/api/azure.identity.defaultazurecredential)
