# GitHub Copilot-Guided .NET Modernisation Guide

**Migrate your .NET Framework 4.8 application to .NET 8 using GitHub Copilot — no .NET expertise required.**

This guide provides copy-paste-ready prompts you can fire directly into GitHub Copilot Chat (or Agent Mode) in VS Code. Each prompt is designed to analyse, explain, and progressively transform the `LegacyMvcApp/` codebase into a modern .NET 8 application, using `ModernizedApp/` as a reference target.

---

## Prerequisites

- **VS Code** with the [GitHub Copilot](https://marketplace.visualstudio.com/items?itemName=GitHub.copilot) and [GitHub Copilot Chat](https://marketplace.visualstudio.com/items?itemName=GitHub.copilot-chat) extensions installed
- This repository open as your workspace in VS Code
- .NET 8 SDK installed ([download](https://dotnet.microsoft.com/download/dotnet/8.0))

## How to Use This Guide

1. **Open Copilot Chat** in VS Code (click the chat icon in the sidebar or press `Ctrl+Shift+I` / `Cmd+Shift+I`)
2. **Copy a prompt** from this guide and paste it into the chat input
3. **Review the response**, then move to the next prompt
4. **Work through prompts in order** — each builds on the previous

### Copilot Modes

This guide uses two modes:

| Mode | When to Use | How to Activate |
|------|-------------|-----------------|
| **Copilot Chat** | Analysis, explanation, single-file generation | Default — just type in the chat panel |
| **Agent Mode** | Multi-file creation/editing, project scaffolding | Select "Agent" from the mode dropdown at the top of the chat panel |

Each prompt below is marked with its recommended mode. When **Agent Mode** is recommended, Copilot will directly create and edit files in your workspace — review changes before accepting.

> **Tip: Granularity** — Every prompt in this guide can be broken into smaller, more specific sub-prompts if you want finer control. For example, instead of migrating all controllers in one prompt, you can ask Copilot to migrate `HomeController` first, review it, then migrate `DataController` separately. Adjust to your comfort level.

---

## Phase 1: Analysis & Understanding

*Goal: Understand what you're working with before changing anything.*

---

### Prompt 1 — Codebase Overview

**Mode:** Copilot Chat

```
@workspace Analyse the LegacyMvcApp/ directory. I'm not familiar with .NET. For each file, explain:
1. What the file does and its role in the application
2. Which .NET Framework 4.8 patterns it uses
3. Why those patterns are considered outdated or problematic

Pay special attention to:
- Global.asax.cs (application startup)
- LegacyMvcApp.csproj (project configuration)
- Controllers/DataController.cs (how it accesses configuration)
- Controllers/HomeController.cs

Explain it in terms a developer who has never worked with .NET would understand.
```

**What to check after:**
- You should get a clear explanation of every file's purpose
- You should understand why `Global.asax` is the old startup mechanism
- You should see `ConfigurationManager` called out as an anti-pattern

---

### Prompt 2 — Dependency Audit

**Mode:** Copilot Chat

```
@workspace Look at #file:LegacyMvcApp/packages.config and #file:LegacyMvcApp/LegacyMvcApp.csproj.

Create a table mapping each NuGet package used in the legacy app to its modern .NET 8 equivalent. For each package include:
- Legacy package name and version
- Modern .NET 8 replacement package and version
- What changed (API differences, namespace changes, breaking changes)
- Whether it's built-in to .NET 8 (no separate package needed)

Also check #file:ModernizedApp/ModernizedApp.csproj to confirm what the reference implementation uses.
```

**What to check after:**
- A clear mapping table (e.g., `EntityFramework 6.4.4` → `Microsoft.EntityFrameworkCore.SqlServer 8.x`)
- Identification of packages that are now built-in (e.g., dependency injection)
- Confirmation that `Microsoft.AspNet.Mvc 5.2.9` is replaced by the built-in ASP.NET Core MVC in .NET 8

---

### Prompt 3 — Security Anti-Pattern Scan

**Mode:** Copilot Chat

```
@workspace Search the entire LegacyMvcApp/ directory for security anti-patterns. Specifically find:

1. Every usage of ConfigurationManager.AppSettings and ConfigurationManager.ConnectionStrings
2. Any hardcoded credentials, API keys, or connection strings
3. Any place where sensitive configuration values are logged or exposed
4. Any missing input validation or authorization gaps

For each finding, explain:
- The file and line where it occurs
- What the security risk is
- How the modern .NET 8 approach eliminates this risk

Reference #file:ModernizedApp/Controllers/DataController.cs and #file:ModernizedApp/Services/DataService.cs to show the secure alternative.
```

**What to check after:**
- A list of all `ConfigurationManager` calls in `DataController.cs` and `Global.asax.cs`
- The logging anti-pattern in `Global.asax.cs` (logging Azure AD tenant, SFTP host at startup) flagged
- Clear explanation of how `IOptions<T>` and Key Vault solve each problem

---

### Prompt 4 — Architecture Comparison

**Mode:** Copilot Chat

```
@workspace Compare the architecture of LegacyMvcApp/ with ModernizedApp/ side by side. I want to understand the full architectural shift. Compare:

1. **Startup**: #file:LegacyMvcApp/Global.asax.cs vs #file:ModernizedApp/Program.cs
2. **Configuration**: ConfigurationManager pattern vs IConfiguration + IOptions pattern
3. **Dependency Injection**: No DI in legacy vs built-in DI in modern
4. **Controllers**: #file:LegacyMvcApp/Controllers/DataController.cs vs #file:ModernizedApp/Controllers/DataController.cs
5. **Services**: No service layer in legacy vs #file:ModernizedApp/Services/DataService.cs
6. **Project file**: #file:LegacyMvcApp/LegacyMvcApp.csproj vs #file:ModernizedApp/ModernizedApp.csproj

For each comparison, explain what changed and WHY the modern approach is better.
Present this as a before/after comparison that I can use to understand the migration path.
```

**What to check after:**
- A clear before/after for each architectural area
- Understanding that `Global.asax` → `Program.cs` is the biggest structural change
- Understanding that the service layer (`IDataService`/`DataService`) is a new addition that extracts logic from controllers

---

### Prompt 5 — Migration Risk Assessment

**Mode:** Copilot Chat

```
@workspace Based on your analysis of LegacyMvcApp/, identify the migration risks and challenges for converting this application to .NET 8. Consider:

1. Breaking API changes between .NET Framework 4.8 and .NET 8
2. Removed APIs (System.Web, ConfigurationManager, etc.)
3. NuGet packages that may not have .NET 8 equivalents
4. Razor view syntax differences between MVC 5 and ASP.NET Core MVC
5. Any patterns in the legacy code that don't have a 1:1 mapping in .NET 8

Rate each risk as Low/Medium/High and suggest the migration strategy for each.
Also identify what will be EASY to migrate (e.g., the Patient model, which barely changes).
```

**What to check after:**
- `System.Web` namespace removal flagged as a key breaking change
- `ConfigurationManager` removal identified
- `Patient.cs` model identified as low-risk (minimal changes)
- View migration flagged as moderate risk (different tag helper syntax)

---

## Phase 2: Project Scaffolding

*Goal: Create the new .NET 8 project structure — the empty shell you'll migrate code into.*

---

### Prompt 6 — Create the .NET 8 Project File

**Mode:** Copilot Chat (or **Agent Mode** to have Copilot create the file directly)

```
@workspace I need to create a new .NET 8 project to replace the legacy app. Using #file:ModernizedApp/ModernizedApp.csproj as a reference, generate a new .csproj file for my migrated application.

The project should:
- Target .NET 8 (net8.0)
- Enable nullable reference types
- Include NuGet packages for: Azure Key Vault, Azure Identity, Entity Framework Core (SQL Server), Microsoft Identity Web (for Azure AD auth), and Polly (for HTTP retry policies)
- Use the modern SDK-style project format

Explain each NuGet package — what it does and why it's needed.
Output the complete .csproj file content.
```

**What to check after:**
- A clean SDK-style `.csproj` file (much shorter than the legacy one)
- `<TargetFramework>net8.0</TargetFramework>` present
- All required `PackageReference` elements included
- No references to old .NET Framework assemblies

> **Agent Mode alternative:** If using Agent Mode, ask Copilot to create the file directly in a new directory (e.g., `MigratedApp/MigratedApp.csproj`).

---

### Prompt 7 — Generate Program.cs (Application Entry Point)

**Mode:** Agent Mode recommended (creates the file directly)

```
@workspace Create a Program.cs file for my new .NET 8 application that replaces #file:LegacyMvcApp/Global.asax.cs. Use #file:ModernizedApp/Program.cs as a reference for the patterns to follow.

The Program.cs should include:
1. Configuration setup — loading from appsettings.json, environment-specific files, User Secrets (development), and Azure Key Vault (production)
2. Strongly-typed options registration for: AzureAdOptions, DatabaseOptions, SftpOptions, ExternalApiOptions — with startup validation using ValidateDataAnnotations
3. Azure AD authentication via Microsoft.Identity.Web
4. Dependency injection — register IDataService as scoped
5. HttpClient factory with Polly retry policies for external API calls
6. MVC and Razor Pages setup
7. Middleware pipeline — exception handling, HTTPS redirection, static files, authentication, authorization, routing

Add comments explaining each section — assume the reader is not familiar with .NET.
Map each section back to what it replaces in the legacy Global.asax.cs.
```

**What to check after:**
- A complete `Program.cs` with all sections present
- `builder.Configuration.AddAzureKeyVault(...)` in a production check
- `builder.Services.Configure<T>(...)` for each options class
- `builder.Services.AddScoped<IDataService, DataService>()`
- Middleware pipeline in the correct order
- Comments explaining why each section exists

---

### Prompt 8 — Create Configuration Options Classes

**Mode:** Agent Mode recommended (creates multiple files)

```
@workspace Create strongly-typed configuration classes for my .NET 8 application. These replace the scattered ConfigurationManager.AppSettings calls found in #file:LegacyMvcApp/Controllers/DataController.cs and #file:LegacyMvcApp/Global.asax.cs.

Use the ModernizedApp/Models/Configuration/ files as reference:
- #file:ModernizedApp/Models/Configuration/AzureAdOptions.cs
- #file:ModernizedApp/Models/Configuration/DatabaseOptions.cs
- #file:ModernizedApp/Models/Configuration/ExternalApiOptions.cs
- #file:ModernizedApp/Models/Configuration/SftpOptions.cs

Create four classes in a Models/Configuration/ folder:

1. **AzureAdOptions** — maps to AzureAD:ClientId, AzureAD:TenantId, AzureAD:Domain, AzureAD:ClientSecret from the legacy config
2. **DatabaseOptions** — maps to MainDatabase and ArchiveDatabase connection strings (modern: use Managed Identity, no password)
3. **ExternalApiOptions** — maps to ExternalLab:ApiUrl and ExternalLab:ApiKey
4. **SftpOptions** — maps to Sftp:Host, Sftp:Port, Sftp:Username, Sftp:Password

Each class should:
- Use [Required] attributes on mandatory fields
- Use [Range] where appropriate (ports, timeouts, retries)
- Include XML comments explaining what each property maps to from the legacy config
- Mark secret properties (passwords, keys) with a comment noting they come from Key Vault
```

**What to check after:**
- Four files created in `Models/Configuration/`
- `[Required]` on essential properties
- Comments indicating which properties are secrets (loaded from Key Vault)
- Properties match the configuration keys used in the legacy `DataController.cs`

---

### Prompt 9 — Generate appsettings.json

**Mode:** Copilot Chat

```
@workspace Generate appsettings.json and appsettings.Development.json files for my .NET 8 application.

Based on the configuration keys used in #file:LegacyMvcApp/Controllers/DataController.cs and #file:LegacyMvcApp/Global.asax.cs, create a configuration structure that:

1. Contains ONLY non-secret values (URLs, timeouts, retry counts, ports)
2. Has placeholder comments showing where secrets will come from Key Vault at runtime
3. Uses proper section nesting that matches the Options classes (AzureAd, Database, Sftp, ExternalApi)
4. Includes a Logging section with appropriate log levels
5. Includes a KeyVaultUri placeholder for production

The appsettings.Development.json should override values appropriate for local development.

IMPORTANT: No passwords, API keys, connection strings with credentials, or any secrets should appear in these files. Add a comment at the top explaining that secrets come from User Secrets (local) or Key Vault (production).
```

**What to check after:**
- No secrets anywhere in the JSON files
- Section names match the Options classes (`AzureAd`, `Database`, `Sftp`, `ExternalApi`)
- Comments or placeholder values indicating where secrets come from
- `appsettings.Development.json` has development-appropriate overrides (e.g., `"DetailedErrors": true`)

---

## Phase 3: Code Migration

*Goal: Migrate the actual application code — services, controllers, views, and models.*

---

### Prompt 10 — Create Service Interface

**Mode:** Copilot Chat (or Agent Mode to create the file)

```
@workspace Looking at #file:LegacyMvcApp/Controllers/DataController.cs, this controller does everything inline — it accesses configuration, builds connection strings, handles SFTP credentials, and returns results.

In modern .NET 8, we extract this logic into a service layer. Using #file:ModernizedApp/Services/IDataService.cs as a reference, create an IDataService interface that:

1. Defines a method for each operation the legacy DataController performs:
   - Getting patient data from the database
   - Calling the external lab API
   - Testing the SFTP connection
   - Retrieving sanitised configuration info
2. Uses async Task<T> return types
3. Includes XML comments explaining each method

Place this in a Services/ folder. Explain why separating the interface from the implementation enables easier testing and loose coupling.
```

**What to check after:**
- An `IDataService.cs` file with async method signatures
- Methods covering all functionality currently inline in `DataController`
- Return types that make sense (e.g., `Task<List<Patient>>`, `Task<string>`, `Task<bool>`)

---

### Prompt 11 — Implement the Service

**Mode:** Agent Mode recommended (creates the implementation file)

```
@workspace Create a DataService class that implements the IDataService interface I just defined. This service replaces the inline logic from #file:LegacyMvcApp/Controllers/DataController.cs.

Use #file:ModernizedApp/Services/DataService.cs as a reference for the patterns to follow.

The DataService should:
1. Accept dependencies via constructor injection: ILogger<DataService>, IOptions<DatabaseOptions>, IOptions<SftpOptions>, IOptions<ExternalApiOptions>, HttpClient
2. Access configuration ONLY through IOptions<T> — NEVER use ConfigurationManager
3. Use structured logging (ILogger) — NEVER log secrets, passwords, or API keys
4. Implement each method with proper async/await and try/catch error handling
5. Use the injected HttpClient for external API calls (configured with Polly retry policies in Program.cs)
6. Include the SanitizeConnectionString helper method from the legacy DataController

Map each piece of legacy code to its modern equivalent with comments showing the before/after.
```

**What to check after:**
- Constructor takes all five dependencies
- No `ConfigurationManager` references anywhere
- `_logger.LogInformation(...)` used instead of `System.Diagnostics.Trace`
- API keys and passwords never appear in log statements
- Async/await used throughout
- `HttpClient` used properly (no `new HttpClient()`)

---

### Prompt 12 — Migrate Controllers

**Mode:** Agent Mode recommended (edits multiple files)

```
@workspace Migrate both legacy controllers to modern .NET 8 patterns.

**HomeController**: Migrate #file:LegacyMvcApp/Controllers/HomeController.cs using #file:ModernizedApp/Controllers/HomeController.cs as reference.
Changes needed:
- Add constructor injection for ILogger<HomeController> and IDataService
- Change namespace from LegacyMvcApp.Controllers to the new project namespace
- Change base class from System.Web.Mvc.Controller to Microsoft.AspNetCore.Mvc.Controller
- Make Index action async (Task<IActionResult>) to fetch patient data from the service
- Replace ActionResult with IActionResult
- Add proper error handling and logging

**DataController**: Migrate #file:LegacyMvcApp/Controllers/DataController.cs using #file:ModernizedApp/Controllers/DataController.cs as reference.
Changes needed:
- Add constructor injection for ILogger, IConfiguration, IOptions<DatabaseOptions>, IOptions<ExternalApiOptions>, IDataService
- Remove ALL ConfigurationManager calls — replace with IOptions<T> or service calls
- Make actions async where they call the service
- Remove inline business logic (now handled by DataService)
- Ensure no secrets are exposed in responses
- Replace System.Web.Mvc attributes with Microsoft.AspNetCore.Mvc equivalents

For both controllers, add comments explaining what changed and why.
```

**What to check after:**
- Zero references to `System.Web.Mvc` — all replaced with `Microsoft.AspNetCore.Mvc`
- Zero references to `ConfigurationManager`
- Constructor injection in both controllers
- Async actions that delegate to `IDataService`
- `ILogger` used for logging

---

### Prompt 13 — Migrate Views

**Mode:** Agent Mode recommended (edits multiple files)

```
@workspace Migrate the Razor views from MVC 5 (.NET Framework) to ASP.NET Core (.NET 8) syntax.

Migrate these views using their ModernizedApp equivalents as reference:

1. **_Layout.cshtml**: #file:LegacyMvcApp/Views/Shared/_Layout.cshtml → use #file:ModernizedApp/Views/Shared/_Layout.cshtml as reference
   - Replace @Styles.Render/@Scripts.Render with standard <link>/<script> tags or tag helpers
   - Update any @Html helpers to use Tag Helpers where appropriate
   - Add @RenderSection("Scripts", required: false) if not present

2. **Index.cshtml**: #file:LegacyMvcApp/Views/Home/Index.cshtml → use #file:ModernizedApp/Views/Home/Index.cshtml as reference
   - Update the model/ViewBag usage for the new async data
   - Add @model directive if the view accepts a typed model (List<Patient>)

3. **_ViewStart.cshtml**: #file:LegacyMvcApp/Views/_ViewStart.cshtml — minimal changes needed

4. **Create _ViewImports.cshtml** (NEW file — doesn't exist in legacy):
   - Add @using directives for the project namespace and models
   - Add @addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers

Explain what Tag Helpers are and why they replace @Html helpers.
```

**What to check after:**
- A new `_ViewImports.cshtml` file exists
- `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers` is present in `_ViewImports.cshtml`
- No `@Styles.Render` or `@Scripts.Render` calls remain
- Layout references updated if necessary
- No `System.Web.Mvc` references in views

---

### Prompt 14 — Migrate Models

**Mode:** Copilot Chat

```
@workspace Migrate #file:LegacyMvcApp/Models/Patient.cs to .NET 8 conventions.

Compare with #file:ModernizedApp/Models/Patient.cs and update:
1. Enable nullable reference types (add ? to optional string properties, or initialise them)
2. Update the namespace to match the new project
3. Keep the DataAnnotations ([Required], [StringLength], etc.) — they work the same in .NET 8
4. Add an Email property if it doesn't exist (the ModernizedApp has one)

This should be a minimal change — domain models are mostly portable between .NET Framework and .NET 8. Explain why this is the case.
```

**What to check after:**
- Nullable annotations added (e.g., `string?` or `= string.Empty` initialisers)
- Namespace updated
- DataAnnotation attributes preserved
- Patient model compiles cleanly with `<Nullable>enable</Nullable>`

---

### Prompt 15 — Add Azure AD Authentication

**Mode:** Copilot Chat

```
@workspace Looking at #file:ModernizedApp/Program.cs, explain how Azure AD authentication is configured in modern .NET 8, and help me set it up in my migrated application.

Specifically:
1. How does Microsoft.Identity.Web simplify Azure AD integration compared to legacy OWIN-based auth?
2. What configuration does the AzureAd section in appsettings.json need?
3. How does the authentication middleware pipeline work (UseAuthentication, UseAuthorization)?
4. How do I protect specific controllers or actions with [Authorize]?
5. How does the ClientSecret get loaded securely from Key Vault (not from appsettings.json)?

Provide the code I need to add to Program.cs for authentication setup, and show me how to add [Authorize] to a controller.
```

**What to check after:**
- Understanding of `AddMicrosoftIdentityWebApp` in `Program.cs`
- `UseAuthentication()` and `UseAuthorization()` in the middleware pipeline (in correct order)
- `AzureAd` section structure for `appsettings.json`
- Understanding that `ClientSecret` comes from Key Vault, not config files

---

### Prompt 16 — Configure HttpClient Factory with Retry Policies

**Mode:** Copilot Chat

```
@workspace In the legacy app, HTTP calls to external APIs would typically use new HttpClient() directly. In modern .NET 8, we use the HttpClient factory pattern with Polly for resilience.

Looking at how #file:ModernizedApp/Program.cs configures this, explain:
1. What is IHttpClientFactory and why does it exist?
2. What problem does "new HttpClient()" cause (socket exhaustion)?
3. How does AddHttpClient<IDataService, DataService>() work?
4. What does the Polly retry policy do (AddTransientHttpErrorPolicy)?
5. How does the DataService receive the configured HttpClient via constructor injection?

Provide the exact code I need in Program.cs and the DataService constructor.
```

**What to check after:**
- Understanding of why `new HttpClient()` is an anti-pattern
- `AddHttpClient<IDataService, DataService>()` in `Program.cs`
- Polly policy with exponential backoff configured
- `DataService` constructor accepts `HttpClient` (not `IHttpClientFactory`)

---

## Phase 4: Security & Azure Integration

*Goal: Wire up cloud-native security — Key Vault, Managed Identity, and a final security review.*

---

### Prompt 17 — Azure Key Vault Integration

**Mode:** Copilot Chat

```
@workspace Help me understand and implement Azure Key Vault integration for my migrated .NET 8 app.

Using #file:ModernizedApp/Program.cs as reference, explain:
1. What is Azure Key Vault and why do we use it instead of Web.config for secrets?
2. What is DefaultAzureCredential and how does it work in different environments (local dev vs Azure)?
3. How does the Key Vault configuration provider map Key Vault secret names to configuration keys (the -- to : convention)?
4. What secrets from the legacy app should be stored in Key Vault? (List them based on what you found in LegacyMvcApp/)
5. How do I set this up locally for development using User Secrets as a fallback?

Provide:
- The code for Program.cs to add Key Vault as a configuration source
- A list of secrets to create in Key Vault with their naming convention
- Instructions for setting up User Secrets for local development (dotnet user-secrets commands)
```

**What to check after:**
- Key Vault provider added to `Program.cs` with environment check (`IsProduction()`)
- `DefaultAzureCredential` used (not explicit keys/passwords)
- A clear list of secrets to store in Key Vault (AzureAd:ClientSecret, Sftp:Password, ExternalApi:ApiKey, database connection string)
- Key Vault naming convention explained (`--` replaces `:`)
- `dotnet user-secrets set` commands for local development

---

### Prompt 18 — Managed Identity for Database

**Mode:** Copilot Chat

```
@workspace The legacy app in LegacyMvcApp/ uses SQL authentication with a username and password embedded in the connection string (from Web.config). In modern .NET 8, we use Azure Managed Identity for passwordless database access.

Using #file:ModernizedApp/Models/Configuration/DatabaseOptions.cs as reference, explain:
1. What is Managed Identity and how does it replace SQL username/password authentication?
2. What does a Managed Identity connection string look like vs the legacy one?
3. How does Entity Framework Core use this connection string?
4. What Azure configuration is needed (App Service identity, SQL Server AAD admin, etc.)?
5. How do I test this locally during development?

Show me:
- The modern connection string format (with Authentication=Active Directory Managed Identity)
- How DatabaseOptions.cs handles this
- What to put in appsettings.json vs Key Vault for the connection string
```

**What to check after:**
- Understanding that Managed Identity = no password in connection string
- Modern connection string format: `Server=...;Database=...;Authentication=Active Directory Managed Identity;`
- Understanding of Azure setup requirements (enable identity on App Service, add as SQL AAD admin)
- Local development fallback strategy (User Secrets or Azure CLI credential)

---

### Prompt 19 — Security Audit of Migrated Code

**Mode:** Copilot Chat

```
@workspace Perform a security audit of my migrated .NET 8 application. Check for:

1. **Secrets in source code** — any hardcoded passwords, API keys, or connection strings in .cs, .json, or .cshtml files
2. **Secrets in logs** — any logging statements that could expose credentials (check ILogger calls)
3. **Missing authorization** — controllers or actions that should have [Authorize] but don't
4. **Missing input validation** — any user input that isn't validated
5. **HTTPS enforcement** — is UseHttpsRedirection() configured?
6. **HSTS** — is UseHsts() configured for production?
7. **Error handling** — are detailed errors hidden in production (UseExceptionHandler vs UseDeveloperExceptionPage)?
8. **Sensitive data in responses** — do any API responses return secrets?

Compare against OWASP Top 10 categories and flag any issues found.
For each issue, provide the fix.
```

**What to check after:**
- Zero hardcoded secrets in source code
- No `_logger.Log*` calls that include passwords, keys, or connection strings
- Appropriate `[Authorize]` attributes on controllers/actions
- HTTPS and HSTS configured
- Different error handling for Development vs Production environments

---

## Phase 5: Validation & Testing

*Goal: Verify the migration is complete, fix issues, and add tests.*

---

### Prompt 20 — Generate Unit Tests

**Mode:** Agent Mode recommended (creates test project and files)

```
@workspace Create a unit test project for my migrated .NET 8 application using xUnit.

Generate tests for:

1. **DataService tests**:
   - Test GetPatientsAsync returns expected data
   - Test CallExternalApiAsync sets the correct API key header
   - Test that constructor throws ArgumentNullException when dependencies are null
   - Use Moq to mock IOptions<T>, ILogger<T>, and HttpClient (via MockHttpMessageHandler)

2. **HomeController tests**:
   - Test Index action returns ViewResult with patient data
   - Test Index action handles service exceptions gracefully
   - Mock IDataService and ILogger

3. **DataController tests**:
   - Test Index action returns ViewResult
   - Test that configuration is accessed through IOptions, not ConfigurationManager
   - Mock all injected dependencies

Include:
- A test .csproj file with xUnit, Moq, and FluentAssertions packages
- Proper test naming convention (MethodName_Scenario_ExpectedResult)
- Comments explaining the test patterns for someone new to .NET testing
```

**What to check after:**
- A test project with appropriate NuGet packages (xUnit, Moq, FluentAssertions)
- Tests that mock `IOptions<T>` with `Options.Create(new T { ... })`
- No real database, HTTP, or SFTP connections in tests
- Tests validate that DI and IOptions patterns work correctly
- `dotnet test` runs successfully (after building)

---

### Prompt 21 — Fix Build Errors

**Mode:** Copilot Chat

```
@workspace I'm trying to build my migrated .NET 8 application but getting compilation errors. Here are the errors:

[Paste your actual build errors here after running: dotnet build]

For each error:
1. Explain what's causing it in plain English
2. Show me the exact fix (the code change needed)
3. Explain why this error is common during .NET Framework → .NET 8 migrations

Common migration errors to watch for:
- Missing using statements (System.Web.Mvc → Microsoft.AspNetCore.Mvc)
- Removed APIs (ConfigurationManager, HttpContext.Current, etc.)
- Nullable reference type warnings
- Missing package references
```

> **How to use this prompt:** First run `dotnet build` in the terminal, copy the error output, and paste it into the prompt where indicated. Copilot will diagnose and fix each error.

**What to check after:**
- Each error has a clear explanation and fix
- `dotnet build` succeeds after applying all fixes
- No warnings about deprecated APIs

---

### Prompt 22 — Migration Completeness Check

**Mode:** Copilot Chat

```
@workspace Perform a comprehensive migration completeness check. Compare my migrated application against the reference ModernizedApp/ directory.

Check that I have the equivalent of:

1. **Program.cs** — Does my entry point cover everything in #file:ModernizedApp/Program.cs?
   - Key Vault configuration provider
   - Options pattern registration and validation
   - Azure AD authentication
   - Dependency injection registrations
   - HttpClient factory with retry policies
   - Correct middleware order

2. **Configuration** — Do I have all the Options classes from ModernizedApp/Models/Configuration/?
   - AzureAdOptions, DatabaseOptions, ExternalApiOptions, SftpOptions
   - Data annotations for validation
   - No secrets in appsettings.json

3. **Services** — Do I have the service layer from ModernizedApp/Services/?
   - IDataService interface
   - DataService implementation with IOptions and ILogger

4. **Controllers** — Do my controllers match the patterns in ModernizedApp/Controllers/?
   - Constructor injection
   - Async actions
   - No ConfigurationManager

5. **Views** — Do I have _ViewImports.cshtml with Tag Helpers?

6. **Security** — Zero secrets in source control? Managed Identity configured?

For anything missing, provide the specific code or file I need to add.
```

**What to check after:**
- Every component from the reference ModernizedApp has an equivalent in your migrated app
- No remaining legacy patterns (ConfigurationManager, System.Web, Global.asax)
- All security requirements met
- Application builds and runs successfully

---

## Quick Reference: Key Concepts

If Copilot uses terms you don't recognise, paste these follow-up prompts:

### "Explain Like I'm Not a .NET Developer"

```
Explain [CONCEPT] in simple terms. I'm not a .NET developer. 
Use analogies to concepts from other languages/frameworks (Python, Node.js, Java, etc.).
```

Replace `[CONCEPT]` with any of these:
- Dependency Injection and the DI Container
- The Options Pattern (IOptions<T>)
- Middleware Pipeline
- Azure Managed Identity
- DefaultAzureCredential
- Tag Helpers (Razor)
- HttpClient Factory
- Polly Retry Policies
- User Secrets (dotnet user-secrets)

### "Show Me the Difference"

```
@workspace Show me a side-by-side code comparison of how [FEATURE] works in 
#file:LegacyMvcApp/[file] vs #file:ModernizedApp/[file]. 
Highlight exactly what changed and why.
```

---

## Migration Checklist

Use this checklist to track your progress:

- [ ] **Phase 1**: Analysis complete — understand the legacy codebase and migration path
- [ ] **Phase 2**: New .NET 8 project scaffolded — builds successfully (empty shell)
- [ ] **Phase 3**: Code migrated — controllers, services, views, models all updated
- [ ] **Phase 4**: Security integrated — Key Vault, Managed Identity, security audit passed
- [ ] **Phase 5**: Tests passing, build clean, migration completeness check done

---

## Troubleshooting

If Copilot gives an incomplete or unexpected response:

1. **Add more context** — Reference specific files with `#file:path/to/file`
2. **Break the prompt down** — Split a large prompt into smaller, focused prompts
3. **Use Agent Mode** — For multi-file operations, Agent Mode is more reliable than asking Copilot Chat to generate code for several files at once
4. **Provide the error** — If something isn't working, paste the exact error message into chat
5. **Reference the ModernizedApp** — Always point Copilot to the reference implementation for the pattern you want

### Common Issues

| Issue | Solution |
|-------|----------|
| Copilot doesn't see all files | Use `@workspace` at the start of your prompt |
| Response is too generic | Reference specific files with `#file:` |
| Generated code won't compile | Run `dotnet build`, paste errors into Prompt 21 |
| Missing NuGet packages | Run `dotnet restore` or ask Copilot to check the `.csproj` |
| Views don't render | Check that `_ViewImports.cshtml` exists with Tag Helper registration |

---

## Further Reading

- [ModernizedApp/README.md](ModernizedApp/README.md) — Detailed explanation of all modern patterns used
- [ModernizedApp/Configuration/KeyVaultSetup.md](ModernizedApp/Configuration/KeyVaultSetup.md) — Step-by-step Azure Key Vault setup
- [MigrationPlaybooks/](MigrationPlaybooks/) — Additional detailed migration playbooks (15 guides)
- [MigrationPlaybooks/Troubleshooting-CommonIssues.md](MigrationPlaybooks/Troubleshooting-CommonIssues.md) — Solutions to common migration problems
- [MigrationPlaybooks/QuickReference-CommandCheatsheet.md](MigrationPlaybooks/QuickReference-CommandCheatsheet.md) — Useful CLI commands

---
