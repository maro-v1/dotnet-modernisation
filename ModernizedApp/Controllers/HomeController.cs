using Microsoft.AspNetCore.Mvc;
using ModernizedApp.Services;

namespace ModernizedApp.Controllers;

/// <summary>
/// Home controller demonstrating modern MVC patterns in .NET 8
///
/// KEY DIFFERENCES FROM LEGACY:
/// 1. Constructor Injection instead of manual instantiation
/// 2. ILogger instead of Console.WriteLine or Debug.WriteLine
/// 3. Async actions for better scalability
/// 4. No base controller required (DI handles everything)
///
/// CONTRAST WITH LEGACY (LegacyMvcApp/Controllers/HomeController.cs):
/// - OLD: Uses ConfigurationManager directly (static, global, hard to test)
/// - NEW: Dependencies injected (testable, clear, isolated)
/// </summary>
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IDataService _dataService;

    /// <summary>
    /// Constructor Dependency Injection
    ///
    /// The DI container (configured in Program.cs) automatically provides these dependencies.
    /// No need to manually create instances or use service locators.
    ///
    /// BENEFITS:
    /// - Easy to test (can inject mocks)
    /// - Clear dependencies (constructor signature shows what's needed)
    /// - No hidden dependencies (unlike static ConfigurationManager)
    /// - Lifetime management handled by DI container
    /// </summary>
    public HomeController(
        ILogger<HomeController> logger,
        IDataService dataService)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _dataService = dataService ?? throw new ArgumentNullException(nameof(dataService));
    }

    /// <summary>
    /// Home page action
    ///
    /// MODERN ASYNC PATTERN:
    /// - Returns Task&lt;IActionResult&gt; for async operations
    /// - Allows non-blocking I/O for better scalability
    /// - Follows async/await best practices
    /// </summary>
    public async Task<IActionResult> Index()
    {
        try
        {
            _logger.LogInformation("Home page accessed");

            // Fetch data using injected service
            // Service handles all configuration access internally
            var patients = await _dataService.GetPatientsAsync();

            // Pass data to view
            return View(patients);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading home page");
            return View("Error");
        }
    }

    /// <summary>
    /// About page
    /// Demonstrates simple action without data fetching
    /// </summary>
    public IActionResult About()
    {
        _logger.LogInformation("About page accessed");

        ViewData["Message"] = "Modern .NET 8 Application";
        ViewData["Description"] = "This application demonstrates modern .NET patterns including dependency injection, configuration management, and Azure integration.";

        return View();
    }

    /// <summary>
    /// Error page
    /// </summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}
