# Playbook 03: Create New .NET 8 Project

## Objective

Create the foundational structure for your modernized .NET 8 application. This includes creating the solution, project files, folder structure, and initial configuration files.

## Prerequisites

- ✅ Completed Playbook 01 (Pre-Migration Assessment)
- ✅ Completed Playbook 02 (Development Environment Setup)
- ✅ .NET 8 SDK installed (`dotnet --version` shows 8.0+)
- ✅ Access to your legacy application source code

## Estimated Time

30-45 minutes

## Why This Matters

Starting with the correct project structure saves refactoring work later. We'll set up the modern .NET 8 structure following best practices from the beginning.

**For Presenters:** This shows the dramatic simplification from .NET Framework. No Web.config, Global.asax, or complex project files - just clean, simple structure.

## Steps

### Step 1: Choose Your Project Location

Decide where to create your new project:

**Option A: Alongside Legacy (Recommended for comparison)**
```bash
cd your-solution-folder
# Creates new project next to LegacyApp/
# Useful for comparing old vs. new
```

**Option B: Separate Repository (Recommended for production)**
```bash
mkdir ~/your-modernized-app
cd ~/your-modernized-app
# Clean start, easier to manage
```

For this playbook, we'll use Option A to make comparison easier.

### Step 2: Create Solution and Project

```bash
# Navigate to your solution folder
cd /path/to/your/solution

# Create a new ASP.NET Core MVC application
dotnet new mvc -n YourModernizedApp --framework net8.0

# This creates:
# YourModernizedApp/
#   ├── YourModernizedApp.csproj
#   ├── Program.cs
#   ├── appsettings.json
#   ├── Properties/
#   ├── Controllers/
#   ├── Models/
#   ├── Views/
#   └── wwwroot/

# Create a solution file (if you don't have one already)
dotnet new sln -n YourModernizedApp

# Add the project to the solution
dotnet sln add YourModernizedApp/YourModernizedApp.csproj

# Verify
dotnet build
```

**Expected Output:**
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

**For Presenters:** Show how simple this is compared to File → New Project wizards in Visual Studio 2019. One command creates everything.

### Step 3: Add Required NuGet Packages

Based on your assessment (Playbook 01), add packages for Azure integration:

```bash
cd YourModernizedApp

# Azure Key Vault integration
dotnet add package Azure.Extensions.AspNetCore.Configuration.Secrets
dotnet add package Azure.Identity

# Entity Framework Core (if using databases)
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design

# Azure AD authentication (if using Azure AD)
dotnet add package Microsoft.Identity.Web
dotnet add package Microsoft.Identity.Web.UI

# HTTP resilience (Polly retry policies)
dotnet add package Microsoft.Extensions.Http.Polly

# Options validation
dotnet add package Microsoft.Extensions.Options.DataAnnotations

# Verify packages were added
dotnet list package
```

**Expected Output:**
```
Project 'YourModernizedApp' has the following package references
   [net8.0]:
   Top-level Package                                      Requested
   > Azure.Extensions.AspNetCore.Configuration.Secrets   1.3.2
   > Azure.Identity                                       1.13.0
   > Microsoft.EntityFrameworkCore.SqlServer              8.0.11
   ...
```

### Step 4: Create Folder Structure

Create folders for organized code:

```bash
cd YourModernizedApp

# Create configuration models folder
mkdir -p Models/Configuration

# Create services folder (if not exists)
mkdir -p Services

# Create interfaces folder
mkdir -p Interfaces

# Create configuration documentation folder
mkdir -p Configuration

# Your structure should now look like:
tree -L 2 .
```

**Expected Structure:**
```
YourModernizedApp/
├── YourModernizedApp.csproj
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
│
├── Properties/
│   └── launchSettings.json
│
├── Models/
│   └── Configuration/         # Strongly-typed config classes go here
│
├── Services/                  # Business logic services
│
├── Controllers/               # MVC controllers
│
├── Views/                     # Razor views
│   ├── Home/
│   └── Shared/
│
├── wwwroot/                   # Static files (CSS, JS, images)
│   ├── css/
│   ├── js/
│   └── lib/
│
└── Configuration/             # Documentation for setup
```

### Step 5: Configure appsettings.json

