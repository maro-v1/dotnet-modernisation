# Migration Playbooks Overview

Welcome to the UKHSA .NET Modernization Migration Playbooks. These guides will walk you through migrating a legacy .NET Framework 4.8 application to modern .NET 8.

## What You'll Achieve

By following these playbooks, you will:

- ✅ **Eliminate secrets from source control** - Move to Azure Key Vault
- ✅ **Implement passwordless authentication** - Use Managed Identity for Azure resources
- ✅ **Modernize configuration** - Replace Web.config with appsettings.json + Options pattern
- ✅ **Adopt dependency injection** - Use built-in DI container
- ✅ **Simplify application structure** - Modern hosting model (Program.cs)
- ✅ **Improve security** - Follow current best practices
- ✅ **Enable environment-specific configuration** - Development, Staging, Production
- ✅ **Implement structured logging** - ILogger with proper log levels

## Who These Playbooks Are For

- **Backend Engineers** migrating UKHSA applications from .NET Framework to .NET 8
- **DevOps Engineers** setting up CI/CD for modern .NET applications
- **Team Leads** planning modernization efforts
- **Anyone** who needs step-by-step guidance for .NET migration

## How to Use These Playbooks

### Step-by-Step Approach

These playbooks are designed to be followed **in order**:

1. **Read** the entire playbook before starting
2. **Complete prerequisites** listed at the top
3. **Follow numbered steps** exactly as written
4. **Verify** your work at each checkpoint
5. **Troubleshoot** using the "Common Issues" section if problems arise
6. **Move to the next playbook** only after completing current one

### Time Estimates

Each playbook includes an estimated time to complete. These are rough guides:

- **Quick** (< 30 min): Setup tasks, simple configurations
- **Medium** (1-2 hours): Code migrations, testing
- **Long** (2-4 hours): Complex migrations, Azure resource setup

**Total Migration Time:** Approximately 18-27 hours for a typical application, spread over 1-2 weeks.

### Playbook Structure

Each playbook follows this format:

```
# Playbook XX: Title

## Objective
What you'll accomplish in this playbook

## Prerequisites
- ✅ What must be completed first
- ✅ Required tools or access

## Estimated Time
How long this typically takes

## Steps
Detailed, numbered instructions with code examples

## Verification
How to confirm you completed the steps correctly

## Common Issues
Troubleshooting guide for typical problems

## Next Steps
What playbook comes next
```

## Migration Playbooks Index

### Phase 1: Preparation (Playbooks 00-03)

| Playbook | Title | Time | Description |
|----------|-------|------|-------------|
| 00 | Overview | 15 min | You are here - understanding the migration process |
| 01 | Pre-Migration Assessment | 1-2 hours | Inventory your application's configuration and dependencies |
| 02 | Setup Development Environment | 30-60 min | Install tools and prepare your development machine |
| 03 | Create New .NET 8 Project | 30-45 min | Create the new modern project structure |

### Phase 2: Configuration & Azure Setup (Playbooks 04-08)

| Playbook | Title | Time | Description |
|----------|-------|------|-------------|
| 04 | Migrate Configuration | 1-2 hours | Move from Web.config to appsettings.json |
| 05 | Setup Azure Key Vault | 1 hour | Create Key Vault and store secrets |
| 06 | Configure Managed Identity | 30-45 min | Enable passwordless authentication |
| 07 | Migrate Connection Strings | 45 min | Update database connections to use Managed Identity |
| 08 | Migrate Azure AD Authentication | 1-2 hours | Update authentication to use Microsoft.Identity.Web |

### Phase 3: Code Migration (Playbooks 09-12)

| Playbook | Title | Time | Description |
|----------|-------|------|-------------|
| 09 | Implement Dependency Injection | 2-3 hours | Replace manual instantiation with DI |
| 10 | Migrate Controllers | 1-2 hours | Update controllers to use IConfiguration and DI |
| 11 | Migrate Services & Business Logic | 2-4 hours | Move business logic to injected services |
| 12 | Update Views | 30-60 min | Minimal changes needed for views |

### Phase 4: Testing & Deployment (Playbooks 13-15)

| Playbook | Title | Time | Description |
|----------|-------|------|-------------|
| 13 | Testing Modernized Application | 2-3 hours | Comprehensive testing guide |
| 14 | Deploy to Azure | 1-2 hours | Deploy and configure in Azure |
| 15 | Secrets Rotation Procedures | 1 hour | Setup ongoing secret management |

