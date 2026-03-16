# Playbook 01: Pre-Migration Assessment

## Objective

Create a comprehensive inventory of your legacy .NET Framework 4.8 application to understand what needs to be migrated. This assessment will guide your migration strategy and help identify potential challenges early.

## Prerequisites

- ✅ Access to the legacy application source code
- ✅ Access to Web.config and any other configuration files
- ✅ Access to production configuration values (or documentation about them)
- ✅ Understanding of the application's functionality

## Estimated Time

1-2 hours

## Why This Matters

**A thorough assessment prevents surprises later!** Understanding what you have now will help you:
- Identify all secrets that need to move to Key Vault
- Understand dependencies and third-party libraries
- Plan for any incompatible features
- Estimate migration effort accurately

**For Presenters:** This phase shows engineers that modernization is a planned, methodical process, not a "rip and replace" exercise.

## Steps

### Step 1: Create an Assessment Document

Create a file to track your findings:

```bash
cd your-legacy-app-folder
mkdir MigrationAssessment
cd MigrationAssessment
touch assessment.md
```

Open `assessment.md` in your text editor and use this template:

```markdown
# Migration Assessment for [Your Application Name]

## Application Overview
- **Application Name:**
- **Current .NET Version:** .NET Framework 4.8
- **Target .NET Version:** .NET 8
- **Assessment Date:** [Today's date]
- **Assessed By:** [Your name]

## Configuration Inventory
[Complete in Step 2]

## Secrets Inventory
[Complete in Step 3]

## Dependencies Inventory
[Complete in Step 4]

## External Integrations
[Complete in Step 5]

## Authentication & Authorization
[Complete in Step 6]

## Database Connections
[Complete in Step 7]

## Custom Code Patterns
[Complete in Step 8]

## Risk Assessment
[Complete in Step 9]
```

### Step 2: Inventory Configuration Settings

Open your `Web.config` file and document all configuration sections:

**Example Web.config:**
```xml
<configuration>
  <appSettings>
    <add key="Environment" value="Production" />
    <add key="ApiBaseUrl" value="https://api.example.com" />
    <add key="ApiKey" value="secret-key-12345" />  <!-- SECRET! -->
    <add key="MaxRetries" value="3" />
  </appSettings>

  <connectionStrings>
    <add name="DefaultConnection"
         connectionString="Server=myserver.database.windows.net;Database=mydb;User Id=admin;Password=MyPassword123!;" />
  </connectionStrings>
</configuration>
```

**Document in assessment.md:**

```markdown
## Configuration Inventory

### AppSettings (from Web.config)
| Key | Current Value | Is Secret? | New Location | Notes |
|-----|---------------|------------|--------------|-------|
| Environment | Production | No | appsettings.json | Environment-specific |
| ApiBaseUrl | https://api.example.com | No | appsettings.json | Safe to commit |
| ApiKey | secret-key-12345 | **YES** | Key Vault | Move to KV |
| MaxRetries | 3 | No | appsettings.json | Safe to commit |

### Connection Strings
| Name | Server | Database | Auth Type | Has Password? | Migration Plan |
|------|--------|----------|-----------|---------------|----------------|
| DefaultConnection | myserver.database.windows.net | mydb | SQL Auth | **YES** | Use Managed Identity |
```

**For Presenters:** Point out how many secrets are visible in Web.config. Contrast this with the modern approach where secrets are never in files.

### Step 3: Identify All Secrets

Make a comprehensive list of ALL secrets in your application:

**Common places secrets hide:**
- ✅ Web.config (appSettings, connectionStrings)
- ✅ App.config
- ✅ Custom .config files
- ✅ Hardcoded in C# code (search for "Password", "Key", "Secret", "Token")
- ✅ JavaScript files
- ✅ Environment-specific config files (Web.Dev.config, Web.Prod.config)

**Search for secrets in code:**
```bash
# Search for common secret-related terms
grep -r "password\|apikey\|secret\|token\|connectionstring" . --include="*.cs" --include="*.config" --ignore-case

# Or using ripgrep (faster)
rg -i "password|apikey|secret|token|connectionstring" -t cs -t xml
```

**Document findings:**

```markdown
## Secrets Inventory

**CRITICAL:** All these secrets must be moved to Azure Key Vault

| Secret Name | Current Location | Type | Migration Target |
|-------------|------------------|------|------------------|
| Database Password | Web.config | Connection String | **REPLACE with Managed Identity** |
| API Key | Web.config | App Setting | Key Vault: `ExternalApi--ApiKey` |
| Azure AD Client Secret | Web.config | App Setting | Key Vault: `AzureAd--ClientSecret` |
| SFTP Password | Web.config | App Setting | Key Vault: `Sftp--Password` |

### Secret Count Summary
- **Total Secrets Found:** 4
- **In Web.config:** 4
- **Hardcoded in C#:** 0
- **In other files:** 0
```

### Step 4: Inventory NuGet Packages and Dependencies

Check which packages you're using and whether they're compatible with .NET 8:

```bash
# If you have packages.config
cat packages.config

# If you have PackageReference in .csproj
grep "<PackageReference" YourApp.csproj
```

