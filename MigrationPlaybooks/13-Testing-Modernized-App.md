# Playbook 13: Testing Modernized Application

## Objective

Comprehensive testing of your modernized .NET 8 application to ensure all functionality works correctly.

## Prerequisites

- ✅ Completed all previous playbooks (01-12)
- ✅ Application builds and runs

## Estimated Time

2-3 hours

## Testing Checklist

### Phase 1: Build and Startup Tests

```bash
# Clean build
dotnet clean
dotnet build

# Should complete without errors or warnings

# Run the application
dotnet run

# Verify startup logs show:
# - Configuration loaded
# - Key Vault connected (if configured)
# - Database connection established
# - Application started successfully
```

**Expected Output:**
```
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

### Phase 2: Configuration Tests

**Create test endpoint:**
```csharp
[ApiController]
[Route("api/[controller]")]
public class DiagnosticsController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly IOptions<DatabaseOptions> _dbOptions;

    public DiagnosticsController(
        IConfiguration config,
        IOptions<DatabaseOptions> dbOptions)
    {
        _config = config;
        _dbOptions = dbOptions;
    }

    [HttpGet("config-check")]
    public IActionResult ConfigCheck()
    {
        return Ok(new
        {
            Environment = _config["ASPNETCORE_ENVIRONMENT"],
            DatabaseConfigured = !string.IsNullOrEmpty(_dbOptions.Value.ConnectionString),
            // NEVER return actual secrets!
        });
    }
}
```

**Test:**
```bash
curl https://localhost:5001/api/diagnostics/config-check
# Should return configuration status without exposing secrets
```

### Phase 3: Database Connectivity Tests

**Test database connection:**
```bash
# Navigate to a page that reads from database
# Should load without errors

# Check logs for database queries
# Should see successful connections using Managed Identity
```

### Phase 4: Authentication Tests (if applicable)

1. Navigate to protected route
2. Should redirect to login
3. Sign in with Azure AD
4. Should redirect back to protected route
5. Should see user name displayed
6. Sign out
7. Should redirect to public page

### Phase 5: Functional Tests

**For each major feature:**
- ✅ Create operation works
- ✅ Read operation works
- ✅ Update operation works
- ✅ Delete operation works
- ✅ Validation works correctly
- ✅ Error messages display properly

### Phase 6: External Integration Tests

- ✅ External API calls succeed (using API key from Key Vault)
- ✅ SFTP connections work (using password from Key Vault)
- ✅ Email sending works (using credentials from Key Vault)
- ✅ All external services accessible

### Phase 7: Logging Tests

**Check logs contain:**
```bash
# View logs
dotnet run | tee application.log

# Verify logs include:
# - Informational messages
# - No secrets logged
# - Errors properly logged
# - Structured logging format
```

### Phase 8: Performance Tests

```bash
# Run the app and monitor memory
dotnet run

# Navigate through the application
# Memory should remain stable (no leaks)
# Response times should be reasonable
```

## Automated Tests

**Create unit tests for services:**
```csharp
public class DataServiceTests
{
    [Fact]
    public async Task GetPatientsAsync_ReturnsPatients()
    {
        // Arrange
        var mockContext = CreateMockDbContext();
        var mockLogger = new Mock<ILogger<DataService>>();
        var mockOptions = CreateMockOptions();

        var service = new DataService(mockContext, mockLogger.Object, mockOptions.Object);

        // Act
        var result = await service.GetPatientsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.IsType<List<Patient>>(result);
    }
}
```

## Verification

✅ Application builds without errors
✅ Application starts successfully
✅ Configuration loads from all sources
✅ Database connections work (Managed Identity)
✅ Authentication works (if applicable)
✅ All CRUD operations function
✅ External integrations work
✅ Logging is proper (no secrets)
✅ No memory leaks
✅ Unit tests pass

## Common Issues

**Issue:** Application crashes on startup

**Solution:** Check logs for configuration errors. Ensure all required secrets are in User Secrets or Key Vault.

**Issue:** Database connection fails

**Solution:** Verify Managed Identity has database access (Playbook 06).

## Next Steps

**Next:** Proceed to **Playbook 14: Deploy to Azure** to deploy your modernized application.
