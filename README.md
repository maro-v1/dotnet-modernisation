# UKHSA .NET Modernization Demo Package

**Complete reference implementation and migration guides for modernizing .NET Framework 4.8 applications to .NET 8**

---

## 🎯 Quick Start

**New here?** Start with [GETTING-STARTED.md](GETTING-STARTED.md) for a 5-minute orientation.

**Using Copilot for migration?** See [CopilotMigrationGuide.md](CopilotMigrationGuide.md) for guidance.

**Presenting the demo?** Go to [DemoGuide/](DemoGuide/) for presentation materials.

**Migrating an application?** Follow [MigrationPlaybooks/](MigrationPlaybooks/) step-by-step.

**Want to see modern patterns?** Explore [ModernizedApp/](ModernizedApp/) for working examples.

---

## What's in This Repository

This package provides everything needed to demonstrate and implement .NET modernization:

### 1. **LegacyMvcApp/** - The "Before" 🔴
Legacy .NET Framework 4.8 application demonstrating anti-patterns:
- Secrets in `Web.config` (committed to source control ❌)
- `ConfigurationManager` usage throughout
- SQL authentication with passwords in connection strings
- No dependency injection

**Purpose:** Shows the problems we're solving.

### 2. **ModernizedApp/** - The "After" ✅
Modern .NET 8 application showing best practices:
- Secrets in Azure Key Vault (accessed via Managed Identity)
- `IConfiguration` and Options pattern
- Passwordless database connections (Managed Identity)
- Built-in dependency injection throughout

**Purpose:** Shows the solution and serves as a working reference.

### 3. **MigrationPlaybooks/** - The "How" 📚
15 step-by-step guides (00-15) covering:
- **Phase 1 (00-03):** Assessment and setup
- **Phase 2 (04-08):** Configuration migration and Azure setup
- **Phase 3 (09-12):** Code migration
- **Phase 4 (13-15):** Testing, deployment, and maintenance

**Purpose:** Engineers follow these to migrate their own applications.

### 4. **DemoGuide/** - For Presenters 🎤
Complete presentation materials including:
- Detailed presentation script (60-minute demo)
- Talking points for explaining technical concepts
- FAQ with prepared answers
- Glossary explaining .NET terms simply

**Purpose:** Enables non-.NET experts to confidently present the demo.

---

## Repository Structure

```
ukhsa-dotnet-modernisation/
│
├── LegacyMvcApp/              # 🔴 Legacy .NET Framework 4.8 app (anti-patterns)
│   ├── Web.config             # ⚠️ Secrets in source control (the problem!)
│   ├── Global.asax.cs         # Old startup pattern
│   └── Controllers/           # Using ConfigurationManager
│
├── ModernizedApp/             # ✅ Modern .NET 8 app (best practices)
│   ├── Program.cs             # Modern hosting model
│   ├── appsettings.json       # Configuration structure (NO secrets)
│   ├── Models/Configuration/  # Strongly-typed options classes
│   ├── Services/              # With dependency injection
│   ├── Controllers/           # Using IConfiguration + IOptions
│   ├── Configuration/
│   │   └── KeyVaultSetup.md   # Azure Key Vault setup guide
│   └── README.md              # Detailed explanation of modern patterns
│
├── MigrationPlaybooks/        # 📚 Step-by-step migration guides
│   ├── 00-Overview.md
│   ├── 01-PreMigration-Assessment.md
│   ├── 02-Setup-Development-Environment.md
│   ├── 03-Create-New-DotNet8-Project.md
│   ├── 04-Migrate-Configuration.md
│   ├── 05-Setup-Azure-KeyVault.md
│   ├── 06-Configure-Managed-Identity.md
│   ├── 07-Migrate-Connection-Strings.md
│   ├── 08-Migrate-Azure-AD-Auth.md
│   ├── 09-Implement-Dependency-Injection.md
│   ├── 10-Migrate-Controllers.md
│   ├── 11-Migrate-Services-Logic.md
│   ├── 12-Update-Views.md
│   ├── 13-Testing-Modernized-App.md
│   ├── 14-Deploy-To-Azure.md
│   ├── 15-Secrets-Rotation-Procedures.md
│   ├── QuickReference-CommandCheatsheet.md
│   └── Troubleshooting-CommonIssues.md
│
├── DemoGuide/                 # 🎤 Presentation materials
│   ├── 00-Demo-Overview.md
│   ├── 01-Preparation-Checklist.md
│   ├── 02-Presentation-Script.md
│   ├── 03-Talking-Points.md
│   ├── 04-FAQ-Answers.md
│   └── Glossary-DotNet-Terms.md
│
├── CopilotMigrationGuide.md   # Copilot-assisted migration guide
├── README.md                  # This file
└── GETTING-STARTED.md         # Quick orientation guide
```

