# Troubleshooting: Common Issues and Solutions

## Configuration Issues

### Issue: "Configuration value not found"

**Symptoms:**
- App crashes on startup
- NullReferenceException
- "Required configuration missing"

**Solutions:**
1. Check User Secrets (local):
   ```bash
   dotnet user-secrets list
   ```

2. Check Key Vault (production):
   ```bash
   az keyvault secret show --vault-name vault-name --name "Section--Key"
   ```

3. Verify configuration section name matches:
   ```csharp
   // Program.cs
   builder.Services.Configure<ApiOptions>(
       builder.Configuration.GetSection("ExternalApi"));  // Must match appsettings.json
   ```

4. Check secret naming convention (`:` → `--`):
   - Config: `ExternalApi:ApiKey`
   - Key Vault: `ExternalApi--ApiKey`

---

### Issue: "Key Vault access denied"

**Symptoms:**
- "Permission denied"
- "Client address is not authorized"
- "403 Forbidden"

**Solutions:**
1. Check Managed Identity is enabled:
   ```bash
   az webapp identity show --name app-name --resource-group rg-name
   ```

2. Verify role assignment:
   ```bash
   PRINCIPAL_ID=$(az webapp identity show --name app-name --resource-group rg-name --query principalId -o tsv)
   KEY_VAULT_ID=$(az keyvault show --name vault-name --query id -o tsv)

   # List assignments
   az role assignment list --assignee $PRINCIPAL_ID --scope $KEY_VAULT_ID

   # If missing, grant access
   az role assignment create --assignee $PRINCIPAL_ID --role "Key Vault Secrets User" --scope $KEY_VAULT_ID
   ```

3. Check Key Vault firewall:
   - Azure Portal → Key Vault → Networking
   - Allow "Azure services" or add App Service's IP

---

## Database Issues

### Issue: "Login failed for user"

**Symptoms:**
- Cannot connect to database
- "Login failed for user '<token-identified principal>'"
- SQL authentication errors

**Solutions:**
1. Verify Managed Identity user exists:
   ```sql
   SELECT name, type_desc, authentication_type_desc
   FROM sys.database_principals
   WHERE name = 'your-app-service-name';
   ```

2. Create user if missing:
   ```sql
   CREATE USER [your-app-service-name] FROM EXTERNAL PROVIDER;
   ALTER ROLE db_datareader ADD MEMBER [your-app-service-name];
   ALTER ROLE db_datawriter ADD MEMBER [your-app-service-name];
   ```

3. Verify connection string:
   ```json
   "ConnectionString": "Server=server.database.windows.net;Database=mydb;Authentication=Active Directory Default;Encrypt=True;"
   ```

4. Check SQL Server firewall:
   ```bash
   az sql server firewall-rule create --name AllowAzure --server server-name --resource-group rg-name --start-ip-address 0.0.0.0 --end-ip-address 0.0.0.0
   ```

---

### Issue: "Cannot open server... Client with IP not allowed"

**Symptoms:**
- Firewall error
- IP address rejected

**Solutions:**
```bash
# Get your public IP
MY_IP=$(curl -s https://api.ipify.org)

# Add firewall rule
az sql server firewall-rule create \
  --name MyIP \
  --server server-name \
  --resource-group rg-name \
  --start-ip-address $MY_IP \
  --end-ip-address $MY_IP
```

---

## Dependency Injection Issues

### Issue: "Unable to resolve service for type"

**Symptoms:**
- InvalidOperationException on startup
- "Unable to resolve service for type 'IDataService'"

**Solutions:**
1. Register service in Program.cs:
   ```csharp
   builder.Services.AddScoped<IDataService, DataService>();
   ```

2. Check service lifetime:
   - Scoped: per HTTP request
   - Transient: every injection
   - Singleton: app lifetime

3. Verify constructor parameters are registered:
   ```csharp
   // If DataService needs ILogger and IOptions<T>, both must be registered
   public DataService(ILogger<DataService> logger, IOptions<DatabaseOptions> options) { }
   ```

---

### Issue: "A circular dependency was detected"

**Symptoms:**
- Services reference each other
- Infinite loop on startup

**Solutions:**
- Refactor to remove circular reference
- Extract shared logic into a third service
- Use factory pattern or lazy initialization

---

## Authentication Issues

### Issue: "AADSTS50011: Reply URL mismatch"

**Symptoms:**
- Azure AD redirect fails
- Invalid redirect URI

**Solutions:**
1. Update App Registration redirect URIs:
   - Azure Portal → Azure AD → App Registrations → Your App → Authentication
   - Add: `https://your-app.azurewebsites.net/signin-oidc`
   - Add: `https://localhost:5001/signin-oidc` (for local dev)

2. Verify callback path in appsettings.json:
   ```json
   "AzureAd": {
     "CallbackPath": "/signin-oidc"
   }
   ```

---

### Issue: "IDX20803: Unable to obtain configuration"

**Symptoms:**
- Azure AD configuration load fails
- Metadata endpoint unreachable

