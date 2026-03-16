using System.ComponentModel.DataAnnotations;

namespace ModernizedApp.Models.Configuration;

/// <summary>
/// Strongly-typed configuration for external API integrations.
///
/// RESILIENCE PATTERN:
/// Combined with HttpClient retry policies (Polly) for robust API calls
/// </summary>
public class ExternalApiOptions
{
    /// <summary>
    /// Base URL for the external API
    /// Safe to commit - not a secret
    /// </summary>
    [Required]
    [Url]
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>
    /// API key or bearer token for authentication
    ///
    /// SECURITY: This IS a secret!
    /// - Store in User Secrets (local dev)
    /// - Store in Key Vault (production)
    /// - NEVER commit to source control
    /// </summary>
    [Required]
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// Request timeout in seconds
    /// </summary>
    [Range(1, 300)]
    public int Timeout { get; set; } = 30;

    /// <summary>
    /// Maximum number of retry attempts for failed requests
    /// Used with Polly retry policy configured in Program.cs
    /// </summary>
    [Range(0, 10)]
    public int MaxRetries { get; set; } = 3;

    /// <summary>
    /// Base delay in seconds between retries (exponential backoff)
    /// </summary>
    [Range(1, 60)]
    public int RetryDelaySeconds { get; set; } = 2;
}
