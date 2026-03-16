# Playbook 04: Migrate Configuration from Web.config to appsettings.json

## Objective

Transform your legacy Web.config-based configuration into the modern appsettings.json + Options pattern, ensuring no secrets are committed to source control.

## Prerequisites

- ✅ Completed Playbook 03 (New .NET 8 project created)
- ✅ Assessment document from Playbook 01 (configuration inventory)
- ✅ Access to legacy Web.config file
- ✅ List of all configuration values and their purposes

## Estimated Time

1-2 hours

## Steps

### Step 1: Review Legacy Configuration

Open your legacy `Web.config` and identify all configuration:

```xml
<!-- Legacy Web.config -->
<appSettings>
  <add key="Environment" value="Production" />
  <add key="ApiBaseUrl" value="https://api.example.com" />
  <add key="ApiKey" value="secret-key-12345" /> <!-- SECRET! -->
  <add key="MaxRetries" value="3" />
  <add key="Timeout" value="30" />
</appSettings>

<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Server=...;User Id=admin;Password=Pass123!" />
</connectionStrings>
```

**Categorize each setting:**
- ✅ **Non-Secret** (can go in appsettings.json)
- ❌ **Secret** (must go in User Secrets / Key Vault)

### Step 2: Create Strongly-Typed Configuration Classes

For each logical group of settings, create a configuration class:

```csharp
// Models/Configuration/ExternalApiOptions.cs
using System.ComponentModel.DataAnnotations;

namespace YourApp.Models.Configuration;

public class ExternalApiOptions
{
    [Required]
    [Url]
    public string BaseUrl { get; set; } = string.Empty;

    [Required]  // This is a secret - will come from Key Vault
    public string ApiKey { get; set; } = string.Empty;

    [Range(1, 300)]
    public int Timeout { get; set; } = 30;

    [Range(0, 10)]
    public int MaxRetries { get; set; } = 3;
}
```

Create similar classes for:
- `DatabaseOptions.cs`
- `AzureAdOptions.cs`
- `SftpOptions.cs`
- Any other logical configuration groups

### Step 3: Update appsettings.json (Non-Secrets Only)

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },

  "ExternalApi": {
    "BaseUrl": "https://api.example.com",
    "Timeout": 30,
    "MaxRetries": 3
    // ApiKey will come from User Secrets/Key Vault
  },

  "Database": {
    "ConnectionString": "Server=your-server.database.windows.net;Database=mydb;Authentication=Active Directory Default;",
    "MaxRetryCount": 3,
    "CommandTimeout": 60
  }
}
```

**CRITICAL:** No ApiKey, no passwords, no connection string with credentials!

### Step 4: Configure Options Pattern in Program.cs

```csharp
// Program.cs - add after var builder = WebApplication.CreateBuilder(args);

// Register strongly-typed configuration
builder.Services.Configure<ExternalApiOptions>(
    builder.Configuration.GetSection("ExternalApi"));

builder.Services.Configure<DatabaseOptions>(
    builder.Configuration.GetSection("Database"));

// Validate configuration at startup (fail fast if invalid)
builder.Services.AddOptionsWithValidateOnStart<ExternalApiOptions>()
    .ValidateDataAnnotations();

builder.Services.AddOptionsWithValidateOnStart<DatabaseOptions>()
    .ValidateDataAnnotations();
```

### Step 5: Add Secrets to User Secrets (Local Development)

```bash
cd YourApp

# Add secrets for local development
dotnet user-secrets set "ExternalApi:ApiKey" "your-api-key-value"
dotnet user-secrets set "AzureAd:ClientSecret" "your-client-secret"
dotnet user-secrets set "Sftp:Password" "your-sftp-password"

# Verify
dotnet user-secrets list
```

**For Production:** These will go in Key Vault (Playbook 05).

### Step 6: Update Code to Use IOptions

**Legacy Code:**
```csharp
// OLD - Don't do this anymore!
var apiKey = ConfigurationManager.AppSettings["ApiKey"];
var baseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"];
```

**Modern Code:**
```csharp
// NEW - Constructor injection with IOptions
public class DataService : IDataService
{
    private readonly IOptions<ExternalApiOptions> _apiOptions;
    private readonly ILogger<DataService> _logger;

    public DataService(
        IOptions<ExternalApiOptions> apiOptions,
        ILogger<DataService> logger)
    {
        _apiOptions = apiOptions;
        _logger = logger;
    }

    public async Task CallApiAsync()
    {
        var config = _apiOptions.Value;
        var client = new HttpClient();
        client.BaseAddress = new Uri(config.BaseUrl);
        client.DefaultRequestHeaders.Add("X-API-Key", config.ApiKey);
        // ...
    }
}
```

### Step 7: Remove Web.config Dependencies

Search and replace all `ConfigurationManager` usage:

```bash
# Find all ConfigurationManager usage
grep -r "ConfigurationManager" --include="*.cs" .

# Each occurrence needs to be replaced with IOptions<T> or IConfiguration
```

**Delete these files (no longer needed):**
- `Web.config`
- `Web.Debug.config`
- `Web.Release.config`
- Any custom .config files

## Verification

✅ appsettings.json contains only non-secret configuration
✅ All secrets are in User Secrets (verify with `dotnet user-secrets list`)
✅ Strongly-typed Options classes created for each configuration section
✅ Program.cs registers all Options with validation
✅ No `ConfigurationManager` references remain in code
✅ Application builds without errors
✅ Application runs and loads configuration correctly

## Common Issues

**Issue:** Application crashes on startup with "Required configuration missing"

**Solution:** Configuration validation is working! Add the missing secret to User Secrets:
```bash
dotnet user-secrets set "SectionName:KeyName" "value"
```

**Issue:** ConfigurationManager still referenced

**Solution:** Add namespace: `using Microsoft.Extensions.Options;` and inject `IOptions<T>` instead.

## For Presenters

**Key Points:**
- "We're separating secrets from configuration - secrets never touch disk"
- "Strongly-typed options give compile-time safety"
- "One-time setup, then configuration is clean and testable"

## Next Steps

**Next:** Proceed to **Playbook 05: Setup Azure Key Vault** to store production secrets securely.
