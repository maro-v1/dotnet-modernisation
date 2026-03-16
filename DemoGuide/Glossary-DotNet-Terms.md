# Glossary: .NET Terms Explained Simply

This glossary helps non-.NET experts understand technical terms during the demo.

---

## A

### appsettings.json
**Simple:** Configuration file for .NET 8 applications (replaces Web.config)
**Technical:** JSON file containing non-secret application settings, supports environment-specific overrides (appsettings.Development.json, appsettings.Production.json)
**When to use:** "The modern way to store configuration is in appsettings.json"

### ASP.NET Core
**Simple:** Microsoft's framework for building web applications and APIs
**Technical:** Cross-platform, high-performance framework for building modern web applications
**When to use:** "ASP.NET Core is the modern version of ASP.NET"

### Async/Await
**Simple:** Way to write code that doesn't block while waiting for slow operations
**Technical:** Asynchronous programming pattern for non-blocking I/O operations
**When to use:** "Async/await lets the server handle more requests while waiting for database queries"

### Azure AD (Azure Active Directory)
**Simple:** Microsoft's cloud-based identity service for login and authentication
**Technical:** Identity and access management service with support for SSO, MFA, and enterprise integration
**When to use:** "Azure AD handles user authentication - it's like the login system for Microsoft cloud"

---

## C

