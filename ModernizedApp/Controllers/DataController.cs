using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ModernizedApp.Models.Configuration;
using ModernizedApp.Services;

namespace ModernizedApp.Controllers;

/// <summary>
/// Data controller demonstrating configuration access patterns
///
/// This controller shows both ways to access configuration in modern .NET:
/// 1. IConfiguration - direct access to configuration values
/// 2. IOptions&lt;T&gt; - strongly-typed configuration classes (RECOMMENDED)
///
/// COMPARE WITH LEGACY:
/// See LegacyMvcApp/Controllers/HomeController.cs for the old approach using ConfigurationManager
/// </summary>
public class DataController : Controller
{
    private readonly ILogger<DataController> _logger;
    private readonly IConfiguration _configuration;
    private readonly IOptions<DatabaseOptions> _databaseOptions;
    private readonly IOptions<ExternalApiOptions> _externalApiOptions;
    private readonly IDataService _dataService;

    /// <summary>
    /// Constructor showing multiple configuration access patterns
    ///
    /// IConfiguration: Direct access to any configuration value (less type-safe)
    /// IOptions&lt;T&gt;: Strongly-typed configuration classes (RECOMMENDED)
    ///
    /// Both are injected by the DI container - no manual instantiation needed
    /// </summary>
    public DataController(
        ILogger<DataController> logger,
        IConfiguration configuration,
        IOptions<DatabaseOptions> databaseOptions,
        IOptions<ExternalApiOptions> externalApiOptions,
        IDataService dataService)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _databaseOptions = databaseOptions ?? throw new ArgumentNullException(nameof(databaseOptions));
        _externalApiOptions = externalApiOptions ?? throw new ArgumentNullException(nameof(externalApiOptions));
        _dataService = dataService ?? throw new ArgumentNullException(nameof(dataService));
    }

    /// <summary>
    /// Displays configuration information (sanitized - no secrets!)
    ///
    /// SECURITY: This action shows configuration structure but NEVER exposes secrets
    /// </summary>
    public IActionResult Index()
    {
        _logger.LogInformation("Configuration page accessed");

        // Build a safe view model showing configuration structure without secrets
        var configInfo = new
        {
            Environment = _configuration["ASPNETCORE_ENVIRONMENT"],
            DatabaseConfigured = !string.IsNullOrEmpty(_databaseOptions.Value.ConnectionString),
            ExternalApiConfigured = !string.IsNullOrEmpty(_externalApiOptions.Value.BaseUrl),
            KeyVaultUri = _configuration["KeyVaultUri"],

            // Show that options are working but NEVER show actual secrets
            DatabaseMaxRetries = _databaseOptions.Value.MaxRetryCount,
            ApiTimeout = _externalApiOptions.Value.Timeout,
            ApiMaxRetries = _externalApiOptions.Value.MaxRetries
        };

        return View(configInfo);
    }

    /// <summary>
    /// Tests external API connection
    /// Demonstrates async service calls with proper error handling
    /// </summary>
    public async Task<IActionResult> TestExternalApi()
    {
        try
        {
            _logger.LogInformation("Testing external API connection");

            // Call service - it handles all configuration and credentials
            var result = await _dataService.CallExternalApiAsync();

            ViewBag.Success = true;
            ViewBag.Message = "External API call successful";
            ViewBag.ResultLength = result.Length;

            return View("TestResult");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "External API test failed");

            ViewBag.Success = false;
            ViewBag.Message = $"External API test failed: {ex.Message}";

            return View("TestResult");
        }
    }

    /// <summary>
    /// Tests SFTP connection
    /// Demonstrates secure credential usage without exposing them
    /// </summary>
    public async Task<IActionResult> TestSftp()
    {
        try
        {
            _logger.LogInformation("Testing SFTP connection");

            // Call service - it handles all configuration and credentials
            var success = await _dataService.TestSftpConnectionAsync();

            ViewBag.Success = success;
            ViewBag.Message = success
                ? "SFTP connection successful"
                : "SFTP connection failed - check logs for details";

            return View("TestResult");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SFTP test failed");

            ViewBag.Success = false;
            ViewBag.Message = $"SFTP test failed: {ex.Message}";

            return View("TestResult");
        }
    }

    /// <summary>
    /// Demonstrates IConfiguration direct access (less preferred)
    ///
    /// This works but IOptions&lt;T&gt; is better because:
    /// - Type safety
    /// - Validation at startup
    /// - IntelliSense support
    /// - Easier testing
    /// </summary>
    public IActionResult ConfigurationDirect()
    {
        // Reading configuration directly using IConfiguration
        // This is less type-safe than IOptions but sometimes necessary

        var allowedHosts = _configuration["AllowedHosts"];
        var logLevel = _configuration["Logging:LogLevel:Default"];

        // Reading structured configuration
        var azureAdTenantId = _configuration["AzureAd:TenantId"];

        // SECURITY: Never read or display secrets this way in production
        // This is just for demonstration

        ViewBag.AllowedHosts = allowedHosts;
        ViewBag.LogLevel = logLevel;
        ViewBag.AzureAdConfigured = !string.IsNullOrEmpty(azureAdTenantId);

        return View();
    }

    /// <summary>
    /// Demonstrates IOptions&lt;T&gt; pattern (RECOMMENDED)
    ///
    /// Strongly-typed configuration is the modern approach:
    /// - Compile-time type checking
    /// - Validation attributes enforced at startup
    /// - IntelliSense support
    /// - Easy to mock in tests
    /// </summary>
    public IActionResult ConfigurationTyped()
    {
        // Access configuration through strongly-typed options
        // Much better than string keys!

        var databaseConfig = _databaseOptions.Value;
        var apiConfig = _externalApiOptions.Value;

        // Type-safe property access with IntelliSense
        ViewBag.DatabaseTimeout = databaseConfig.CommandTimeout;
        ViewBag.DatabaseRetries = databaseConfig.MaxRetryCount;
        ViewBag.ApiTimeout = apiConfig.Timeout;
        ViewBag.ApiRetries = apiConfig.MaxRetries;
        ViewBag.ApiBaseUrl = apiConfig.BaseUrl;

        return View();
    }
}