Open `appsettings.json` and set up the structure (NO SECRETS):

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",

  "AzureAd": {
    "Instance": "https://login.microsoftonline.com/",
    "TenantId": "",
    "ClientId": "",
    "Domain": "",
    "CallbackPath": "/signin-oidc",
    "SignedOutCallbackPath": "/signout-callback-oidc"
  },

  "Database": {
    "ConnectionString": "Server=your-server.database.windows.net;Database=your-db;Authentication=Active Directory Default;Encrypt=True;",
    "MaxRetryCount": 3,
    "MaxRetryDelay": 30,
    "CommandTimeout": 60
  },

  "ExternalApi": {
    "BaseUrl": "",
    "Timeout": 30,
    "MaxRetries": 3,
    "RetryDelaySeconds": 2
  },

  "Sftp": {
    "Host": "",
    "Port": 22,
    "Username": "",
    "Timeout": 30,
    "RetryAttempts": 3
  },

  "KeyVaultUri": ""
}
```

**Important:** Leave secret values empty! We'll add them later in Key Vault and User Secrets.

### Step 6: Configure appsettings.Development.json

Create development-specific settings:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Information"
    }
  },

  "Database": {
    "ConnectionString": "Server=(localdb)\\mssqllocaldb;Database=YourAppDev;Integrated Security=True;Encrypt=False;"
  },

  "KeyVaultUri": ""
}
```

**Note:** For local development, we'll use User Secrets instead of Key Vault.

### Step 7: Update Program.cs with Modern Patterns

Replace the default `Program.cs` with modern configuration:

```csharp
using Azure.Identity;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;

var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// CONFIGURATION SETUP
// ============================================================================

// Add Azure Key Vault for production secrets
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

// ============================================================================
// OPTIONS PATTERN - Strongly-Typed Configuration
// ============================================================================

// TODO: Add configuration options here in Playbook 04
// Example:
// builder.Services.Configure<DatabaseOptions>(
//     builder.Configuration.GetSection("Database"));

// ============================================================================
// AUTHENTICATION (Optional - if using Azure AD)
// ============================================================================

// TODO: Add authentication in Playbook 08 if needed
// Example:
// builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
//     .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"));

// ============================================================================
// DEPENDENCY INJECTION
// ============================================================================

// TODO: Register your services here in Playbook 09
// Example:
// builder.Services.AddScoped<IDataService, DataService>();

// MVC Setup
builder.Services.AddControllersWithViews();
// builder.Services.AddRazorPages().AddMicrosoftIdentityUI(); // Add if using Azure AD

// ============================================================================
// BUILD APPLICATION
// ============================================================================

var app = builder.Build();

// ============================================================================
// MIDDLEWARE PIPELINE
// ============================================================================

// Configure error handling
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// app.UseAuthentication(); // Add if using Azure AD
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
// app.MapRazorPages(); // Add if using Azure AD

app.Run();
```

**For Presenters:** Contrast this simple, clear Program.cs with the complex Global.asax + Startup.cs combination from .NET Framework.

### Step 8: Initialize User Secrets

```bash
cd YourModernizedApp

# Initialize user secrets
dotnet user-secrets init

# Verify - should show a UserSecretsId in .csproj
cat YourModernizedApp.csproj | grep UserSecretsId
```

**Expected Output:**
```xml
<UserSecretsId>a1b2c3d4-e5f6-7890-abcd-1234567890ab</UserSecretsId>
```

This GUID uniquely identifies your project's secrets storage.

### Step 9: Configure .gitignore

Create or update `.gitignore` to prevent committing secrets:

```bash
# Create .gitignore in solution root
cat > .gitignore << 'EOF'
## User-specific files
*.user
*.userosstate
.vs/
.vscode/

## Build results
[Dd]ebug/
[Rr]elease/
[Bb]in/
[Oo]bj/

## User Secrets
secrets.json
appsettings.*.json
!appsettings.json
!appsettings.Development.json

## Environment files
.env
.env.local
.env.*.local

## OS files
.DS_Store
Thumbs.db

## Azure
publish/
*.pubxml
*.azurePubxml

## Sensitive configuration
*ConnectionStrings*.config
*Secrets*.config
EOF
```

**Verify:**
```bash
git status --ignored
# Should show ignored files/folders
```

### Step 10: Test the Application

```bash
cd YourModernizedApp

# Build the project
dotnet build

# Run the application
dotnet run
```

**Expected Output:**
```
Building...
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

**Open in browser:** https://localhost:5001

You should see the default ASP.NET Core MVC homepage.

### Step 11: Create Initial Git Commit

```bash
# Initialize git (if not already)
git init

# Add files
git add .

# Commit
git commit -m "Initial .NET 8 project setup

- Created YourModernizedApp project
- Added Azure integration packages
- Configured appsettings.json structure
- Set up Program.cs with TODOs for migration
- Initialized User Secrets"

# Verify
git log --oneline
```

### Step 12: Document Your Setup

Create a README for your project:

```bash
cd YourModernizedApp
cat > README.md << 'EOF'
# YourModernizedApp

Modern .NET 8 version of [Legacy App Name].

## Getting Started

### Prerequisites
- .NET 8 SDK
- Azure CLI (authenticated)

### Local Development

1. Clone the repository
2. Initialize user secrets:
   ```bash
   dotnet user-secrets init
   ```
