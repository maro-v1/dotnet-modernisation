# Playbook 11: Migrate Services & Business Logic

## Objective

Migrate business logic services to use modern patterns: dependency injection, async/await, IOptions, and proper logging.

## Prerequisites

- ✅ Completed Playbook 09 (Dependency Injection)
- ✅ Completed Playbook 10 (Controllers migrated)

## Estimated Time

2-4 hours (depending on complexity)

## Steps

### Step 1: Identify All Service Classes

```bash
# Find service classes
find . -name "*Service.cs" -o -name "*Helper.cs" -o -name "*Manager.cs" | grep -v "/bin/" | grep -v "/obj/"
```

### Step 2: Migrate Each Service

**For each service:**

1. **Create interface** (if not done in Playbook 09)
2. **Add constructor injection**
3. **Replace ConfigurationManager with IOptions**
4. **Add logging**
5. **Convert to async/await**
6. **Add error handling**

**Example - Email Service:**

**Before (Legacy):**
```csharp
public class EmailService
{
    public void SendEmail(string to, string subject, string body)
    {
        var apiKey = ConfigurationManager.AppSettings["SendGridApiKey"];
        var from = ConfigurationManager.AppSettings["EmailFrom"];

        // Send email synchronously
        var client = new SendGridClient(apiKey);
        var msg = MailHelper.CreateSingleEmail(
            new EmailAddress(from),
            new EmailAddress(to),
            subject,
            body,
            body);

        var response = client.SendEmailAsync(msg).Result;  // ❌ Blocking!
    }
}
```

**After (Modern):**
```csharp
public interface IEmailService
{
    Task<bool> SendEmailAsync(string to, string subject, string body);
}

public class EmailService : IEmailService
{
    private readonly IOptions<EmailOptions> _emailOptions;
    private readonly ILogger<EmailService> _logger;
    private readonly SendGridClient _client;

    public EmailService(
        IOptions<EmailOptions> emailOptions,
        ILogger<EmailService> logger)
    {
        _emailOptions = emailOptions ?? throw new ArgumentNullException(nameof(emailOptions));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        // Initialize SendGrid client with API key from options
        _client = new SendGridClient(_emailOptions.Value.ApiKey);
    }

    public async Task<bool> SendEmailAsync(string to, string subject, string body)
    {
        try
        {
            _logger.LogInformation("Sending email to {To} with subject {Subject}", to, subject);

            var from = _emailOptions.Value.FromAddress;
            var msg = MailHelper.CreateSingleEmail(
                new EmailAddress(from),
                new EmailAddress(to),
                subject,
                body,
                body);

            var response = await _client.SendEmailAsync(msg);  // ✅ Async!

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Email sent successfully to {To}", to);
                return true;
            }

            _logger.LogWarning("Email send failed with status {StatusCode}", response.StatusCode);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending email to {To}", to);
            return false;
        }
    }
}
```

### Step 3: Migrate Database Access

**If using Entity Framework:**

**Before:**
```csharp
public class DataService
{
    private readonly ApplicationDbContext _context = new ApplicationDbContext();

    public List<Patient> GetPatients()
    {
        return _context.Patients.ToList();  // Synchronous
    }
}
```

**After:**
```csharp
public class DataService : IDataService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DataService> _logger;

    public DataService(
        ApplicationDbContext context,
        ILogger<DataService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Patient>> GetPatientsAsync()
    {
        _logger.LogDebug("Fetching all patients");

        try
        {
            var patients = await _context.Patients
                .AsNoTracking()  // Read-only optimization
                .ToListAsync();

            _logger.LogInformation("Fetched {Count} patients", patients.Count);
            return patients;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching patients");
            throw;
        }
    }
}
```

### Step 4: Migrate HTTP Client Usage

**Before:**
```csharp
public class ApiService
{
    public string CallExternalApi()
    {
        var client = new HttpClient();  // ❌ DON'T create HttpClient this way!
        client.BaseAddress = new Uri(ConfigurationManager.AppSettings["ApiUrl"]);

        var response = client.GetAsync("/endpoint").Result;  // ❌ Blocking!
        return response.Content.ReadAsStringAsync().Result;
    }
}
```

**After:**
```csharp
public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ApiService> _logger;
    private readonly IOptions<ExternalApiOptions> _apiOptions;

    public ApiService(
        HttpClient httpClient,  // Injected by HttpClientFactory
        ILogger<ApiService> logger,
        IOptions<ExternalApiOptions> apiOptions)
    {
        _httpClient = httpClient;
        _logger = logger;
        _apiOptions = apiOptions;

        // Configure client
        _httpClient.BaseAddress = new Uri(_apiOptions.Value.BaseUrl);
        _httpClient.DefaultRequestHeaders.Add("X-API-Key", _apiOptions.Value.ApiKey);
    }

    public async Task<string> CallExternalApiAsync(string endpoint)
    {
        try
        {
            _logger.LogInformation("Calling external API: {Endpoint}", endpoint);

            var response = await _httpClient.GetAsync(endpoint);  // ✅ Async!
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();

            _logger.LogInformation("API call successful, received {Length} bytes", content.Length);
            return content;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error calling external API");
            throw;
        }
    }
}
```

**Register HttpClient in Program.cs:**
```csharp
builder.Services.AddHttpClient<IApiService, ApiService>()
    .AddTransientHttpErrorPolicy(policy =>
        policy.WaitAndRetryAsync(3, retryAttempt =>
            TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))));
```

## Verification

✅ All services have interfaces
✅ All services use constructor injection
✅ No ConfigurationManager usage
✅ All I/O operations are async
✅ Logging added throughout
✅ HttpClient injected via HttpClientFactory
✅ Error handling in place

## Next Steps

**Next:** Proceed to **Playbook 12: Update Views** for final UI updates.
