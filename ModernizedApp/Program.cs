using Azure.Identity;
using ModernizedApp.Models.Configuration;
using ModernizedApp.Services;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;

/*
 * MODERN .NET 8 HOSTING MODEL
 *
 * This Program.cs file replaces the old Global.asax and Web.config patterns from .NET Framework.
 * It uses the "minimal hosting model" introduced in .NET 6+.
 *
 * Key Benefits:
 * - Single entry point (no Global.asax.cs, Startup.cs split)
 * - Built-in dependency injection
 * - Configuration from multiple sources (files, environment, Key Vault, User Secrets)
 * - Environment-based configuration (Development, Staging, Production)
 * - Middleware pipeline is explicit and clear
 */

var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// CONFIGURATION SETUP
// ============================================================================

/*
 * MODERN CONFIGURATION PATTERN
 *
 * Configuration is loaded from multiple sources in this order (later sources override earlier):
 * 1. appsettings.json (non-secret settings shared across environments)
 * 2. appsettings.{Environment}.json (environment-specific settings)
 * 3. User Secrets (local development only - never committed to source control)
 * 4. Environment Variables (container/cloud deployment)
 * 5. Azure Key Vault (production secrets - RECOMMENDED)
 *
 * SECURITY: Never put secrets in appsettings.json files!
 */

// Add Azure Key Vault for production secrets
// This requires Managed Identity to be enabled on the Azure App Service or VM
if (builder.Environment.IsProduction())
{
    // Get the Key Vault URI from configuration (set via environment variable in Azure)
    var keyVaultUri = builder.Configuration["KeyVaultUri"];

    if (!string.IsNullOrEmpty(keyVaultUri))
    {
        /*
         * DefaultAzureCredential automatically tries multiple authentication methods:
         * 1. Environment variables (for local testing with service principals)
         * 2. Managed Identity (for Azure App Service, Azure VMs, Container Apps)
         * 3. Visual Studio / VS Code credentials (for local development)
         * 4. Azure CLI credentials (for local development)
         *
         * In production, this uses Managed Identity - NO PASSWORD NEEDED!
         */
        builder.Configuration.AddAzureKeyVault(
            new Uri(keyVaultUri),
            new DefaultAzureCredential());
    }
}

// ============================================================================
// STRONGLY-TYPED CONFIGURATION (OPTIONS PATTERN)
// ============================================================================

/*
 * OPTIONS PATTERN - Modern way to handle configuration
 *
 * Instead of reading configuration with ConfigurationManager["key"] everywhere,
 * we create strongly-typed classes and inject them where needed.
 *
 * Benefits:
 * - Type safety (compile-time checking)
 * - IntelliSense support
 * - Validation at startup (fail fast if config is wrong)
 * - Easier testing (can mock configuration)
 * - Clear documentation (the class shows what's required)
 */

// Configure Azure AD authentication options
builder.Services.Configure<AzureAdOptions>(
    builder.Configuration.GetSection("AzureAd"));

// Configure SFTP connection options
builder.Services.Configure<SftpOptions>(
    builder.Configuration.GetSection("Sftp"));

// Configure database connection options
builder.Services.Configure<DatabaseOptions>(
    builder.Configuration.GetSection("Database"));

// Configure external API options
builder.Services.Configure<ExternalApiOptions>(
    builder.Configuration.GetSection("ExternalApi"));

// Validate options at startup - application won't start with invalid configuration
builder.Services.AddOptionsWithValidateOnStart<AzureAdOptions>()
    .ValidateDataAnnotations();
builder.Services.AddOptionsWithValidateOnStart<SftpOptions>()
    .ValidateDataAnnotations();
builder.Services.AddOptionsWithValidateOnStart<DatabaseOptions>()
    .ValidateDataAnnotations();
builder.Services.AddOptionsWithValidateOnStart<ExternalApiOptions>()
    .ValidateDataAnnotations();

// ============================================================================
// AZURE AD AUTHENTICATION
// ============================================================================

/*
 * MODERN AZURE AD INTEGRATION
 *
 * Uses Microsoft.Identity.Web for simplified Azure AD authentication.
 * Configuration comes from the AzureAd section in appsettings.json
 * and secrets (ClientSecret) from Key Vault.
 */
builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.OpenIdConnect.OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"));

// ============================================================================
// DEPENDENCY INJECTION SETUP
// ============================================================================

/*
 * BUILT-IN DEPENDENCY INJECTION
 *
 * .NET 8 has a built-in DI container. No need for external tools like Ninject or Autofac.
 *
 * Service Lifetimes:
 * - Singleton: One instance for the entire application lifetime
 * - Scoped: One instance per HTTP request
 * - Transient: New instance every time it's requested
 *
 * Choose the right lifetime based on your service's state and performance needs.
 */

// Register application services
// Scoped = new instance per HTTP request (recommended for services that interact with databases)
builder.Services.AddScoped<IDataService, DataService>();

// Configure HTTP clients with retry policies for resilient external API calls
builder.Services.AddHttpClient<IDataService, DataService>()
    .AddTransientHttpErrorPolicy(policy =>
        policy.WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))));

// ============================================================================
// MVC AND RAZOR PAGES SETUP
// ============================================================================

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages()
    .AddMicrosoftIdentityUI(); // Add Azure AD sign-in/sign-out UI

// ============================================================================
// BUILD THE APPLICATION
// ============================================================================

var app = builder.Build();

// ============================================================================
// MIDDLEWARE PIPELINE CONFIGURATION
// ============================================================================

/*
 * MIDDLEWARE PIPELINE
 *
 * Order matters! Each middleware calls the next in the pipeline.
 * Think of it as layers of an onion - request goes through each layer,
 * response comes back through them in reverse.
 *
 * Standard order:
 * 1. Exception handling
 * 2. HTTPS redirection
 * 3. Static files
 * 4. Routing
 * 5. Authentication
 * 6. Authorization
 * 7. Endpoints
 */

// Configure error handling based on environment
if (!app.Environment.IsDevelopment())
{
    // Production: Show friendly error page
    app.UseExceptionHandler("/Home/Error");
    // Enable HSTS (HTTP Strict Transport Security)
    app.UseHsts();
}
else
{
    // Development: Show detailed error information
    app.UseDeveloperExceptionPage();
}

// Redirect HTTP to HTTPS
app.UseHttpsRedirection();

// Serve static files (CSS, JavaScript, images)
app.UseStaticFiles();

// Enable routing
app.UseRouting();

// Enable authentication (who are you?)
app.UseAuthentication();

// Enable authorization (what can you do?)
app.UseAuthorization();

// Configure endpoints
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages(); // For Microsoft Identity sign-in/sign-out pages

// ============================================================================
// RUN THE APPLICATION
// ============================================================================

/*
 * CONTRAST WITH LEGACY APPROACH:
 *
 * OLD (.NET Framework):
 * - Global.asax.cs for application startup
 * - Web.config for configuration and middleware
 * - ConfigurationManager.AppSettings["key"] everywhere
 * - No built-in DI (needed third-party tools)
 * - Secrets in Web.config
 *
 * NEW (.NET 8):
 * - Program.cs is the single entry point
 * - appsettings.json + environment variables + Key Vault
 * - IConfiguration and Options pattern
 * - Built-in DI container
 * - Secrets in Key Vault, accessed via Managed Identity
 * - Minimal hosting model (less boilerplate)
 */

app.Run();
