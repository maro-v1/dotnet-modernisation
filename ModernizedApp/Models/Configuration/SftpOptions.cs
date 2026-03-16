using System.ComponentModel.DataAnnotations;

namespace ModernizedApp.Models.Configuration;

/// <summary>
/// Strongly-typed configuration for SFTP connections.
///
/// SECURITY BEST PRACTICE:
/// Store credentials in Key Vault, not appsettings.json
/// </summary>
public class SftpOptions
{
    /// <summary>
    /// SFTP server hostname or IP address
    /// Safe to commit - not a secret
    /// </summary>
    [Required]
    public string Host { get; set; } = string.Empty;

    /// <summary>
    /// SFTP server port (default: 22)
    /// </summary>
    [Range(1, 65535)]
    public int Port { get; set; } = 22;

    /// <summary>
    /// SFTP username
    /// May or may not be sensitive - use judgment
    /// </summary>
    [Required]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// SFTP password
    ///
    /// SECURITY: This IS a secret!
    /// - Store in User Secrets (local dev)
    /// - Store in Key Vault (production)
    /// - NEVER commit to source control
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// SSH private key for key-based authentication
    ///
    /// SECURITY: This IS a secret!
    /// - Store in User Secrets (local dev)
    /// - Store in Key Vault (production)
    /// - NEVER commit to source control
    ///
    /// Alternative to password authentication
    /// </summary>
    public string? PrivateKey { get; set; }

    /// <summary>
    /// Connection timeout in seconds
    /// </summary>
    [Range(1, 300)]
    public int Timeout { get; set; } = 30;

    /// <summary>
    /// Number of retry attempts for failed connections
    /// </summary>
    [Range(0, 10)]
    public int RetryAttempts { get; set; } = 3;
}
