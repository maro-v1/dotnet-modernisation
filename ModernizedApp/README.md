# ModernizedApp - .NET 8 Best Practices Demonstration

This application demonstrates modern .NET patterns and best practices for building cloud-native applications. It serves as a reference implementation showing **how applications should be built in 2026**.

## Overview

ModernizedApp is the modernized version of the legacy .NET Framework 4.8 application in `LegacyMvcApp/`. It demonstrates:

- ✅ **Secure configuration management** (Azure Key Vault + Managed Identity)
- ✅ **Built-in dependency injection** (no third-party frameworks needed)
- ✅ **Strongly-typed configuration** (Options pattern)
- ✅ **Modern hosting model** (minimal APIs and Program.cs)
- ✅ **Environment-based configuration** (Development, Staging, Production)
- ✅ **Passwordless authentication** (Managed Identity for Azure resources)
- ✅ **Structured logging** (ILogger with proper log levels)
- ✅ **Resilient HTTP calls** (Polly retry policies)

## Table of Contents

- [What's Different from Legacy?](#whats-different-from-legacy)
- [Modern Patterns Explained](#modern-patterns-explained)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Security Best Practices](#security-best-practices)
- [Deployment](#deployment)
- [Further Reading](#further-reading)

## What's Different from Legacy?

### Configuration Management

**Legacy (.NET Framework 4.8):**
```csharp
// Web.config with secrets committed to source control ❌
<appSettings>
  <add key="DatabasePassword" value="MyPassword123!" />
</appSettings>

// Accessed via static ConfigurationManager ❌
var password = ConfigurationManager.AppSettings["DatabasePassword"];
```

**Modern (.NET 8):**
```csharp
// appsettings.json with NO secrets ✅
{
  "Database": {
    "ConnectionString": "Server=...;Authentication=Active Directory Default;"
    // No password - uses Managed Identity!
  }
}

// Accessed via injected IOptions<T> ✅
public class DataService
{
    private readonly IOptions<DatabaseOptions> _options;

    public DataService(IOptions<DatabaseOptions> options)
    {
        _options = options; // Injected by DI container
    }
}
```

### Dependency Injection

**Legacy (.NET Framework 4.8):**
```csharp
// Manual instantiation everywhere ❌
public class HomeController : Controller
{
    public ActionResult Index()
    {
        var service = new DataService(); // Hard to test, tightly coupled
        var data = service.GetData();
        return View(data);
    }
}
```

**Modern (.NET 8):**
```csharp
// Constructor injection ✅
public class HomeController : Controller
{
    private readonly IDataService _service;

    public HomeController(IDataService service)
    {
        _service = service; // Injected by DI container
    }

    public async Task<IActionResult> Index()
    {
        var data = await _service.GetDataAsync();
        return View(data);
    }
}
```

### Secrets Management

**Legacy (.NET Framework 4.8):**
```xml
<!-- Web.config - committed to source control! ❌ -->
<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Server=...;User Id=admin;Password=MyPassword123!" />
</connectionStrings>
```

**Modern (.NET 8):**
```csharp
// Program.cs - loads secrets from Key Vault ✅
if (builder.Environment.IsProduction())
{
    builder.Configuration.AddAzureKeyVault(
        new Uri(keyVaultUri),
        new DefaultAzureCredential()); // Uses Managed Identity!
}

// Connection string uses Managed Identity (no password) ✅
"Server=myserver.database.windows.net;Authentication=Active Directory Default;"
```

## Modern Patterns Explained

### 1. Options Pattern (Strongly-Typed Configuration)

Instead of accessing configuration via string keys, create strongly-typed classes:

```csharp
// Define configuration class
public class DatabaseOptions
{
    [Required]
    public string ConnectionString { get; set; }

    [Range(0, 10)]
    public int MaxRetryCount { get; set; } = 3;
}

// Register in Program.cs
builder.Services.Configure<DatabaseOptions>(
    builder.Configuration.GetSection("Database"));

// Inject where needed
public class DataService
{
    private readonly IOptions<DatabaseOptions> _options;

    public DataService(IOptions<DatabaseOptions> options)
    {
        _options = options;
    }

    public void DoSomething()
    {
        var connectionString = _options.Value.ConnectionString;
    }
}
```

**Benefits:**
- ✅ Type safety (compile-time checking)
- ✅ IntelliSense support
- ✅ Validation at startup (app won't run with invalid config)
- ✅ Easy to test (can inject mock options)
- ✅ Clear documentation (class shows what's required)

### 2. Dependency Injection

.NET 8 has built-in dependency injection. No need for Ninject, Autofac, or other third-party libraries.

```csharp
// Program.cs - register services
builder.Services.AddScoped<IDataService, DataService>();
builder.Services.AddHttpClient<IExternalApiService, ExternalApiService>();

// Services/DataService.cs - consume via constructor
public class DataService : IDataService
{
    private readonly ILogger<DataService> _logger;
    private readonly IOptions<DatabaseOptions> _options;

    public DataService(
        ILogger<DataService> logger,
        IOptions<DatabaseOptions> options)
    {
        _logger = logger;
        _options = options;
    }
}
```

**Service Lifetimes:**
- **Singleton**: One instance for application lifetime (e.g., configuration)
- **Scoped**: One instance per HTTP request (e.g., database contexts)
- **Transient**: New instance every time (e.g., lightweight services)

### 3. Azure Key Vault Integration

Store secrets in Azure Key Vault, access them via Managed Identity (no passwords!).

```csharp
// Program.cs - automatically loads secrets from Key Vault
if (builder.Environment.IsProduction())
{
    var keyVaultUri = builder.Configuration["KeyVaultUri"];
    builder.Configuration.AddAzureKeyVault(
        new Uri(keyVaultUri),
        new DefaultAzureCredential());
}
```

**How it works:**
1. Enable Managed Identity on Azure App Service or VM
2. Grant the identity access to Key Vault (Get Secrets permission)
3. Store secrets in Key Vault (e.g., `AzureAd--ClientSecret`, `Sftp--Password`)
4. Application automatically retrieves secrets at startup
5. Secrets are available via `IConfiguration` or `IOptions<T>`

**Key Vault Secret Naming:**
- Use `--` (double dash) to represent `:` (colon) in hierarchical keys
- Example: `AzureAd:ClientSecret` → Key Vault secret named `AzureAd--ClientSecret`

### 4. Managed Identity for Azure Resources

Eliminate passwords for Azure services (SQL Database, Storage, Key Vault, etc.).

```csharp
// Database connection with Managed Identity (no password!)
"Server=myserver.database.windows.net;Database=mydb;Authentication=Active Directory Default;"

// DefaultAzureCredential tries authentication methods in order:
// 1. Environment variables (for local testing with service principals)
// 2. Managed Identity (for Azure App Service, VMs, Container Apps)
// 3. Visual Studio credentials (for local development)
// 4. Azure CLI credentials (for local development)

var credential = new DefaultAzureCredential();

// Use with Azure SDK clients
var blobClient = new BlobServiceClient(storageUri, credential);
var secretClient = new SecretClient(keyVaultUri, credential);
```

### 5. Environment-Based Configuration

Different settings for Development, Staging, Production without code changes.

```
appsettings.json                   # Base configuration (all environments)
appsettings.Development.json       # Development overrides
appsettings.Staging.json           # Staging overrides
appsettings.Production.json        # Production overrides
```

**Configuration loading order** (later sources override earlier):
1. appsettings.json
2. appsettings.{Environment}.json
3. User Secrets (Development only)
4. Environment Variables
5. Azure Key Vault (Production)

**Setting the environment:**
- Locally: `ASPNETCORE_ENVIRONMENT=Development` in launchSettings.json
- Azure App Service: Set `ASPNETCORE_ENVIRONMENT` in Configuration → Application settings

### 6. Structured Logging

Use `ILogger<T>` instead of `Console.WriteLine` or `Debug.WriteLine`.

```csharp
// Inject ILogger
public class DataService
{
    private readonly ILogger<DataService> _logger;

    public DataService(ILogger<DataService> logger)
    {
        _logger = logger;
    }

    public async Task ProcessDataAsync(int recordId)
    {
        _logger.LogInformation("Processing record {RecordId}", recordId);

        try
        {
            // Do work
            _logger.LogDebug("Record {RecordId} processed successfully", recordId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing record {RecordId}", recordId);
            throw;
        }
    }
}
```

**Benefits:**
- ✅ Structured logging (properties, not string concatenation)
- ✅ Log levels (Debug, Information, Warning, Error, Critical)
- ✅ Easy to integrate with Application Insights, Seq, etc.
- ✅ Proper exception logging

## Project Structure

```
ModernizedApp/
├── Program.cs                      # Application entry point (replaces Global.asax)
├── appsettings.json                # Base configuration (NO SECRETS)
├── appsettings.Development.json    # Development-specific settings
├── ModernizedApp.csproj            # .NET 8 project file
├── ModernizedApp.sln               # Solution file
│
├── Models/
│   ├── Patient.cs                  # Domain model (same as legacy)
│   └── Configuration/              # Strongly-typed configuration classes
│       ├── AzureAdOptions.cs       # Azure AD settings
│       ├── SftpOptions.cs          # SFTP connection settings
│       ├── DatabaseOptions.cs      # Database settings
│       └── ExternalApiOptions.cs   # External API settings
│
├── Services/
│   ├── IDataService.cs             # Service interface
│   └── DataService.cs              # Service implementation with DI
│
├── Controllers/
│   ├── HomeController.cs           # Home page controller
│   └── DataController.cs           # Configuration examples controller
│
├── Views/
│   ├── _ViewStart.cshtml
│   ├── Shared/
│   │   └── _Layout.cshtml          # Site layout
│   └── Home/
│       └── Index.cshtml            # Home page with explanations
│
├── Configuration/
│   └── KeyVaultSetup.md            # Guide for setting up Key Vault
│
└── README.md                       # This file
```

## Getting Started

### Prerequisites

- .NET 8 SDK (https://dot.net)
- Visual Studio 2022 or VS Code
- Azure subscription (for Key Vault and Managed Identity)

### Local Development Setup

1. **Clone the repository**

2. **Install .NET 8 SDK**
   ```bash
   dotnet --version  # Should be 8.0 or higher
   ```

3. **Initialize User Secrets** (for local development secrets)
   ```bash
   cd ModernizedApp
   dotnet user-secrets init
   ```

4. **Set local secrets** (never commit these!)
   ```bash
   # Azure AD
   dotnet user-secrets set "AzureAd:ClientSecret" "your-client-secret"

   # SFTP
   dotnet user-secrets set "Sftp:Password" "your-sftp-password"

   # External API
   dotnet user-secrets set "ExternalApi:ApiKey" "your-api-key"
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```
   or press F5 in Visual Studio

6. **Open in browser**
   - https://localhost:5001

### Production Setup with Azure Key Vault

See [Configuration/KeyVaultSetup.md](Configuration/KeyVaultSetup.md) for detailed instructions on:
- Creating an Azure Key Vault
- Enabling Managed Identity
- Storing secrets in Key Vault
- Granting access permissions
- Configuring the application

## Configuration

### Configuration Sources

The application loads configuration from multiple sources in this order (later sources override earlier):

1. **appsettings.json** - Base configuration (committed to source control)
2. **appsettings.{Environment}.json** - Environment-specific overrides
3. **User Secrets** - Local development secrets (never committed)
4. **Environment Variables** - Container/cloud settings
5. **Azure Key Vault** - Production secrets (accessed via Managed Identity)

### What Goes Where?

**✅ appsettings.json (safe to commit):**
- URLs (API endpoints, service URLs)
- Timeouts, retry counts
- Feature flags
- Non-sensitive connection information

**❌ User Secrets / Key Vault (NEVER commit):**
- Passwords
- API keys
- Connection strings with credentials
- Client secrets
- Private keys
- Any sensitive data

### Configuration Sections

```json
{
  "AzureAd": {
    "TenantId": "your-tenant-id",           // Safe
    "ClientId": "your-client-id",           // Safe
    "ClientSecret": ""                      // From Key Vault!
  },
  "Database": {
    "ConnectionString": "Server=...;Authentication=Active Directory Default;"  // No password!
  },
  "Sftp": {
    "Host": "sftp.example.com",            // Safe
    "Username": "user",                     // Safe
    "Password": ""                          // From Key Vault!
  },
  "ExternalApi": {
    "BaseUrl": "https://api.example.com",   // Safe
    "ApiKey": ""                            // From Key Vault!
  }
}
```

## Security Best Practices

### 1. Never Commit Secrets

**❌ Don't do this:**
```json
{
  "ApiKey": "secret-key-12345"  // NEVER in appsettings.json!
}
```

**✅ Do this instead:**
```bash
# Local development
dotnet user-secrets set "ExternalApi:ApiKey" "secret-key-12345"

# Production
# Store in Azure Key Vault as "ExternalApi--ApiKey"
```

### 2. Use Managed Identity

**❌ Don't do this:**
```
Server=myserver.database.windows.net;User Id=admin;Password=MyPassword123!
```

**✅ Do this instead:**
```
Server=myserver.database.windows.net;Authentication=Active Directory Default;
```

Then enable Managed Identity on your Azure App Service and grant it database access.

### 3. Validate Configuration at Startup

Use DataAnnotations to validate configuration:

```csharp
public class DatabaseOptions
{
    [Required]
    public string ConnectionString { get; set; }

    [Range(0, 10)]
    public int MaxRetryCount { get; set; }
}

// Register with validation
builder.Services.AddOptionsWithValidateOnStart<DatabaseOptions>()
    .ValidateDataAnnotations();
```

Application won't start if configuration is invalid. **Fail fast!**

### 4. Never Log Secrets

**❌ Don't do this:**
```csharp
_logger.LogInformation("Connecting with password: {Password}", password);
```

**✅ Do this instead:**
```csharp
_logger.LogInformation("Connecting to database {Server}", serverName);
// Log what you're doing, not the credentials!
```

### 5. Use .gitignore

Ensure secrets are never committed:

```gitignore
# User-specific files
*.user
*.userosstate

# User Secrets
secrets.json

# Environment files
.env
.env.local

# Connection strings
*ConnectionStrings*.config
```

## Deployment

### Azure App Service Deployment

1. **Create App Service**
   ```bash
   az webapp create --name myapp --resource-group mygroup --plan myplan --runtime "DOTNET:8.0"
   ```

2. **Enable Managed Identity**
   ```bash
   az webapp identity assign --name myapp --resource-group mygroup
   ```

3. **Grant Key Vault access**
   ```bash
   az keyvault set-policy --name mykeyvault \
     --object-id <managed-identity-id> \
     --secret-permissions get list
   ```

4. **Configure App Settings**
   ```bash
   az webapp config appsettings set --name myapp --resource-group mygroup \
     --settings ASPNETCORE_ENVIRONMENT=Production \
                KeyVaultUri=https://mykeyvault.vault.azure.net/
   ```

5. **Deploy application**
   ```bash
   dotnet publish -c Release
   az webapp deploy --name myapp --resource-group mygroup --src-path ./bin/Release/net8.0/publish.zip
   ```

### Container Deployment

See `MigrationPlaybooks/14-Deploy-To-Azure.md` for detailed container deployment instructions.

## Further Reading

### Microsoft Documentation
- [ASP.NET Core Configuration](https://learn.microsoft.com/aspnet/core/fundamentals/configuration/)
- [Options Pattern](https://learn.microsoft.com/aspnet/core/fundamentals/configuration/options)
- [Dependency Injection](https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection)
- [Azure Key Vault Configuration Provider](https://learn.microsoft.com/aspnet/core/security/key-vault-configuration)
- [Managed Identity](https://learn.microsoft.com/azure/active-directory/managed-identities-azure-resources/overview)

### Migration Guidance
- See `../MigrationPlaybooks/` for step-by-step migration guides
- See `../DemoGuide/` for presentation materials and talking points

### Comparison with Legacy
- Compare this code with `../LegacyMvcApp/` to see the differences
- See `../DemoGuide/06-Comparative-Analysis.md` for side-by-side comparison tables

## Questions?

For questions about:
- **Using this demo**: See `../DemoGuide/` for presentation materials
- **Migrating your app**: See `../MigrationPlaybooks/` for step-by-step guides
- **.NET terms**: See `../DemoGuide/Glossary-DotNet-Terms.md` for simple explanations
