namespace ModernizedApp.Models;

/// <summary>
/// Patient domain model
///
/// This is intentionally the same as the legacy app's Patient model
/// to demonstrate that the domain logic doesn't need to change during modernization.
///
/// What DOES change:
/// - How we configure the application (Web.config → appsettings.json + Key Vault)
/// - How we inject dependencies (manual instantiation → built-in DI)
/// - How we access configuration (ConfigurationManager → IConfiguration + Options)
/// - How we authenticate to Azure resources (passwords → Managed Identity)
///
/// What DOESN'T change:
/// - Domain models like this Patient class
/// - Business logic rules
/// - Database schema
/// - Core functionality
/// </summary>
public class Patient
{
    public int Id { get; set; }
    public string NhsNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Email { get; set; } = string.Empty;
}
