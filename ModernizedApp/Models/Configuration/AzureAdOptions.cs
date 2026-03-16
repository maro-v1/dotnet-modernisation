using System.ComponentModel.DataAnnotations;

namespace ModernizedApp.Models.Configuration;

/// <summary>
/// Strongly-typed configuration for Azure AD authentication.
///
/// OPTIONS PATTERN BENEFITS:
/// - Type safety: Compile-time checking instead of runtime string keys
/// - Validation: DataAnnotations ensure required values are present
/// - IntelliSense: IDE shows available properties
/// - Testability: Easy to mock in unit tests
/// - Documentation: Class structure documents what's required
///
/// USAGE:
/// Inject IOptions&lt;AzureAdOptions&gt; into controllers/services
/// </summary>
public class AzureAdOptions
{
    /// <summary>
    /// The Azure AD instance URL (e.g., https://login.microsoftonline.com/)
    /// </summary>
    [Required]
    public string Instance { get; set; } = string.Empty;

    /// <summary>
    /// Your Azure AD Tenant ID (GUID)
    /// This is NOT a secret - it's safe to commit to source control
    /// </summary>
    [Required]
    public string TenantId { get; set; } = string.Empty;

    /// <summary>
    /// Your App Registration Client ID (GUID)
    /// This is NOT a secret - it's safe to commit to source control
    /// </summary>
    [Required]
    public string ClientId { get; set; } = string.Empty;

    /// <summary>
    /// Your Azure AD domain (e.g., contoso.onmicrosoft.com)
    /// </summary>
    [Required]
    public string Domain { get; set; } = string.Empty;

    /// <summary>
    /// The callback path for sign-in redirects
    /// </summary>
    public string CallbackPath { get; set; } = "/signin-oidc";

    /// <summary>
    /// The callback path for sign-out redirects
    /// </summary>
    public string SignedOutCallbackPath { get; set; } = "/signout-callback-oidc";

    /// <summary>
    /// Client Secret for Azure AD authentication
    ///
    /// SECURITY: This IS a secret!
    /// - In Development: Store in User Secrets
    /// - In Production: Store in Azure Key Vault
    /// - NEVER commit this to source control
    /// </summary>
    [Required]
    public string ClientSecret { get; set; } = string.Empty;
}
