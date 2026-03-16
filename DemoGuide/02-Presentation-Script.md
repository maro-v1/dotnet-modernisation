# Presentation Script: .NET Modernization Demo

**Duration:** 60 minutes | **Audience:** Engineers

---

## Introduction (5 minutes)

**What to Say:**
"Good morning/afternoon! Today I'm going to show you how UKHSA's .NET Framework 4.8 applications can be modernized to .NET 8, with a focus on improved security and maintainability."

"I'm not a .NET expert myself, but I've been working with our team to prepare this demo showing the modernization process. The good news is that you don't need to be an expert either - we have step-by-step playbooks that guide you through every change."

**What to Show:**
- Open terminal/editor showing the repository structure

**Key Points:**
- Security improvements (secrets out of source control)
- Modern patterns (easier to maintain)
- Clear migration path (playbooks guide you)

---

## Section 1: Legacy Application Problems (10 minutes)

**What to Say:**
"Let's start by looking at the current state - the legacy .NET Framework 4.8 application. I'll show you the security and maintainability issues we're trying to solve."

### Show Web.config Secrets

**What to Show:**
```
Open: LegacyMvcApp/Web.config
Scroll to: <appSettings> section
```

**What to Say:**
"Here's the Web.config file. This is committed to source control. Look at line 15..."

**Point out:**
```xml
<add key="ApiKey" value="secret-key-12345" />
```

**What to Say:**
"That's an API key, in plain text, in a file that's committed to Git. Anyone with repository access can see production secrets. This is a significant security risk."

"Scroll down to connection strings..."

```xml
<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Server=...;User Id=admin;Password=MyPassword123!;" />
</connectionStrings>
```

**What to Say:**
"There's the database password, also in plain text. If this repository is ever compromised, attackers have full database access."

### Show ConfigurationManager Usage

**What to Show:**
```
Open: LegacyMvcApp/Controllers/HomeController.cs
Find: ConfigurationManager.AppSettings["ApiKey"]
```

**What to Say:**
"Now look at how the code reads configuration. This static ConfigurationManager is used everywhere. It's global, hard to test, and tightly coupled to Web.config."

**Problems to highlight:**
1. Secrets in source control (security risk)
2. Static configuration (hard to test)
3. No type safety (string keys can be mistyped)
4. All environments mixed in one file

**What to Say:**
"These are the patterns we're moving away from. Now let me show you the modern approach..."

---

## Section 2: Modern Application Solutions (20 minutes)

**What to Say:**
"Here's the modernized .NET 8 version. Same functionality, but completely different approach to configuration and security."

### Show appsettings.json (NO Secrets!)

**What to Show:**
```
Open: ModernizedApp/appsettings.json
```

**What to Say:**
"This is appsettings.json - the modern configuration file. Notice what's NOT here..."

**Point out:**
```json
{
  "ExternalApi": {
    "BaseUrl": "https://api.example.com",
    "Timeout": 30
    // ApiKey comes from Key Vault!
  }
}
```

**What to Say:**
"See that comment? The API key is NOT in this file. This file is safe to commit to source control because it contains zero secrets."

### Show Azure Key Vault

**What to Show:**
```
Switch to: Azure Portal → Your Key Vault → Secrets
```

**What to Say:**
"Here's where the secrets actually live - Azure Key Vault. Look at these secret names..."

**Show secrets:**
- `ExternalApi--ApiKey`
- `AzureAd--ClientSecret`
- `Sftp--Password`

**What to Say:**
"These secrets are encrypted at rest, access is logged, and they can be rotated without touching code. The double-dash notation maps to the colon structure in configuration."

### Show Program.cs (Modern Startup)

**What to Show:**
```
Open: ModernizedApp/Program.cs
Find: AddAzureKeyVault section
```

**What to Say:**
"Here's how the application connects to Key Vault. This one section..."

```csharp
if (builder.Environment.IsProduction())
{
    builder.Configuration.AddAzureKeyVault(
        new Uri(keyVaultUri),
        new DefaultAzureCredential());
}
```

**What to Say:**
"...automatically loads all secrets from Key Vault at startup. Notice 'DefaultAzureCredential' - this uses Managed Identity, which means NO PASSWORD to access Key Vault. Azure handles authentication automatically."

### Show Options Pattern

**What to Show:**
```
Open: ModernizedApp/Models/Configuration/ExternalApiOptions.cs
```

**What to Say:**
"Instead of string keys everywhere, we use strongly-typed configuration classes. This gives us compile-time safety and validation."

```csharp
public class ExternalApiOptions
{
    [Required]
    [Url]
    public string BaseUrl { get; set; }

    [Required]
    public string ApiKey { get; set; }  // From Key Vault!
}
```

**What to Say:**
"These Required attributes mean the application won't start if configuration is invalid. We fail fast, at startup, rather than discovering problems in production."

