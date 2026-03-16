# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Purpose

This is a reference and educational repository demonstrating .NET Framework 4.8 → .NET 8 modernization, with a focus on secrets management security. It contains two runnable applications, 15 migration playbooks, and demo presentation materials.

## Build and Run Commands

### ModernizedApp (.NET 8)
```bash
cd ModernizedApp

# Restore dependencies
dotnet restore

# Build
dotnet build

# Set up local development secrets (never committed)
dotnet user-secrets init
dotnet user-secrets set "ExternalApi:ApiKey" "your-dev-api-key"

# Run
dotnet run
# App available at https://localhost:5001

# Run tests (if test project exists)
dotnet test
```

### LegacyMvcApp (.NET Framework 4.8)
This is a reference-only application demonstrating anti-patterns. It requires Visual Studio 2019+ on Windows with .NET Framework 4.8 installed. It is not intended to run in production.

## Architecture Overview

### Two-App Structure: Before vs. After

The repository is structured around a direct comparison of legacy anti-patterns vs. modern best practices:

**LegacyMvcApp** (the "before") — .NET Framework 4.8, MSBuild-style `.csproj`
- `Web.config` — contains hardcoded secrets (passwords, API keys, connection strings) intentionally committed as the security anti-pattern being addressed
- `Global.asax.cs` — old application startup using static `ConfigurationManager`
- `Controllers/` — no dependency injection; direct `ConfigurationManager.AppSettings["key"]` access

**ModernizedApp** (the "after") — .NET 8, SDK-style `.csproj`
- `Program.cs` — single entry point using minimal hosting model; configures DI, middleware, Azure Key Vault, Azure AD auth
- `appsettings.json` — non-secret configuration only; safe to commit
- `Models/Configuration/` — strongly-typed options classes (`AzureAdOptions`, `DatabaseOptions`, `SftpOptions`, `ExternalApiOptions`) with DataAnnotations validation
- `Services/` — `IDataService`/`DataService` pattern demonstrating constructor DI, `IOptions<T>`, `ILogger`, and `HttpClientFactory` with Polly retry policies
- `Controllers/` — receives all dependencies via constructor injection

### Configuration Hierarchy (ModernizedApp)

Sources are loaded in this order (later overrides earlier):
1. `appsettings.json`
2. `appsettings.{Environment}.json`
3. User Secrets (development only)
4. Environment variables
5. Azure Key Vault (production) — accessed via `DefaultAzureCredential` (Managed Identity, no password)

### Key Patterns in ModernizedApp

- **Options pattern** — `builder.Services.Configure<T>(section)` + `AddOptionsWithValidateOnStart` for fail-fast validation at startup
- **Managed Identity** — `DefaultAzureCredential` eliminates all passwords; works locally via Azure CLI/VS credentials and in Azure via Managed Identity
- **HttpClientFactory + Polly** — `AddHttpClient<IDataService, DataService>().AddTransientHttpErrorPolicy(...)` for resilient HTTP

### Solution Files
- `LegacyMvcApp.sln` — root-level, for the legacy app
- `ModernizedApp/ModernizedApp.sln` — for the modern app

## Repository Navigation

| Audience | Start Here |
|---|---|
| Engineers migrating | `MigrationPlaybooks/00-Overview.md` → playbooks 01–15 |
| Presenters/demonstrators | `DemoGuide/00-Demo-Overview.md` |
| Quick command reference | `MigrationPlaybooks/QuickReference-CommandCheatsheet.md` |
| Troubleshooting | `MigrationPlaybooks/Troubleshooting-CommonIssues.md` |

## Important Notes

- `LegacyMvcApp/Web.config` intentionally contains fake secrets as an educational anti-pattern demonstration — do not treat these as real credentials.
- `ModernizedApp/appsettings.json` contains **no secrets** by design and is safe to commit.
- There are no CI/CD pipelines in this repository; deployment instructions are in `MigrationPlaybooks/14-Deploy-To-Azure.md`.
- There are no test projects; testing patterns are documented in `MigrationPlaybooks/13-Testing-Modernized-App.md`.
