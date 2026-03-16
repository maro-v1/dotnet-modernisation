using ModernizedApp.Models;

namespace ModernizedApp.Services;

/// <summary>
/// Service interface for data operations.
///
/// DEPENDENCY INJECTION PATTERN:
/// - Define interfaces for services (enables testing and loose coupling)
/// - Inject dependencies through constructors
/// - Let the DI container manage lifetimes
///
/// BENEFITS:
/// - Easy to mock in unit tests
/// - Can swap implementations without changing consumers
/// - Clear dependencies (constructor shows what's needed)
/// - No hidden dependencies (unlike static ConfigurationManager)
/// </summary>
public interface IDataService
{
    /// <summary>
    /// Gets all patients from the data source
    /// </summary>
    Task<List<Patient>> GetPatientsAsync();

    /// <summary>
    /// Calls an external API using configured settings
    /// Demonstrates secure API key usage and retry policies
    /// </summary>
    Task<string> CallExternalApiAsync();

    /// <summary>
    /// Tests SFTP connection using configured settings
    /// Demonstrates secure credential usage from Key Vault
    /// </summary>
    Task<bool> TestSftpConnectionAsync();
}
