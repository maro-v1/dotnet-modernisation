using Microsoft.Extensions.Options;
using ModernizedApp.Models;
using ModernizedApp.Models.Configuration;
using System.Net.Http.Headers;

namespace ModernizedApp.Services;

/// <summary>
/// Implementation of IDataService demonstrating modern .NET patterns.
///
/// KEY MODERN PATTERNS DEMONSTRATED:
/// 1. Constructor Injection - dependencies provided by DI container
/// 2. IOptions Pattern - strongly-typed configuration
/// 3. ILogger - structured logging (no Console.WriteLine or Debug.WriteLine)
/// 4. HttpClient Factory - resilient HTTP calls with retry policies
/// 5. Async/Await - modern asynchronous programming
///
/// CONTRAST WITH LEGACY:
/// - OLD: ConfigurationManager.AppSettings["key"] everywhere
/// - NEW: IOptions<T> injected once, used everywhere
///
/// - OLD: new HttpClient() in every method (connection pool exhaustion!)
/// - NEW: HttpClient injected by factory (connection pooling handled)
///
/// - OLD: No logging or Console.WriteLine
/// - NEW: Structured logging with ILogger
/// </summary>
public class DataService : IDataService
{
    private readonly ILogger<DataService> _logger;
    private readonly IOptions<DatabaseOptions> _databaseOptions;
    private readonly IOptions<SftpOptions> _sftpOptions;
    private readonly IOptions<ExternalApiOptions> _externalApiOptions;
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Constructor demonstrating Dependency Injection
    ///
    /// All dependencies are provided by the DI container (configured in Program.cs)
    /// No manual instantiation or static references!
    /// </summary>
    public DataService(
        ILogger<DataService> logger,
        IOptions<DatabaseOptions> databaseOptions,
        IOptions<SftpOptions> sftpOptions,
        IOptions<ExternalApiOptions> externalApiOptions,
        HttpClient httpClient)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _databaseOptions = databaseOptions ?? throw new ArgumentNullException(nameof(databaseOptions));
        _sftpOptions = sftpOptions ?? throw new ArgumentNullException(nameof(sftpOptions));
        _externalApiOptions = externalApiOptions ?? throw new ArgumentNullException(nameof(externalApiOptions));
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));

        // Configure HttpClient with base URL and default headers
        _httpClient.BaseAddress = new Uri(_externalApiOptions.Value.BaseUrl);
        _httpClient.Timeout = TimeSpan.FromSeconds(_externalApiOptions.Value.Timeout);
    }

    /// <summary>
    /// Gets patients from database
    ///
    /// MODERN PATTERN:
    /// - Uses connection string from IOptions (which loaded from Key Vault)
    /// - Connection string uses Managed Identity (no password!)
    /// - Async/await for non-blocking I/O
    /// - Structured logging (no secrets logged)
    ///
    /// In a real implementation, you'd use Entity Framework Core:
    /// - DbContext injected via DI
    /// - Connection string from IOptions<DatabaseOptions>
    /// - Automatic retry policies configured in Program.cs
    /// </summary>
    public async Task<List<Patient>> GetPatientsAsync()
    {
        try
        {
            _logger.LogInformation("Fetching patients from database");

            // Access configuration through IOptions
            var connectionString = _databaseOptions.Value.ConnectionString;

            // SECURITY: Log that we're using the connection, but NEVER log the connection string itself
            _logger.LogDebug("Using database with Managed Identity authentication");

            // In a real implementation:
            // return await _dbContext.Patients.ToListAsync();

            // For demo purposes, return sample data
            await Task.Delay(100); // Simulate database call

            var patients = new List<Patient>
            {
                new Patient
                {
                    Id = 1,
                    NhsNumber = "1234567890",
                    FirstName = "John",
                    LastName = "Smith",
                    DateOfBirth = new DateTime(1980, 5, 15),
                    Email = "john.smith@example.com"
                },
                new Patient
                {
                    Id = 2,
                    NhsNumber = "0987654321",
                    FirstName = "Jane",
                    LastName = "Doe",
                    DateOfBirth = new DateTime(1975, 8, 22),
                    Email = "jane.doe@example.com"
                }
            };

            _logger.LogInformation("Successfully fetched {PatientCount} patients", patients.Count);
            return patients;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching patients from database");
            throw;
        }
    }

    /// <summary>
    /// Calls external API demonstrating secure API key usage
    ///
    /// MODERN PATTERN:
    /// - API key from IOptions (loaded from Key Vault)
    /// - HttpClient from DI container (with retry policies from Program.cs)
    /// - API key in header (not logged)
    /// - Structured logging
    ///
    /// SECURITY:
    /// - API key never appears in logs
    /// - HttpClient factory ensures proper connection pooling
    /// - Retry policy configured in Program.cs handles transient failures
    /// </summary>
    public async Task<string> CallExternalApiAsync()
    {
        try
        {
            _logger.LogInformation("Calling external API at {BaseUrl}", _externalApiOptions.Value.BaseUrl);

            // Add API key to request header (from Key Vault via IOptions)
            var request = new HttpRequestMessage(HttpMethod.Get, "/api/data");
            request.Headers.Add("X-API-Key", _externalApiOptions.Value.ApiKey);

            // SECURITY: Log the action, but NEVER log the API key
            _logger.LogDebug("Request prepared with authentication header");

            // HttpClient has retry policy configured in Program.cs
            // It will automatically retry on transient failures
            var response = await _httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();

            _logger.LogInformation("Successfully called external API, received {ContentLength} bytes", content.Length);

            return content;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error calling external API");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error calling external API");
            throw;
        }
    }

    /// <summary>
    /// Tests SFTP connection demonstrating secure credential usage
    ///
    /// MODERN PATTERN:
    /// - Credentials from IOptions (loaded from Key Vault)
    /// - No hardcoded passwords or connection strings
    /// - Structured logging (credentials never logged)
    ///
    /// SECURITY:
    /// - Password/PrivateKey from Key Vault
    /// - Never logged or exposed in error messages
    /// - Can be rotated in Key Vault without code changes
    /// </summary>
    public async Task<bool> TestSftpConnectionAsync()
    {
        try
        {
            var sftpConfig = _sftpOptions.Value;

            // SECURITY: Log connection attempt, but NEVER log credentials
            _logger.LogInformation(
                "Testing SFTP connection to {Host}:{Port} as user {Username}",
                sftpConfig.Host,
                sftpConfig.Port,
                sftpConfig.Username);

            // In a real implementation, use SSH.NET or similar library:
            // using var client = new SftpClient(
            //     sftpConfig.Host,
            //     sftpConfig.Port,
            //     sftpConfig.Username,
            //     sftpConfig.Password);
            // await client.ConnectAsync();

            // For demo purposes, simulate connection
            await Task.Delay(500);

            _logger.LogInformation("SFTP connection test successful");
            return true;
        }
        catch (Exception ex)
        {
            // SECURITY: Error message should NOT expose credentials
            _logger.LogError(ex, "SFTP connection test failed for host {Host}", _sftpOptions.Value.Host);
            return false;
        }
    }
}