### Phase 5: Frontend Modernization (Playbook 16)

| Playbook | Title | Time | Description |
|----------|-------|------|-------------|
| 16 | Frontend Asset Modernization | 2-3 hours | Replace BundleConfig.cs + NuGet Bootstrap/jQuery with npm + Webpack 5 + Bootstrap 5 |

### Reference Materials

| Document | Purpose |
|----------|---------|
| QuickReference-CommandCheatsheet | Common commands for .NET CLI and Azure CLI |
| Troubleshooting-CommonIssues | Solutions to frequent problems |

## Prerequisites for All Playbooks

Before starting any migration work, ensure you have:

### Required Knowledge
- ✅ Basic understanding of C# and ASP.NET
- ✅ Familiarity with your current application's functionality
- ✅ Basic understanding of Azure (or willingness to learn)

### Required Access
- ✅ Source code repository access (read/write)
- ✅ Azure subscription (Contributor or Owner role)
- ✅ Access to current production configuration values
- ✅ Permissions to create Azure resources (Key Vault, App Service, etc.)

### Required Tools
- ✅ .NET 8 SDK installed
- ✅ Visual Studio 2022 or VS Code
- ✅ Azure CLI installed and authenticated
- ✅ Git for source control

See **Playbook 02** for detailed tool installation instructions.

## Migration Strategy

### Big Bang vs. Incremental

These playbooks support two strategies:

**1. Big Bang Migration** (Recommended for smaller apps)
- Create completely new .NET 8 project
- Migrate all code at once
- Test thoroughly
- Switch over production

**2. Incremental Migration** (For larger applications)
- Run both .NET Framework and .NET 8 apps side-by-side
- Migrate features one at a time
- Gradually move traffic to new app
- Decommission old app when complete

**These playbooks follow the Big Bang approach** but can be adapted for incremental migration.

### What Gets Migrated?

**Code that needs changes:**
- ✅ Application startup (Global.asax → Program.cs)
- ✅ Configuration access (ConfigurationManager → IConfiguration)
- ✅ Dependency management (manual → built-in DI)
- ✅ Controllers (update to use DI)
- ✅ Services (add interfaces, use DI)
- ✅ Authentication (update to Microsoft.Identity.Web)
- ✅ Frontend assets (BundleConfig.cs → npm + Webpack + wwwroot/dist/)

**Code that stays mostly the same:**
- ✅ Domain models (Patient, Order, etc.)
- ✅ Business logic rules
- ✅ Views (Razor files - minimal changes)
- ✅ Database schema

**Infrastructure that changes:**
- ✅ Configuration files (Web.config → appsettings.json)
- ✅ Secret storage (config files → Azure Key Vault)
- ✅ Connection strings (passwords → Managed Identity)
- ✅ Hosting (IIS → App Service with modern runtime)

## Success Criteria

You'll know your migration is successful when:

- ✅ **Application runs on .NET 8** - dotnet --version shows 8.0+
- ✅ **No secrets in source control** - All secrets in Key Vault
- ✅ **Tests pass** - All existing functionality works
- ✅ **Managed Identity configured** - Database connections use no passwords
- ✅ **Environment configuration works** - Different settings for Dev/Staging/Prod
- ✅ **Deployments work** - Application deploys and runs in Azure
- ✅ **Monitoring works** - Logs and metrics flow to Application Insights

## Getting Help

### During Migration

If you get stuck:
1. Check the **Common Issues** section in the playbook
2. Refer to **Troubleshooting-CommonIssues.md** for solutions
3. Review the **ModernizedApp/** code for working examples
4. Consult Microsoft documentation (links provided in each playbook)

### For Presenters

If you're presenting this demo to engineers:
1. Review **DemoGuide/** for presentation materials
2. Use **Glossary-DotNet-Terms.md** for term definitions
3. Reference **FAQ-Answers.md** for common questions

### Contact

For issues with these playbooks:
- Open an issue in the repository
- Contact the UKHSA Modernization Team

## Let's Begin!

Ready to start? Head to **Playbook 01: Pre-Migration Assessment** to begin your modernization journey.

**Important:** Don't skip ahead! Each playbook builds on the previous one. Following them in order will save you time and prevent issues.

Good luck! 🚀