**Solutions:**
1. Check TenantId and ClientId:
   ```json
   "AzureAd": {
     "TenantId": "correct-tenant-id",
     "ClientId": "correct-client-id"
   }
   ```

2. Verify internet connectivity (can reach login.microsoftonline.com)

3. Check for typos in configuration

---

## Build & Runtime Issues

### Issue: ".NET SDK not found"

**Symptoms:**
- `dotnet: command not found`
- SDK version mismatch

**Solutions:**
```bash
# Check .NET version
dotnet --version

# Install .NET 8 SDK
# Download from: https://dot.net/download

# Verify PATH includes .NET
echo $PATH | grep dotnet

# Restart terminal after installation
```

---

### Issue: "NuGet package restore failed"

**Symptoms:**
- NU1101 errors
- Package not found

**Solutions:**
```bash
# Clear NuGet cache
dotnet nuget locals all --clear

# Restore
dotnet restore

# Check NuGet.org is accessible
curl https://api.nuget.org/v3/index.json
```

---

### Issue: "Port already in use"

**Symptoms:**
- "Failed to bind to address"
- Port 5001 occupied

**Solutions:**
```bash
# Find process using port (macOS/Linux)
lsof -i :5001

# Find process using port (Windows)
netstat -ano | findstr :5001

# Kill process or use different port
dotnet run --urls "https://localhost:7001"
```

---

## Azure Deployment Issues

### Issue: "Deployment failed"

**Symptoms:**
- ZIP deploy fails
- App doesn't start after deployment

**Solutions:**
1. Check deployment logs:
   ```bash
   az webapp log tail --name app-name --resource-group rg-name
   ```

2. Verify runtime is .NET 8:
   ```bash
   az webapp config show --name app-name --resource-group rg-name --query linuxFxVersion
   # Should show: DOTNET|8.0
   ```

3. Check app settings are configured:
   ```bash
   az webapp config appsettings list --name app-name --resource-group rg-name
   ```

---

### Issue: "Application doesn't start in Azure"

**Symptoms:**
- 500 Internal Server Error
- Application Insights shows no telemetry

**Solutions:**
1. Enable detailed errors:
   ```csharp
   // Program.cs - temporarily add
   app.UseDeveloperExceptionPage();
   ```

2. Check startup logs:
   ```bash
   az webapp log tail --name app-name --resource-group rg-name
   ```

3. Verify environment variables:
   ```bash
   az webapp config appsettings list --name app-name --resource-group rg-name --query "[?name=='ASPNETCORE_ENVIRONMENT']"
   ```

---

## Local Development Issues

### Issue: "User Secrets not loading"

**Symptoms:**
- Secrets not found locally
- Configuration missing in development

**Solutions:**
1. Verify User Secrets initialized:
   ```bash
   cat YourApp.csproj | grep UserSecretsId
   ```

2. Check secrets file exists:
   - Windows: `%APPDATA%\Microsoft\UserSecrets\<id>\secrets.json`
   - Mac/Linux: `~/.microsoft/usersecrets/<id>/secrets.json`

3. Reinitialize if needed:
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "Test" "value"
   dotnet user-secrets list
   ```

---

### Issue: "Azure CLI not authenticated"

**Symptoms:**
- `DefaultAzureCredential` fails locally
- "No valid credentials found"

**Solutions:**
```bash
# Login
az login

# Verify
az account show

# If using multiple accounts, set correct subscription
az account set --subscription "subscription-name"
```

---

## General Troubleshooting Steps

1. **Check logs first:**
   ```bash
   # Local
   dotnet run

   # Azure
   az webapp log tail --name app-name --resource-group rg-name
   ```

2. **Verify configuration:**
   - User Secrets (local)
   - Key Vault secrets (production)
   - App Settings (Azure)

3. **Test connectivity:**
   - Key Vault accessible?
   - Database reachable?
   - External APIs responding?

4. **Check permissions:**
   - Managed Identity enabled?
   - Role assignments correct?
   - Firewall rules configured?

5. **Review recent changes:**
   - What changed before the error?
   - Can you revert and test?

---

## Getting Help

If none of these solutions work:
1. Review the specific playbook related to the failing component
2. Check Microsoft Learn documentation
3. Search Stack Overflow with specific error message
4. Check Azure Status page (azure.status.microsoft)
5. Contact UKHSA Modernization Team

---

## Useful Diagnostic Commands

```bash
# .NET environment info
dotnet --info

# Azure CLI version
az --version

# Check Azure login
az account show

# Test Key Vault access
az keyvault secret show --vault-name vault-name --name test-secret

# Check Managed Identity
az webapp identity show --name app-name --resource-group rg-name

# View role assignments
PRINCIPAL_ID=$(az webapp identity show --name app-name --resource-group rg-name --query principalId -o tsv)
az role assignment list --assignee $PRINCIPAL_ID --all -o table

# App Service diagnostics
az webapp show --name app-name --resource-group rg-name

# Database connection test (from Azure)
az sql db show-connection-string --name db-name --server server-name --client ado.net
```