3. Add required secrets (see below)
4. Run the application:
   ```bash
   dotnet run
   ```

### Required User Secrets (Local Dev)

```bash
dotnet user-secrets set "AzureAd:ClientSecret" "your-secret"
dotnet user-secrets set "ExternalApi:ApiKey" "your-api-key"
# Add others as needed
```

### Configuration

- **appsettings.json** - Non-secret configuration (committed)
- **User Secrets** - Local development secrets (not committed)
- **Azure Key Vault** - Production secrets (access via Managed Identity)

## Project Structure

- `Models/Configuration/` - Strongly-typed configuration classes
- `Services/` - Business logic services
- `Controllers/` - MVC controllers
- `Views/` - Razor views

## Migration Status

- [x] Project created
- [ ] Configuration migrated (Playbook 04)
- [ ] Key Vault setup (Playbook 05)
- [ ] Managed Identity configured (Playbook 06)
- [ ] Controllers migrated (Playbook 10)
- [ ] Services migrated (Playbook 11)
- [ ] Testing complete (Playbook 13)
- [ ] Deployed to Azure (Playbook 14)

## Reference

See `ModernizedApp/` in the demo repository for fully working examples.
EOF
```

## Verification

After completing this playbook, verify:

✅ Solution and project created successfully
✅ All required NuGet packages added
✅ Folder structure organized (Models/Configuration, Services, etc.)
✅ appsettings.json configured with structure (no secrets)
✅ appsettings.Development.json created
✅ Program.cs updated with modern patterns and TODOs
✅ User Secrets initialized
✅ .gitignore configured to prevent secret commits
✅ Application builds and runs successfully
✅ Initial git commit created
✅ README.md documents setup

## Common Issues

### Issue: dotnet new mvc fails

**Symptom:** `Unable to create project` or template not found

**Solution:**
```bash
# Update .NET templates
dotnet new --update-check
dotnet new --update-apply

# Try again
dotnet new mvc -n YourApp --framework net8.0
```

### Issue: Package restore fails

**Symptom:** `error NU1101: Unable to find package`

**Solution:**
```bash
# Clear NuGet cache
dotnet nuget locals all --clear

# Restore packages
dotnet restore

# If still failing, check internet connection and NuGet.org status
```

### Issue: Port 5001 already in use

**Symptom:** Application fails to start with port binding error

**Solution:**
```bash
# Option 1: Change port in Properties/launchSettings.json
# Edit applicationUrl to use different port

# Option 2: Specify port at runtime
dotnet run --urls "https://localhost:7001"

# Option 3: Kill process using the port (see Playbook 02)
```

### Issue: Can't find appsettings.json changes

**Symptom:** Changes to appsettings.json don't take effect

**Solution:**
1. Stop the application (Ctrl+C)
2. Rebuild: `dotnet build`
3. Verify file is in output: `ls bin/Debug/net8.0/appsettings.json`
4. Run again: `dotnet run`

### Issue: User Secrets not initialized

**Symptom:** `The specified user secrets ID cannot be found`

**Solution:**
```bash
# Must be in project folder (where .csproj is)
cd YourModernizedApp

# Initialize
dotnet user-secrets init

# Verify <UserSecretsId> exists in .csproj
grep UserSecretsId YourModernizedApp.csproj
```

## For Presenters

**Key Talking Points:**
- "Creating a .NET 8 project is one command - no complex wizards"
- "Notice: no Web.config, no Global.asax, no complex XML"
- "Program.cs is the entire application startup - simple and clear"
- "We can run this immediately - it builds and works out of the box"
- "The project structure is cleaner and easier to navigate"

**Demo Flow:**
1. Show `dotnet new mvc` command
2. Show the generated folder structure (compare with legacy)
3. Open Program.cs - point out simplicity
4. Open appsettings.json - note: no secrets!
5. Run `dotnet run` and show it working
6. Emphasize: "In 5 minutes, we have a working modern application shell"

**Contrast Points:**
| Legacy (.NET Framework) | Modern (.NET 8) |
|------------------------|-----------------|
| Web.config (complex XML) | appsettings.json (simple JSON) |
| Global.asax + Startup.cs | Program.cs (single file) |
| packages.config | PackageReference (in .csproj) |
| IIS required | Built-in Kestrel server |

## Next Steps

Congratulations! You now have a modern .NET 8 project structure ready for migration.

**Next:** Proceed to **Playbook 04: Migrate Configuration** to start moving your legacy configuration to the modern pattern.

**What to bring:**
- Your assessment document from Playbook 01 (especially the configuration inventory)
- List of all secrets that need to be migrated
- Your legacy Web.config file for reference

**Important:** We haven't added any secrets yet! Playbook 04 will guide you through proper secret management with User Secrets and Key Vault.
