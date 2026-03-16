using System.ComponentModel.DataAnnotations;

namespace ModernizedApp.Models.Configuration;

/// <summary>
/// Strongly-typed configuration for database connections.
///
/// MODERN APPROACH: Use Managed Identity instead of SQL authentication
///
/// Connection string format with Managed Identity:
/// "Server=myserver.database.windows.net;Database=mydb;Authentication=Active Directory Default;Encrypt=True;"
///
/// Notice: NO PASSWORD! DefaultAzureCredential handles authentication automatically.
/// </summary>
public class DatabaseOptions
{
    /// <summary>
    /// Database connection string
    ///
    /// SECURITY BEST PRACTICE:
    /// Use "Authentication=Active Directory Default" for Managed Identity
    /// This eliminates the need for passwords entirely!
    ///
    /// For local development with Integrated Security:
    /// "Server=(localdb)\\mssqllocaldb;Database=MyDb;Integrated Security=True;"
    ///
    /// OLD WAY (DO NOT DO THIS):
    /// "Server=myserver;Database=mydb;User Id=user;Password=password123;"
    /// This exposes credentials!
    /// </summary>
    [Required]
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// Maximum number of retry attempts for transient failures
    /// Entity Framework Core will automatically retry failed operations
    /// </summary>
    [Range(0, 10)]
    public int MaxRetryCount { get; set; } = 3;

    /// <summary>
    /// Maximum retry delay in seconds
    /// </summary>
    [Range(1, 300)]
    public int MaxRetryDelay { get; set; } = 30;

    /// <summary>
    /// Command timeout in seconds
    /// </summary>
    [Range(1, 600)]
    public int CommandTimeout { get; set; } = 60;
}
