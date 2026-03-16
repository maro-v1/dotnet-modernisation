# Playbook 08: Migrate Azure AD Authentication

## Objective

Update Azure AD authentication from legacy OWIN middleware to modern Microsoft.Identity.Web, with ClientSecret stored in Key Vault.

## Prerequisites

- ✅ Completed Playbook 05 (Key Vault with ClientSecret stored)
- ✅ Azure AD App Registration exists
- ✅ Current application uses Azure AD authentication

## Estimated Time

1-2 hours

**Note:** If your application doesn't use Azure AD authentication, skip this playbook.

## Steps

### Step 1: Document Current Azure AD Configuration

**From Legacy Web.config:**
```xml
<appSettings>
  <add key="ida:ClientId" value="12345678-1234-1234-1234-123456789012" />
  <add key="ida:Tenant" value="contoso.onmicrosoft.com" />
  <add key="ida:ClientSecret" value="secret-value" /> <!-- DANGER! -->
  <add key="ida:RedirectUri" value="https://localhost:44300/" />
</appSettings>
```

**Document these values - you'll need them.**

### Step 2: Store ClientSecret in Key Vault

```bash
KEY_VAULT_NAME="your-key-vault"

# Add Azure AD Client Secret to Key Vault
az keyvault secret set \
  --vault-name $KEY_VAULT_NAME \
  --name "AzureAd--ClientSecret" \
  --value "your-actual-client-secret-from-web-config"

# Verify
az keyvault secret list --vault-name $KEY_VAULT_NAME --query "[?name=='AzureAd--ClientSecret']"
```

### Step 3: Remove Legacy OWIN Packages

```bash
cd YourApp

# Remove old packages
dotnet remove package Microsoft.Owin.Security.OpenIdConnect
dotnet remove package Microsoft.Owin.Security.Cookies
dotnet remove package Microsoft.Owin
dotnet remove package Microsoft.Owin.Host.SystemWeb
```

**Delete these files:**
- `Startup.Auth.cs`
- `Startup.cs`
- Any OWIN-related middleware files

### Step 4: Add Modern Authentication Packages

```bash
# Add Microsoft.Identity.Web
dotnet add package Microsoft.Identity.Web
dotnet add package Microsoft.Identity.Web.UI

# Verify
dotnet list package | grep Microsoft.Identity
```

### Step 5: Update appsettings.json

```json
{
  "AzureAd": {
    "Instance": "https://login.microsoftonline.com/",
    "TenantId": "your-tenant-id-or-domain",
    "ClientId": "your-client-id",
    "Domain": "contoso.onmicrosoft.com",
    "CallbackPath": "/signin-oidc",
    "SignedOutCallbackPath": "/signout-callback-oidc"
    // ClientSecret comes from Key Vault!
  }
}
```

**For local development, add to User Secrets:**
```bash
dotnet user-secrets set "AzureAd:ClientSecret" "your-client-secret"
```

### Step 6: Configure Authentication in Program.cs

**Update Program.cs:**
```csharp
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;

var builder = WebApplication.CreateBuilder(args);

// ... Key Vault configuration (already done) ...

// ============================================================================
// AUTHENTICATION - Microsoft.Identity.Web
// ============================================================================

builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"));

// Add authorization
builder.Services.AddAuthorization();

// Add MVC with Microsoft Identity UI (sign-in/sign-out pages)
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages()
    .AddMicrosoftIdentityUI();

// ... rest of configuration ...

var app = builder.Build();

// ... middleware configuration ...

// IMPORTANT: Add these in the right order
app.UseAuthentication();  // WHO are you?
app.UseAuthorization();   // WHAT can you do?

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();  // Required for Microsoft Identity UI

app.Run();
```

### Step 7: Update Controllers to Use [Authorize]

```csharp
using Microsoft.AspNetCore.Authorization;

[Authorize]  // Require authentication for this controller
public class SecureController : Controller
{
    public IActionResult Index()
    {
        // User is authenticated - can access User.Identity.Name
        var userName = User.Identity?.Name;
        var email = User.FindFirst("preferred_username")?.Value;

        return View();
    }
}

// Public controller (no [Authorize])
public class HomeController : Controller
{
    public IActionResult Index()
    {
        // Public - no authentication required
        return View();
    }
}
```

