# Playbook 09: Implement Dependency Injection

## Objective

Refactor your legacy code from manual instantiation and static references to modern dependency injection patterns.

## Prerequisites

- ✅ Completed previous playbooks (especially 04-08)
- ✅ Understanding of your application's service layer

## Estimated Time

2-3 hours

## Key Concepts

**Legacy Pattern:**
```csharp
public class HomeController : Controller
{
    public ActionResult Index()
    {
        var service = new DataService();  // Manual instantiation
        var data = service.GetData();
        return View(data);
    }
}
```
**Problems:** Hard to test, tightly coupled, no lifecycle management.

**Modern Pattern:**
```csharp
public class HomeController : Controller
{
    private readonly IDataService _service;

    public HomeController(IDataService service)  // Constructor injection
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        var data = await _service.GetDataAsync();
        return View(data);
    }
}
```
**Benefits:** Testable, loosely coupled, lifecycle managed by DI container.

## Steps

### Step 1: Identify Services Needing Interfaces

**Search for service classes:**
```bash
find ./Services -name "*.cs"
find ./Helpers -name "*.cs"
```

**Common patterns to find:**
- Classes ending in "Service"
- Classes ending in "Helper"
- Classes with business logic
- Classes that access external resources

### Step 2: Create Interfaces for Services

**For each service, create an interface:**

```csharp
// Services/IDataService.cs
namespace YourApp.Services;

public interface IDataService
{
    Task<List<Patient>> GetPatientsAsync();
    Task<Patient?> GetPatientByIdAsync(int id);
    Task CreatePatientAsync(Patient patient);
    Task UpdatePatientAsync(Patient patient);
    Task DeletePatientAsync(int id);
}
```

**Then implement it:**
```csharp
// Services/DataService.cs
using Microsoft.Extensions.Options;

public class DataService : IDataService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DataService> _logger;
    private readonly IOptions<DatabaseOptions> _dbOptions;

    // Constructor injection - DI container provides these
    public DataService(
        ApplicationDbContext context,
        ILogger<DataService> logger,
        IOptions<DatabaseOptions> dbOptions)
    {
        _context = context;
        _logger = logger;
        _dbOptions = dbOptions;
    }

    public async Task<List<Patient>> GetPatientsAsync()
    {
        _logger.LogInformation("Fetching all patients");
        return await _context.Patients.ToListAsync();
    }

    // ... implement other methods
}
```

### Step 3: Register Services in Program.cs

```csharp
// Program.cs

// Register your services
builder.Services.AddScoped<IDataService, DataService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddSingleton<ICacheService, CacheService>();

// Configure HTTP clients
builder.Services.AddHttpClient<IExternalApiService, ExternalApiService>(client =>
{
    var apiConfig = builder.Configuration.GetSection("ExternalApi");
    client.BaseAddress = new Uri(apiConfig["BaseUrl"]!);
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddTransientHttpErrorPolicy(policy =>
    policy.WaitAndRetryAsync(3, retryAttempt =>
        TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))));
```

**Service Lifetimes:**
- **Scoped**: New instance per HTTP request (most services)
- **Transient**: New instance every time (lightweight, stateless)
- **Singleton**: Single instance for app lifetime (caches, configuration)

### Step 4: Update Controllers to Use DI

**Legacy controller:**
```csharp
public class HomeController : Controller
{
    public ActionResult Index()
    {
        var service = new DataService();  // ❌ Don't do this!
        var data = service.GetData();
        return View(data);
    }
}
```

**Modern controller:**
```csharp
public class HomeController : Controller
{
    private readonly IDataService _dataService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(
        IDataService dataService,
        ILogger<HomeController> logger)
    {
        _dataService = dataService ?? throw new ArgumentNullException(nameof(dataService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            _logger.LogInformation("Home page accessed");
            var data = await _dataService.GetPatientsAsync();
            return View(data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading home page");
            return View("Error");
        }
    }
}
```

### Step 5: Remove Static Service Instances

**Find static services:**
```bash
grep -r "public static.*Service" --include="*.cs"
```

**Convert to instance services:**

**Before:**
```csharp
public static class EmailHelper
{
    public static void SendEmail(string to, string subject, string body)
    {
        var apiKey = ConfigurationManager.AppSettings["SendGridApiKey"];  // ❌
        // Send email...
    }
}

// Usage:
EmailHelper.SendEmail(email, subject, body);  // ❌
```

**After:**
```csharp
public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body);
}

public class EmailService : IEmailService
{
    private readonly IOptions<EmailOptions> _options;
    private readonly ILogger<EmailService> _logger;

    public EmailService(
        IOptions<EmailOptions> options,
        ILogger<EmailService> logger)
    {
        _options = options;
        _logger = logger;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var apiKey = _options.Value.ApiKey;  // ✅ From Key Vault
        _logger.LogInformation("Sending email to {To}", to);
        // Send email...
    }
}

// Usage in controller:
private readonly IEmailService _emailService;

public async Task<IActionResult> SendNotification()
{
    await _emailService.SendEmailAsync(email, subject, body);  // ✅
}
```

### Step 6: Replace ConfigurationManager in Services

**Find all usage:**
```bash
grep -r "ConfigurationManager" --include="*.cs"
```

**Replace each occurrence:**

**Before:**
```csharp
public class DataService
{
    public void DoSomething()
    {
        var apiKey = ConfigurationManager.AppSettings["ApiKey"];  // ❌
        var timeout = int.Parse(ConfigurationManager.AppSettings["Timeout"]);  // ❌
    }
}
```

**After:**
```csharp
public class DataService : IDataService
{
    private readonly IOptions<ExternalApiOptions> _apiOptions;

    public DataService(IOptions<ExternalApiOptions> apiOptions)
    {
        _apiOptions = apiOptions;
    }

    public async Task DoSomethingAsync()
    {
        var apiKey = _apiOptions.Value.ApiKey;  // ✅ Type-safe
        var timeout = _apiOptions.Value.Timeout;  // ✅ Validated at startup
    }
}
```

## Verification

✅ All services have interfaces
✅ All services registered in Program.cs
✅ All controllers use constructor injection
✅ No `new Service()` instantiations in controllers
✅ No static service classes
✅ No `ConfigurationManager` usage
✅ All dependencies injected via constructor
✅ Application builds and runs

**Test DI is working:**
```bash
# Run the app - if DI is misconfigured, it will fail at startup
dotnet run

# Should start without "Unable to resolve service" errors
```

## Common Issues

**Issue:** "Unable to resolve service for type 'IDataService'"

**Solution:** Register the service in Program.cs:
```csharp
builder.Services.AddScoped<IDataService, DataService>();
```

**Issue:** "A circular dependency was detected"

**Solution:** Refactor services to remove circular references. Usually indicates poor design.

## For Presenters

**Key Points:**
- "DI is built into .NET 8 - no third-party tools needed"
- "Constructor injection makes dependencies explicit and testable"
- "Lifetime management is automatic - no memory leaks from improper disposal"

## Next Steps

**Next:** Proceed to **Playbook 10: Migrate Controllers** to systematically update all controllers.