---

## Key Improvements: Legacy vs. Modern

| Aspect | Legacy (.NET Framework 4.8) | Modern (.NET 8) |
|--------|----------------------------|-----------------|
| **Secrets Storage** | Web.config in source control | Azure Key Vault |
| **Database Auth** | SQL auth (username/password) | Managed Identity (passwordless!) |
| **Configuration Access** | Static `ConfigurationManager` | Injected `IConfiguration` + Options |
| **Type Safety** | String keys (`AppSettings["Key"]`) | Strongly-typed classes |
| **Validation** | Runtime errors | Startup validation (fail fast) |
| **Environment Separation** | Manual Web.config transforms | Built-in environment support |
| **Secret Rotation** | Requires code deployment | Update Key Vault, restart app |
| **Audit Trail** | None | All Key Vault access logged |
| **Dependency Injection** | Manual or third-party (Ninject) | Built-in DI container |
| **Hosting** | Global.asax + Web.config | Simple Program.cs |

---

## Who Is This For?

### 👨‍💻 **For Engineers Migrating Applications**
- Start with **MigrationPlaybooks/00-Overview.md**
- Work through playbooks 01-15 systematically
- Reference **ModernizedApp/** for working code examples
- Use **QuickReference-CommandCheatsheet.md** for commands
- Consult **Troubleshooting-CommonIssues.md** when stuck

### 🎤 **For Presenters/Demonstrators**
- Start with **DemoGuide/00-Demo-Overview.md**
- Follow **DemoGuide/02-Presentation-Script.md** during demo
- Use **DemoGuide/03-Talking-Points.md** to explain concepts
- Reference **DemoGuide/04-FAQ-Answers.md** during Q&A
- Keep **DemoGuide/Glossary-DotNet-Terms.md** handy for terminology

### 👔 **For Managers/Decision Makers**
- Read **LegacyMvcApp/Web.config** to see the security problem
- Review **DemoGuide/03-Talking-Points.md** "Security & Secrets Management" section
- Check **MigrationPlaybooks/00-Overview.md** for timeline estimates
- Review **DemoGuide/04-FAQ-Answers.md** "Migration Planning" section for business case

### 🔍 **For Security Auditors**
- Review **LegacyMvcApp/Web.config** to see anti-patterns
- Examine **ModernizedApp/Configuration/KeyVaultSetup.md** for modern approach
- Check **MigrationPlaybooks/15-Secrets-Rotation-Procedures.md** for ongoing management
- See **DemoGuide/04-FAQ-Answers.md** "Compliance and Security" section

---

## The Security Problem (Why Modernize?)

**Legacy applications store secrets in files committed to source control:**

```xml
<!-- LegacyMvcApp/Web.config - ⚠️ Committed to Git! -->
<appSettings>
  <add key="ApiKey" value="secret-key-12345" />
</appSettings>

<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Server=...;User Id=admin;Password=MyPassword123!;" />
</connectionStrings>
```

**Problems:**
- ❌ Anyone with repository access sees production secrets
- ❌ Secrets in Git history forever (even after deletion)
- ❌ No audit trail of who accessed secrets
- ❌ Rotation requires code changes and redeployment
- ❌ Fails security audits and compliance

**Modern approach eliminates this:**

```json
// ModernizedApp/appsettings.json - ✅ Safe to commit!
{
  "ExternalApi": {
    "BaseUrl": "https://api.example.com",
    "Timeout": 30
    // ApiKey loaded from Key Vault at runtime
  }
}
```

```csharp
// Program.cs - Loads secrets from Azure Key Vault
builder.Configuration.AddAzureKeyVault(
    new Uri(keyVaultUri),
    new DefaultAzureCredential());  // Uses Managed Identity - no password!
```

**Benefits:**
- ✅ Zero secrets in source control
- ✅ Managed Identity eliminates passwords entirely
- ✅ All secret access logged to Azure Monitor
- ✅ Rotation without code changes
- ✅ Meets security audits and compliance
- ✅ Developer machines never have production secrets

---

## Migration Timeline

**Typical application (5-10 controllers, moderate complexity):**

- **Phase 1: Preparation** (1 week)
  - Assessment and inventory
  - Development environment setup
  - New project structure

- **Phase 2: Configuration & Azure** (1 week)
  - Configuration migration
  - Key Vault setup
  - Managed Identity configuration

- **Phase 3: Code Migration** (2-3 weeks)
  - Dependency injection implementation
  - Controller and service updates
  - Business logic migration

- **Phase 4: Testing & Deployment** (1 week)
  - Comprehensive testing
  - Azure deployment
  - Secrets rotation procedures

**Total: 5-6 weeks** for a medium application

---

## Quick Comparison Demo

**Want to see the difference immediately?**

1. **Open LegacyMvcApp/Web.config** - See secrets in plain text
2. **Open ModernizedApp/appsettings.json** - See NO secrets (safe to commit)
3. **Compare:**
   - `LegacyMvcApp/Global.asax.cs` vs. `ModernizedApp/Program.cs`
   - `LegacyMvcApp/Controllers/HomeController.cs` vs. `ModernizedApp/Controllers/HomeController.cs`

**The difference is dramatic - security, simplicity, and maintainability.**

---

## Running the Applications

### LegacyMvcApp (Reference Only)
```bash
# This is for reference - not meant to run in production
cd LegacyMvcApp
# Open in Visual Studio 2019+ with .NET Framework 4.8
```

**Purpose:** Study the anti-patterns in Web.config and controllers.

### ModernizedApp (.NET 8)
```bash
cd ModernizedApp

# Initialize User Secrets for local development
dotnet user-secrets init

# Add development secrets (never committed)
dotnet user-secrets set "ExternalApi:ApiKey" "your-dev-api-key"

# Run the application
dotnet run

# Open: https://localhost:5001
```

**See full setup instructions in [ModernizedApp/README.md](ModernizedApp/README.md)**

---

## Resources and Documentation

### Microsoft Learn
- [ASP.NET Core Configuration](https://learn.microsoft.com/aspnet/core/fundamentals/configuration/)
- [Options Pattern](https://learn.microsoft.com/aspnet/core/fundamentals/configuration/options)
- [Azure Key Vault Configuration Provider](https://learn.microsoft.com/aspnet/core/security/key-vault-configuration)
- [Managed Identities](https://learn.microsoft.com/azure/active-directory/managed-identities-azure-resources/overview)
- [Dependency Injection](https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection)

### Within This Repository
- [ModernizedApp/README.md](ModernizedApp/README.md) - Detailed explanation of modern patterns
- [ModernizedApp/Configuration/KeyVaultSetup.md](ModernizedApp/Configuration/KeyVaultSetup.md) - Azure Key Vault setup
- [MigrationPlaybooks/QuickReference-CommandCheatsheet.md](MigrationPlaybooks/QuickReference-CommandCheatsheet.md) - Command reference
- [MigrationPlaybooks/Troubleshooting-CommonIssues.md](MigrationPlaybooks/Troubleshooting-CommonIssues.md) - Common problems and solutions

---

## Success Stories

**What you'll achieve after migration:**

✅ **Security** - Zero secrets in source control
✅ **Compliance** - Audit trails for all secret access
✅ **Operational Efficiency** - Rotate secrets without code changes
✅ **Developer Experience** - Type-safe configuration, easy testing
✅ **Maintenance** - Simplified deployment, environment separation
✅ **Future-Ready** - Access to modern .NET features and performance

---

## Getting Help

### During Migration
- Check [MigrationPlaybooks/Troubleshooting-CommonIssues.md](MigrationPlaybooks/Troubleshooting-CommonIssues.md)
- Reference the relevant playbook's "Common Issues" section
- Review [ModernizedApp/](ModernizedApp/) for working examples
- Consult Microsoft documentation (links above)

### For Presentations
- Follow [DemoGuide/02-Presentation-Script.md](DemoGuide/02-Presentation-Script.md)
- Use [DemoGuide/04-FAQ-Answers.md](DemoGuide/04-FAQ-Answers.md) for Q&A
- Reference [DemoGuide/Glossary-DotNet-Terms.md](DemoGuide/Glossary-DotNet-Terms.md) for terminology

### For Technical Questions
- UKHSA Modernization Team
- Microsoft Azure Support
- .NET Community Forums

---

## Contributing

This repository is maintained by the UKHSA modernization team. For:
- **Bug reports:** Issues with code examples
- **Documentation improvements:** Clarity, completeness
- **Playbook feedback:** Steps that could be clearer

Please contact the team through internal channels.

---

## License

Internal UKHSA resource for educational and reference purposes.

---

## Summary: The Modernization Value Proposition

**The Problem:**
Legacy .NET Framework 4.8 applications store secrets in Web.config files committed to source control. This creates significant security risks, operational challenges, and compliance concerns.

**The Solution:**
Modern .NET 8 applications use Azure Key Vault for secrets, Managed Identity for passwordless authentication, and strongly-typed configuration. This eliminates security risks while improving operational efficiency.

**This Repository Provides:**
- Working examples of both approaches (LegacyMvcApp vs. ModernizedApp)
- 15 detailed migration playbooks guiding you step-by-step
- Complete presentation materials for demonstrating the modernization
- Reference documentation, troubleshooting guides, and quick references

**The Result:**
Secure, maintainable, modern applications that meet compliance requirements and are ready for the future.

---

**Ready to start?** Head to [GETTING-STARTED.md](GETTING-STARTED.md) for your next steps.
