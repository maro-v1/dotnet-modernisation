# Playbook 10: Migrate Controllers

## Objective

Update all controllers to use dependency injection, modern async patterns, and proper error handling.

## Prerequisites

- ✅ Completed Playbook 09 (Dependency Injection implemented)
- ✅ Services registered in Program.cs

## Estimated Time

1-2 hours (depending on number of controllers)

## Steps

### Step 1: List All Controllers

```bash
find ./Controllers -name "*Controller.cs" | sort
```

Create a checklist of controllers to migrate.

### Step 2: Update Controller Base Pattern

**Legacy pattern:**
```csharp
public class HomeController : Controller
{
    public ActionResult Index()
    {
        var service = new DataService();
        var config = ConfigurationManager.AppSettings["Setting"];
        return View();
    }
}
```

**Modern pattern:**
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
            _logger.LogInformation("Index action called");
            var data = await _dataService.GetDataAsync();
            return View(data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Index action");
            return View("Error");
        }
    }
}
```

### Step 3: Convert Synchronous Actions to Async

**Before:**
```csharp
public ActionResult GetPatients()
{
    var patients = _dataService.GetPatients();  // Blocking!
    return View(patients);
}
```

**After:**
```csharp
public async Task<IActionResult> GetPatients()
{
    var patients = await _dataService.GetPatientsAsync();  // Non-blocking
    return View(patients);
}
```

### Step 4: Replace ViewBag/ViewData with View Models

**Better practice:**
```csharp
// Create a view model
public class PatientIndexViewModel
{
    public List<Patient> Patients { get; set; }
    public int TotalCount { get; set; }
    public string Message { get; set; }
}

// Use in controller
public async Task<IActionResult> Index()
{
    var patients = await _dataService.GetPatientsAsync();

    var viewModel = new PatientIndexViewModel
    {
        Patients = patients,
        TotalCount = patients.Count,
        Message = "Patient list loaded successfully"
    };

    return View(viewModel);
}

// View is strongly-typed
@model PatientIndexViewModel

<h1>Patients (@Model.TotalCount)</h1>
<p>@Model.Message</p>
```

### Step 5: Add Proper Error Handling

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(Patient patient)
{
    if (!ModelState.IsValid)
    {
        return View(patient);
    }

    try
    {
        await _dataService.CreatePatientAsync(patient);
        _logger.LogInformation("Patient created successfully: {PatientId}", patient.Id);

        TempData["Success Message"] = "Patient created successfully";
        return RedirectToAction(nameof(Index));
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error creating patient");
        ModelState.AddModelError("", "An error occurred while creating the patient");
        return View(patient);
    }
}
```

### Step 6: Update All Controllers Systematically

For each controller:
1. Add constructor with injected dependencies
2. Convert actions to async
3. Add logging
4. Replace ConfigurationManager with IOptions
5. Add proper error handling
6. Test the controller

## Verification

✅ All controllers use constructor injection
✅ All actions are async where appropriate
✅ Logging added to all actions
✅ No ConfigurationManager usage
✅ Proper error handling in place
✅ All controllers tested

## Next Steps

**Next:** Proceed to **Playbook 11: Migrate Services & Business Logic**.
