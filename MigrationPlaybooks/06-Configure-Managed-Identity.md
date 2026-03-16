# Playbook 06: Configure Managed Identity

## Objective

Enable Managed Identity for your application to access Azure resources (Key Vault, SQL Database, Storage) without passwords.

## Prerequisites

- ✅ Completed Playbook 05 (Key Vault created)
- ✅ Azure CLI authenticated
- ✅ Application deployed to Azure OR using local dev with Azure CLI

## Estimated Time

30-45 minutes

## Why Managed Identity?

**Legacy approach:** Store credentials in config
```xml
<add key="KeyVaultPassword" value="password123" />
```
**Problem:** Password in code = security risk!

**Modern approach:** Managed Identity
```
No password needed! Azure handles authentication automatically.
```
**Benefits:** Zero credentials, automatic rotation, full audit logging.

## Steps

### Step 1: Understand Managed Identity Types

**System-Assigned Identity:**
- Tied to the Azure resource (App Service, VM, etc.)
- Deleted when resource is deleted
- **Use this for most applications**

**User-Assigned Identity:**
- Standalone Azure resource
- Can be shared across multiple resources
- Use for advanced scenarios

**This playbook uses System-Assigned (simpler).**

### Step 2: Enable Managed Identity (Azure App Service)

**For local development, skip to Step 6.**

**Via Azure CLI:**
```bash
APP_NAME="your-app-service-name"
RESOURCE_GROUP="ukhsa-modernization-rg"

# Enable system-assigned managed identity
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

**Via Azure Portal:**
1. Go to your App Service
2. Click "Identity" → "System assigned"
3. Toggle "Status" to "On"
4. Click "Save"
5. Copy the "Object (principal) ID"

### Step 3: Grant Managed Identity Access to Key Vault

```bash
KEY_VAULT_NAME="your-key-vault-name"
PRINCIPAL_ID="your-principal-id-from-step-2"

# Get Key Vault resource ID
KEY_VAULT_ID=$(az keyvault show --name $KEY_VAULT_NAME --query id -o tsv)

# Grant "Key Vault Secrets User" role
az role assignment create \
  --assignee $PRINCIPAL_ID \
  --role "Key Vault Secrets User" \
  --scope $KEY_VAULT_ID

echo "Managed Identity granted access to Key Vault!"
```

### Step 4: Grant Managed Identity Access to SQL Database

**Enable Azure AD authentication on SQL Server:**
```bash
SQL_SERVER_NAME="your-sql-server"
RESOURCE_GROUP="ukhsa-modernization-rg"

# Set Azure AD admin (yourself for setup)
az sql server ad-admin create \
  --resource-group $RESOURCE_GROUP \
  --server-name $SQL_SERVER_NAME \
  --display-name "Your Name" \
  --object-id $MY_USER_ID
```

**Grant database access to Managed Identity:**
```sql
-- Connect to your database using Azure AD authentication
-- Run these SQL commands:

-- Create user for Managed Identity
CREATE USER [your-app-service-name] FROM EXTERNAL PROVIDER;

-- Grant permissions
ALTER ROLE db_datareader ADD MEMBER [your-app-service-name];
ALTER ROLE db_datawriter ADD MEMBER [your-app-service-name];
ALTER ROLE db_ddladmin ADD MEMBER [your-app-service-name]; -- if needed for migrations

-- Verify
SELECT name, type_desc, authentication_type_desc FROM sys.database_principals WHERE name = 'your-app-service-name';
```

### Step 5: Update Connection String (No Password!)

**Update appsettings.json:**
```json
{
  "Database": {
    "ConnectionString": "Server=your-server.database.windows.net;Database=your-db;Authentication=Active Directory Default;Encrypt=True;"
  }
}
```

**Notice:** NO `User Id` or `Password`! Authentication handled by Managed Identity.

### Step 6: Configure DefaultAzureCredential for Local Development

For local development, `DefaultAzureCredential` tries these in order:
1. Environment variables (service principal)
2. Managed Identity (in Azure)
3. Visual Studio credentials
4. Azure CLI credentials ← **We'll use this**

**Setup:**
```bash
# Ensure Azure CLI is authenticated
az login
az account show

# Grant yourself database access (same SQL commands as Step 4)
# Use your email/UPN instead of app service name
```

**Your Program.cs already has this:**
```csharp
builder.Configuration.AddAzureKeyVault(
    new Uri(keyVaultUri),
    new DefaultAzureCredential());  // Works locally AND in Azure!
```

**Magic:** Same code, works everywhere:
- Locally: Uses your Azure CLI credentials
- In Azure: Uses Managed Identity

## Verification

### Test Key Vault Access

**Locally:**
```bash
cd YourApp
dotnet run

# Check logs for successful Key Vault connection
# Should see: "Configuration loaded from Key Vault"
```

**In Azure (after deployment):**
```bash
# View logs
az webapp log tail --name $APP_NAME --resource-group $RESOURCE_GROUP

# Should see no authentication errors
```

### Test Database Access

```bash
# Run a database query through your app
# Should connect without prompting for password
```

### Verify Permissions

```bash
# List role assignments for your Managed Identity
az role assignment list --assignee $PRINCIPAL_ID --all -o table

# Should show:
# - Key Vault Secrets User on Key Vault
```

**Checklist:**
✅ Managed Identity enabled on App Service
✅ Managed Identity has Key Vault Secrets User role
✅ Managed Identity has database access (verified with SQL query)
✅ Connection string uses "Authentication=Active Directory Default"
✅ Application connects to Key Vault without errors
✅ Application connects to database without errors
✅ Local development works with Azure CLI credentials

## Common Issues

**Issue:** "Permission denied" when accessing Key Vault

**Solution:**
```bash
# Check role assignments
az role assignment list --assignee $PRINCIPAL_ID --scope $KEY_VAULT_ID

# If missing, grant access again
az role assignment create \
  --assignee $PRINCIPAL_ID \
  --role "Key Vault Secrets User" \
  --scope $KEY_VAULT_ID
```

**Issue:** Database connection fails with "Login failed for user '<token-identified principal>'"

**Solution:**
- Verify SQL Server has Azure AD authentication enabled
- Check Managed Identity user exists in database (run SQL query from Step 4)
- Ensure firewall allows Azure services: `az sql server firewall-rule create --name AllowAzure --server $SQL_SERVER_NAME --resource-group $RESOURCE_GROUP --start-ip-address 0.0.0.0 --end-ip-address 0.0.0.0`

**Issue:** Works in Azure but fails locally

**Solution:**
- Ensure `az login` is authenticated: `az account show`
- Grant your user account database access (same as Managed Identity)
- Check you have Key Vault Secrets User role on Key Vault

## For Presenters

**Key Points:**
- "Managed Identity eliminates ALL passwords for Azure resources"
- "Same code works locally (your credentials) and in Azure (Managed Identity)"
- "Microsoft handles credential rotation - zero maintenance"
- "Full audit trail - know exactly who accessed what and when"

**Demo Flow:**
1. Show connection string - point out "Authentication=Active Directory Default" (no password)
2. Show Program.cs - DefaultAzureCredential (one line handles everything)
3. Run app locally - show it connects successfully
4. Explain: "Azure knows it's me locally, and knows it's the app service in production"

## Next Steps

**Next:** Proceed to **Playbook 07: Migrate Connection Strings** to update all database connections to use Managed Identity.

**What changed:**
- ❌ BEFORE: Passwords in connection strings
- ✅ AFTER: Passwordless authentication via Managed Identity