### Show Dependency Injection

**What to Show:**
```
Open: ModernizedApp/Services/DataService.cs
Find: Constructor
```

**What to Say:**
"Here's a service in the modern app. Notice the constructor..."

```csharp
public DataService(
    ILogger<DataService> logger,
    IOptions<ExternalApiOptions> apiOptions)
{
    _logger = logger;
    _apiOptions = apiOptions;
}
```

**What to Say:**
"Everything is injected - the logger, the configuration options. No static references, no manual instantiation. This makes the code testable and maintainable."

### Show Running Application

**What to Say:**
"Let me show you this running..."

**What to Do:**
```bash
cd ModernizedApp
dotnet run
```

**What to Show:**
- Terminal: Watch startup logs (config loaded, Key Vault connected)
- Browser: Open https://localhost:5001
- Show the homepage loads successfully

**What to Say:**
"The application loads configuration from multiple sources: appsettings.json for structure, User Secrets for local development, and Key Vault for production. All automatically, no code changes needed between environments."

---

## Section 3: Migration Process (15 minutes)

**What to Say:**
"You might be thinking 'this looks great, but how do I get there?' We've created comprehensive playbooks that guide you through every step."

**What to Show:**
```
Open: MigrationPlaybooks/00-Overview.md
```

**What to Say:**
"There are 15 playbooks, organized in phases..."

### Phase Overview

**Show and explain:**

**Phase 1: Preparation (Playbooks 00-03)**
- "Assessment of your current application"
- "Setting up development environment"
- "Creating the new .NET 8 project structure"

**Phase 2: Configuration & Azure (Playbooks 04-08)**
- "Moving configuration from Web.config"
- "Setting up Key Vault"
- "Enabling Managed Identity"
- "Passwordless database connections"

**Phase 3: Code Migration (Playbooks 09-12)**
- "Implementing dependency injection"
- "Updating controllers and services"
- "Minimal view changes"

**Phase 4: Testing & Deployment (Playbooks 13-15)**
- "Comprehensive testing"
- "Deploying to Azure"
- "Secret rotation procedures"

**What to Show:**
```
Open: MigrationPlaybooks/04-Migrate-Configuration.md (as example)
```

**What to Say:**
"Each playbook has this structure: objective, prerequisites, estimated time, step-by-step instructions with code examples, verification steps, and troubleshooting. You can follow them systematically."

### Estimated Timeline

**What to Say:**
"Based on a typical application:
- Preparation: 1 week
- Configuration & Azure: 1 week
- Code migration: 2-3 weeks
- Testing & deployment: 1 week
- **Total: 5-6 weeks for a medium-sized application**

Of course, this varies based on your application's complexity."

---

## Section 4: Benefits Summary (5 minutes)

**What to Say:**
"Let me summarize what you gain from this modernization..."

### Security Benefits
- ✅ **No secrets in source control** - All secrets in Key Vault
- ✅ **Managed Identity** - No passwords for Azure resources
- ✅ **Audit trail** - Every secret access is logged
- ✅ **Easy rotation** - Update Key Vault, restart app, done

### Development Benefits
- ✅ **Type-safe configuration** - Compile-time checking
- ✅ **Environment separation** - Dev/Staging/Prod configs
- ✅ **Testability** - Dependency injection throughout
- ✅ **Modern tooling** - Better IDE support

### Operational Benefits
- ✅ **Faster deployments** - No config file edits
- ✅ **Simplified secrets management** - One place to rotate
- ✅ **Better logging** - Structured, integrated with Azure

**What to Say:**
"The biggest win is security - moving from 'secrets in files' to 'secrets in Key Vault' eliminates a major attack vector."

---

## Section 5: Q&A (5 minutes)

**What to Say:**
"I have time for questions. I may not know every .NET detail, but I can walk you through the playbooks or connect you with our team for deep technical discussions."

**Have ready:**
- FAQ Answers document (04-FAQ-Answers.md)
- Glossary (Glossary-DotNet-Terms.md)

**Common questions covered:**
- How long does it take?
- Can we do it incrementally?
- What if we can't migrate everything?
- Do we need to change the database schema?

---

## Closing

**What to Say:**
"Thank you for your time! The complete repository with the modernized app, migration playbooks, and all documentation is available at [repository link]. Feel free to explore it, and reach out if you have questions as you start your own modernization journey."

**What to Share:**
- Repository link
- Contact for technical questions
- Timeline for next steps (if applicable)

---

## Quick Reference During Demo

**If lost, remember:**
1. Show Web.config secrets (problem)
2. Show appsettings.json NO secrets (solution)
3. Show Key Vault in Azure Portal (where secrets live)
4. Show playbooks (how to migrate)
5. Emphasize security benefits

**Backup plan:**
- Have screenshots if live demo fails
- Can walk through code without running it
- Focus on concepts, not specific syntax