### Step 8: Update Layout for Sign-In/Sign-Out

**Update Views/Shared/_Layout.cshtml:**
```cshtml
<!DOCTYPE html>
<html>
<head>
    <title>@ViewData["Title"] - Your App</title>
</head>
<body>
    <header>
        <nav>
            <a asp-controller="Home" asp-action="Index">Home</a>

            @if (User.Identity?.IsAuthenticated == true)
            {
                <span>Welcome, @User.Identity.Name</span>
                <a asp-area="MicrosoftIdentity" asp-controller="Account" asp-action="SignOut">Sign Out</a>
            }
            else
            {
                <a asp-area="MicrosoftIdentity" asp-controller="Account" asp-action="SignIn">Sign In</a>
            }
        </nav>
    </header>

    <main>
        @RenderBody()
    </main>
</body>
</html>
```

### Step 9: Update App Registration Redirect URIs

**In Azure Portal:**
1. Go to Azure AD → App Registrations → Your App
2. Click "Authentication" → "Platform configurations" → "Web"
3. Update Redirect URIs:
   - Add: `https://localhost:5001/signin-oidc`
   - Add: `https://your-app.azurewebsites.net/signin-oidc` (production)
4. Front-channel logout URL:
   - Add: `https://localhost:5001/signout-callback-oidc`
   - Add: `https://your-app.azurewebsites.net/signout-callback-oidc`
5. Click "Save"

## Verification

✅ Legacy OWIN packages removed
✅ Microsoft.Identity.Web packages added
✅ Azure AD configuration in appsettings.json
✅ ClientSecret in Key Vault (not in appsettings.json)
✅ Authentication configured in Program.cs
✅ [Authorize] attributes on protected controllers
✅ Sign In/Sign Out links in layout
✅ App Registration redirect URIs updated

**Test authentication:**
```bash
# Run the app
dotnet run

# Navigate to a protected page
# Should redirect to Microsoft login
# After login, should redirect back to app
```

## Common Issues

**Issue:** "AADSTS50011: The reply URL specified in the request does not match..."

**Solution:** Update redirect URIs in App Registration (Step 9).

**Issue:** "IDX20803: Unable to obtain configuration from PII is hidden..."

**Solution:** Check TenantId and ClientId are correct in appsettings.json.

**Issue:** "The client secret has expired"

**Solution:** Rotate the secret in Azure AD and update Key Vault:
```bash
# Generate new secret in Azure Portal
# Update Key Vault
az keyvault secret set --vault-name $KEY_VAULT_NAME --name "AzureAd--ClientSecret" --value "new-secret"
```

## For Presenters

**Key Points:**
- "Microsoft.Identity.Web is the modern, supported library"
- "OWIN is legacy - Microsoft.Identity.Web is the future"
- "ClientSecret in Key Vault - can rotate without code changes"
- "Built-in UI for sign-in/sign-out - zero custom code needed"

**Before/After:**

| Aspect | Legacy (OWIN) | Modern (Microsoft.Identity.Web) |
|--------|---------------|--------------------------------|
| Package | Microsoft.Owin.* | Microsoft.Identity.Web |
| Configuration | Startup.Auth.cs + Web.config | Program.cs + appsettings.json |
| Secret Storage | Web.config | Key Vault |
| UI | Custom implementation | Built-in |
| Support | ⚠️ Maintenance mode | ✅ Actively developed |

## Next Steps

**Congratulations!** You've completed the configuration and Azure setup phase.

**Next:** Proceed to **Playbook 09: Implement Dependency Injection** to start migrating your code to use modern DI patterns.

**Phase 2 Complete:**
- ✅ Configuration migrated from Web.config
- ✅ Secrets in Key Vault
- ✅ Managed Identity configured
- ✅ Database connections passwordless
- ✅ Authentication modernized

**Phase 3 Ahead:** Code migration (Controllers, Services, Business Logic)