**Document findings:**

```markdown
## Dependencies Inventory

### NuGet Packages
| Package Name | Current Version | .NET 8 Compatible? | Action Required |
|--------------|-----------------|-------------------|-----------------|
| EntityFramework | 6.4.4 | ⚠️ No | Upgrade to EF Core 8 |
| Newtonsoft.Json | 13.0.1 | ✅ Yes | Update to latest |
| Microsoft.AspNet.Mvc | 5.2.9 | ❌ No | Remove - built into .NET 8 |
| Azure.Storage.Blobs | 12.10.0 | ✅ Yes | Update to latest |

### .NET Framework-Specific Packages (Must Replace)
- ❌ `EntityFramework` → Replace with `Microsoft.EntityFrameworkCore.SqlServer`
- ❌ `Microsoft.AspNet.*` → Built into .NET 8
- ❌ `Microsoft.Owin.*` → Use ASP.NET Core middleware

### Compatible Packages (Update to Latest)
- ✅ `Newtonsoft.Json` (or use System.Text.Json)
- ✅ Azure SDK packages
```

**Check compatibility:** Use [.NET Upgrade Assistant](https://dotnet.microsoft.com/platform/upgrade-assistant) or manually check each package on NuGet.org

### Step 5: Document External Integrations

List all external systems your application integrates with:

```markdown
## External Integrations

| Integration | Type | Authentication Method | Secrets Used | Migration Notes |
|-------------|------|----------------------|--------------|-----------------|
| NHS Spine API | REST API | API Key | `SpineApiKey` | Move key to Key Vault |
| SFTP Server | SFTP | Username/Password | `SftpPassword` | Move password to Key Vault |
| Azure SQL Database | Database | SQL Auth | Connection string password | **Use Managed Identity** |
| Azure Blob Storage | Storage | Connection String | `StorageConnectionString` | **Use Managed Identity** |
| SendGrid | Email | API Key | `SendGridApiKey` | Move key to Key Vault |
| Third-party Analytics | REST API | Bearer Token | `AnalyticsToken` | Move token to Key Vault |

### Integration Summary
- **Total Integrations:** 6
- **Use API Keys:** 4 → Move to Key Vault
- **Can Use Managed Identity:** 2 → Eliminate passwords entirely!
```

### Step 6: Document Authentication & Authorization

```markdown
## Authentication & Authorization

### Current Authentication
- **Type:** Azure AD (via OWIN middleware)
- **Packages:** Microsoft.Owin.Security.OpenIdConnect, Microsoft.Owin.Security.Cookies
- **Configuration Location:** Web.config (`<appSettings>` → `ida:*` keys)
- **Client Secret Location:** Web.config (**MUST MOVE TO KEY VAULT**)

### Current Authorization
- **Type:** [Role-based / Claims-based / Custom]
- **Roles Used:** Admin, Viewer, Editor
- **Custom Policies:** [List any custom authorization logic]

### Migration Plan
- ❌ Remove OWIN packages
- ✅ Add `Microsoft.Identity.Web` and `Microsoft.Identity.Web.UI`
- ✅ Move `ClientSecret` to Key Vault
- ✅ Update authentication configuration in Program.cs
```

### Step 7: Document Database Connections

```markdown
## Database Connections

### Databases Used
| Database | Server | Auth Method | Current Connection String | Migration Plan |
|----------|--------|-------------|---------------------------|----------------|
| PatientDB | sqlserver.database.windows.net | SQL Auth | User Id + Password | **Managed Identity** |
| AnalyticsDB | analytics.database.windows.net | SQL Auth | User Id + Password | **Managed Identity** |

### Entity Framework Version
- **Current:** Entity Framework 6.4.4
- **Target:** Entity Framework Core 8.0

### Migration Actions
1. ✅ Enable Managed Identity on SQL databases
2. ✅ Grant database access to App Service's Managed Identity
3. ✅ Update connection strings to use `Authentication=Active Directory Default`
4. ✅ Migrate EF 6 to EF Core 8 (see Playbook 11)
```

### Step 8: Identify Custom Code Patterns

Search for common legacy patterns that need updating:

```bash
# Find all uses of ConfigurationManager
grep -r "ConfigurationManager" --include="*.cs"

# Find all static service instances
grep -r "public static.*Service" --include="*.cs"

# Find Global.asax usage
find . -name "Global.asax*"
```

**Document findings:**

```markdown
## Custom Code Patterns

### Legacy Patterns Found
| Pattern | Count | Location Examples | Migration Action |
|---------|-------|-------------------|------------------|
| ConfigurationManager.AppSettings | 47 | HomeController.cs, DataService.cs | Replace with IConfiguration |
| ConfigurationManager.ConnectionStrings | 8 | DatabaseContext.cs | Replace with IOptions<DatabaseOptions> |
| new Service() in controllers | 23 | Multiple controllers | Implement DI |
| Static service instances | 5 | Helpers/EmailService.cs | Convert to scoped services |
| Global.asax Application_Start | 1 | Global.asax.cs | Move to Program.cs |

### Controllers Using ConfigurationManager
- HomeController.cs (lines 42, 67)
- DataController.cs (lines 28, 95, 103)
- AccountController.cs (line 55)
[List all controllers that need updating]

### Services Needing Interfaces
- DataService.cs → Create IDataService
- EmailService.cs → Create IEmailService
- FileStorageService.cs → Create IFileStorageService
```

### Step 9: Risk Assessment

Evaluate potential risks and challenges:

```markdown
## Risk Assessment

### High Risk Items
| Risk | Impact | Mitigation |
|------|--------|------------|
| Database schema changes for EF Core | High | Test migrations thoroughly in dev environment |
| Custom OWIN middleware | High | Re-implement as ASP.NET Core middleware |
| Legacy third-party packages | Medium | Find .NET 8 alternatives or update |

### Medium Risk Items
| Risk | Impact | Mitigation |
|------|--------|------------|
| Extensive ConfigurationManager usage | Medium | Systematic replacement with IConfiguration |
| Complex authentication setup | Medium | Follow Playbook 08 carefully |
| Many tightly coupled services | Medium | Refactor to use DI incrementally |

### Low Risk Items
| Risk | Impact | Mitigation |
|------|--------|------------|
| Views (Razor files) | Low | Minimal changes needed |
| Domain models | Low | Copy as-is |
| Static helper methods | Low | Keep as-is if they're stateless |

### Estimated Complexity
- **Overall Complexity:** [Low / Medium / High]
- **Estimated Migration Time:** [X weeks]
- **Recommended Approach:** [Big Bang / Incremental]
```

### Step 10: Create Action Item Summary

```markdown
## Migration Action Items

### Must Do (Critical)
- [ ] Move all secrets from Web.config to Azure Key Vault
- [ ] Create Azure Key Vault
- [ ] Enable Managed Identity for database connections
- [ ] Replace ConfigurationManager with IConfiguration
- [ ] Implement dependency injection
- [ ] Migrate authentication to Microsoft.Identity.Web

### Should Do (Important)
- [ ] Update all NuGet packages to .NET 8 compatible versions
- [ ] Migrate Entity Framework 6 to EF Core 8
- [ ] Convert static services to DI-injected services
- [ ] Update connection strings to use Managed Identity

### Nice to Do (Optional)
- [ ] Replace Newtonsoft.Json with System.Text.Json
- [ ] Implement structured logging throughout
- [ ] Add retry policies for external API calls
- [ ] Improve error handling

### Estimated Timeline
- **Phase 1 (Preparation):** 1 week
- **Phase 2 (Configuration & Azure):** 1 week
- **Phase 3 (Code Migration):** 2-3 weeks
- **Phase 4 (Testing & Deployment):** 1 week
- **Total:** 5-6 weeks
```

## Verification

After completing this assessment, you should have:

✅ Complete list of all configuration settings
✅ Comprehensive inventory of all secrets
✅ List of all NuGet packages with compatibility status
✅ Documentation of external integrations
✅ Understanding of authentication/authorization approach
✅ Database connection documentation
✅ Identified legacy code patterns that need updating
✅ Risk assessment with mitigation strategies
✅ Prioritized action item list

**Review your assessment document with your team before proceeding!**

## Common Issues

### Issue: Can't Find All Secrets

**Symptom:** Unsure if you've found all secrets

**Solution:**
1. Check all .config files: Web.config, App.config, custom configs
2. Search codebase for hardcoded strings: `grep -r "password\|secret\|key" . -i`
3. Check environment-specific transforms: Web.Dev.config, Web.Prod.config
4. Review deployment documentation for manually-set config values
5. Ask team members who've deployed the application

### Issue: Package Compatibility Unclear

**Symptom:** Not sure if a package works with .NET 8

**Solution:**
1. Visit NuGet.org and search for the package
2. Check "Dependencies" tab → look for .NET 8 or .NET Standard 2.0+ support
3. Check package's GitHub repository for .NET 8 mention
4. Use .NET Upgrade Assistant tool: `upgrade-assistant analyze YourApp.csproj`

### Issue: Too Many Unknowns

**Symptom:** Assessment feels overwhelming

**Solution:**
- Start with the most critical items (secrets, database connections)
- Don't aim for perfection - you'll discover more during migration
- Focus on what you know now, update the assessment as you learn more
- This is a living document - it's okay to add items later

## For Presenters

**Key Talking Points:**
- "Assessment prevents surprises - we want to know what we're dealing with upfront"
- "The biggest security win is identifying all secrets that need to move out of source control"
- "This isn't just a technical checklist - it's understanding the application holistically"
- "Most applications have 4-8 secrets in Web.config - every one is a security risk"

**Demo Flow:**
1. Open LegacyMvcApp/Web.config and count visible secrets
2. Show how searching the codebase finds hidden secrets
3. Explain that in the modern approach (ModernizedApp), there are ZERO secrets in files
4. Reference the assessment.md template to show the systematic approach

## Next Steps

Congratulations! You've completed your pre-migration assessment.

**Next:** Proceed to **Playbook 02: Setup Development Environment** to prepare your development machine for .NET 8 development.

**Bring your assessment document with you!** You'll reference it throughout the migration process.