### ConfigurationManager
**Simple:** The old way to read configuration in .NET Framework (we're moving away from this)
**Technical:** Static class for accessing appSettings and connectionStrings from Web.config
**When to use:** "ConfigurationManager is the legacy approach we're replacing"

### Constructor Injection
**Simple:** Providing services to a class through its constructor
**Technical:** Dependency injection pattern where dependencies are provided via constructor parameters
**When to use:** "Constructor injection makes dependencies explicit and testable"

---

## D

### DefaultAzureCredential
**Simple:** Smart authentication that works locally (using your Azure login) and in Azure (using Managed Identity)
**Technical:** Credential chain that tries multiple authentication methods in sequence
**When to use:** "DefaultAzureCredential automatically uses the right authentication method depending on where the code runs"

### Dependency Injection (DI)
**Simple:** System provides what your code needs, rather than your code creating it
**Technical:** Design pattern where objects receive dependencies from external container rather than creating them
**Analogy:** Like a cafeteria - you receive prepared food instead of cooking it yourself
**When to use:** "DI decouples code and makes it easier to test"

### dotnet CLI
**Simple:** Command-line tools for building, running, and publishing .NET applications
**Technical:** Cross-platform toolchain for .NET development
**When to use:** "The dotnet CLI lets us build and run applications from the terminal"

---

## E

### Entity Framework Core
**Simple:** Library for working with databases using C# objects
**Technical:** ORM (Object-Relational Mapper) for .NET that maps C# classes to database tables
**When to use:** "Entity Framework Core lets us query databases using LINQ instead of writing SQL"

---

## G

### Global.asax
**Simple:** Old file for application startup code in .NET Framework (replaced by Program.cs)
**Technical:** Application event handlers for ASP.NET Framework apps
**When to use:** "Global.asax is the legacy startup file we're removing"

---

## I

### IConfiguration
**Simple:** Interface for reading application configuration
**Technical:** Abstraction for accessing configuration from multiple sources (files, environment variables, Key Vault)
**When to use:** "IConfiguration gives us access to all configuration settings"

### ILogger
**Simple:** Interface for writing log messages
**Technical:** Abstraction for structured logging with multiple severity levels
**When to use:** "ILogger provides proper logging instead of Console.WriteLine"

### IOptions&lt;T&gt;
**Simple:** Strongly-typed way to access configuration
**Technical:** Interface providing type-safe access to configuration sections with validation support
**When to use:** "IOptions gives us type-safe, validated access to configuration"

---

## K

### Key Vault
**Simple:** Secure storage for secrets (passwords, API keys, etc.) in Azure
**Technical:** Azure service for centralized secrets management with encryption, RBAC, and audit logging
**When to use:** "Key Vault is where we store all secrets - encrypted and access-logged"

---

## M

### Managed Identity
**Simple:** Azure's way of giving your application a secure ID to access other Azure services (no passwords!)
**Technical:** Azure AD service principal tied to an Azure resource, eliminating need for credential storage
**Analogy:** Like a security badge that proves who you are without needing a password
**When to use:** "Managed Identity lets applications authenticate to Azure services without storing credentials"

### MVC (Model-View-Controller)
**Simple:** Pattern for organizing web application code
**Technical:** Architectural pattern separating application logic (Model), presentation (View), and request handling (Controller)
**When to use:** "MVC separates concerns - data, display, and control logic"

---

## N

### NuGet
**Simple:** Package manager for .NET (like npm for Node.js)
**Technical:** Package manager for .NET libraries and dependencies
**When to use:** "We add libraries using NuGet packages"

---

## O

### Options Pattern
**Simple:** Using C# classes for configuration instead of string keys
**Technical:** Design pattern using strongly-typed classes with validation attributes for configuration
**Benefits:** Type safety, IntelliSense, validation, testability
**When to use:** "The Options pattern gives us compile-time checking and startup validation"

---

## P

### Program.cs
**Simple:** Entry point for .NET 8 applications (replaces Global.asax + Startup.cs)
**Technical:** Application bootstrapping using minimal hosting model
**When to use:** "Program.cs is the single entry point for modern .NET apps"

---

## R

### Razor
**Simple:** Template language for generating HTML in .NET
**Technical:** View engine mixing C# code with HTML markup
**When to use:** "Razor views generate the HTML sent to the browser"

### RBAC (Role-Based Access Control)
**Simple:** Permissions based on roles (like "Admin" or "Viewer")
**Technical:** Access control model assigning permissions to roles rather than individual users
**When to use:** "RBAC in Azure lets us control who can access Key Vault secrets"

---

## S

### Scoped (Service Lifetime)
**Simple:** New instance created per web request
**Technical:** DI lifetime where service instance is created once per HTTP request and shared within that request
**When to use:** "Scoped services like database contexts are created per request"

### Singleton (Service Lifetime)
**Simple:** One instance for the entire application lifetime
**Technical:** DI lifetime where service instance is created once and shared across all requests
**When to use:** "Singleton services like caches are shared across the entire application"

### Solution (.sln)
**Simple:** Container file that groups related projects
**Technical:** Visual Studio solution file organizing multiple projects
**When to use:** "The solution file groups all the projects together"

---

## T

### Transient (Service Lifetime)
**Simple:** New instance created every time it's requested
**Technical:** DI lifetime where new service instance is created for each injection point
**When to use:** "Transient services are lightweight and stateless"

---

## U

### User Secrets
**Simple:** Local storage for secrets during development (not committed to Git)
**Technical:** Development-only secrets storage outside project directory
**When to use:** "User Secrets let developers store secrets locally without committing them to source control"

---

## W

### Web.config
**Simple:** Old configuration file for .NET Framework (being replaced by appsettings.json)
**Technical:** XML configuration file for ASP.NET Framework applications
**Problem:** Often contains secrets committed to source control
**When to use:** "Web.config is the legacy configuration approach we're migrating away from"

---

## Quick Reference Table

| Legacy (.NET Framework) | Modern (.NET 8) |
|------------------------|-----------------|
| Web.config | appsettings.json |
| Global.asax | Program.cs |
| ConfigurationManager | IConfiguration + Options Pattern |
| SQL Authentication | Managed Identity |
| Manual instantiation | Dependency Injection |
| packages.config | PackageReference (in .csproj) |

---

## When Someone Uses Jargon

**Listen for these terms and reference this glossary:**
- "DI container" → Dependency Injection
- "Options pattern" → IOptions<T>
- "Managed Identity" → Passwordless Azure authentication
- "Key Vault" → Secret storage
- "Constructor injection" → Providing dependencies via constructor
- "DefaultAzureCredential" → Smart authentication

**If you hear something not in this glossary:**
"That's a technical term I'm not familiar with. Can you explain what you mean by [term]?"

**Remember:** It's okay to ask for clarification! Engineers will respect your honesty.
