# Playbook 07: Migrate Connection Strings to Managed Identity

## Objective

Update all database connection strings to use Managed Identity instead of SQL authentication, eliminating passwords from your application.

## Prerequisites

- ✅ Completed Playbook 06 (Managed Identity configured)
- ✅ List of all connection strings from assessment (Playbook 01)
- ✅ Database access to run SQL commands

## Estimated Time

45 minutes

## Steps

### Step 1: Inventory Current Connection Strings

**From Legacy Web.config:**
```xml
<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Server=myserver.database.windows.net;Database=MyDb;User Id=admin;Password=Pass123!;" />
  <add name="AnalyticsDb"
       connectionString="Server=analytics.database.windows.net;Database=AnalyticsDb;User Id=readonly;Password=ReadPass!;" />
</connectionStrings>
```

**Document each:**
| Connection Name | Server | Database | Current Auth | New Auth Plan |
|----------------|---------|----------|--------------|---------------|
| DefaultConnection | myserver.database.windows.net | MyDb | SQL (admin) | Managed Identity (readwrite) |
| AnalyticsDb | analytics.database.windows.net | AnalyticsDb | SQL (readonly) | Managed Identity (readonly) |

### Step 2: Update Connection Strings (Remove Credentials)

**Update appsettings.json:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=myserver.database.windows.net;Database=MyDb;Authentication=Active Directory Default;Encrypt=True;",
    "AnalyticsDb": "Server=analytics.database.windows.net;Database=AnalyticsDb;Authentication=Active Directory Default;Encrypt=True;"
  }
}
```

**Key changes:**
- ❌ Remove `User Id=...`
- ❌ Remove `Password=...`
- ✅ Add `Authentication=Active Directory Default`
- ✅ Add `Encrypt=True` (security best practice)

### Step 3: Grant Managed Identity Database Access

**For each database, run these SQL commands:**

```sql
-- Connect to the database using Azure AD authentication (yourself as admin)

-- Create user for your app's Managed Identity
CREATE USER [your-app-service-name] FROM EXTERNAL PROVIDER;

-- For READ/WRITE access:
ALTER ROLE db_datareader ADD MEMBER [your-app-service-name];
ALTER ROLE db_datawriter ADD MEMBER [your-app-service-name];

-- For MIGRATIONS (if using EF Core migrations):
ALTER ROLE db_ddladmin ADD MEMBER [your-app-service-name];

-- For READ-ONLY access (like AnalyticsDb):
CREATE USER [your-app-service-name] FROM EXTERNAL PROVIDER;
ALTER ROLE db_datareader ADD MEMBER [your-app-service-name];

-- Verify the user was created
SELECT name, type_desc, authentication_type_desc
FROM sys.database_principals
WHERE name = 'your-app-service-name';
```

**Expected Output:**
```
name                   type_desc       authentication_type_desc
your-app-service-name  EXTERNAL_USER   EXTERNAL
```

### Step 4: Update DbContext Configuration

**If using Entity Framework:**

```csharp
// Legacy approach
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
        : base("DefaultConnection")  // Old: reads from Web.config
    {
    }
}
```

**Modern approach:**
```csharp
// Modern with DI and IOptions
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Patient> Patients { get; set; }
}
```

**Register in Program.cs:**
```csharp
// Get connection string from configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Register DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString,
        sqlOptions =>
        {
            // Enable retry on transient failures
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 3,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
        }));
```

### Step 5: Test Database Connectivity

**Create a test endpoint:**
```csharp
// Controllers/HealthController.cs
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public HealthController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("database")]
    public async Task<IActionResult> TestDatabase()
    {
        try
        {
            // Simple query to test connection
            var canConnect = await _context.Database.CanConnectAsync();

            if (canConnect)
            {
                // Get connection info (not the actual connection string!)
                var serverVersion = _context.Database.GetDbConnection().ServerVersion;

                return Ok(new
                {
                    status = "Connected",
                    serverVersion = serverVersion,
                    authMethod = "Managed Identity"
                });
            }

            return StatusCode(500, new { status = "Failed to connect" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                status = "Error",
                message = ex.Message
            });
        }
    }
}
```

**Test it:**
```bash
# Run the app
dotnet run

# Test the endpoint
curl https://localhost:5001/api/health/database

# Expected: {"status":"Connected","serverVersion":"...","authMethod":"Managed Identity"}
```

### Step 6: Update SQL Server Firewall Rules

**Allow Azure services:**
```bash
SQL_SERVER_NAME="your-sql-server"
RESOURCE_GROUP="your-rg"

# Allow Azure services to access SQL Server
az sql server firewall-rule create \
  --resource-group $RESOURCE_GROUP \
  --server $SQL_SERVER_NAME \
  --name AllowAzureServices \
  --start-ip-address 0.0.0.0 \
  --end-ip-address 0.0.0.0
```

**For local development, add your IP:**
```bash
# Get your public IP
MY_IP=$(curl -s https://api.ipify.org)

# Add firewall rule
az sql server firewall-rule create \
  --resource-group $RESOURCE_GROUP \
  --server $SQL_SERVER_NAME \
  --name AllowMyIP \
  --start-ip-address $MY_IP \
  --end-ip-address $MY_IP
```

## Verification

✅ All connection strings updated (no User Id/Password)
✅ "Authentication=Active Directory Default" in all connection strings
✅ Managed Identity user created in each database
✅ Appropriate permissions granted (read/write or read-only)
✅ DbContext registered with DI in Program.cs
✅ Test endpoint returns "Connected"
✅ Firewall rules configured for Azure and local dev

**Test checklist:**
```bash
# 1. Application starts without errors
dotnet run

# 2. Database connectivity test passes
curl https://localhost:5001/api/health/database

# 3. Can query data
# Access any endpoint that reads from database
# Should work without password prompts
```

## Common Issues

**Issue:** "Login failed for user ''"

**Solution:** Managed Identity user not created or lacks permissions. Re-run SQL commands from Step 3.

**Issue:** "Cannot open server... Client with IP address 'X.X.X.X' is not allowed"

**Solution:** Add firewall rule for your IP (Step 6).

**Issue:** Works locally but fails in Azure

**Solution:** Ensure App Service's Managed Identity is granted database access (Step 3 using app service name).

## For Presenters

**Before/After Comparison:**

**Legacy:**
```xml
<add name="DefaultConnection"
     connectionString="Server=...;User Id=admin;Password=Pass123!;" />
```
- Password visible
- Stored in source control
- Hard to rotate
- Security risk

**Modern:**
```json
"DefaultConnection": "Server=...;Authentication=Active Directory Default;"
```
- No password!
- Safe to commit
- Automatic rotation
- Zero security risk from connection strings

## Next Steps

**Next:** Proceed to **Playbook 08: Migrate Azure AD Authentication** to update authentication to use Microsoft.Identity.Web.

**Achievement Unlocked:** Your database connections are now passwordless! 🎉
