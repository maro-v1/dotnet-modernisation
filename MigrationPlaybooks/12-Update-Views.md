# Playbook 12: Update Views

## Objective

Make minimal necessary updates to Razor views for .NET 8 compatibility. Good news: Most views work without changes!

## Prerequisites

- ✅ Controllers migrated (Playbook 10)
- ✅ Services migrated (Playbook 11)

## Estimated Time

30-60 minutes

## Key Point

**Most Razor views work unchanged in .NET 8!** You mainly need to:
1. Update _ViewImports.cshtml
2. Fix any broken references
3. Update authentication UI links

## Steps

### Step 1: Update _ViewImports.cshtml

```cshtml
@* Views/_ViewImports.cshtml *@
@using YourApp
@using YourApp.Models
@using Microsoft.AspNetCore.Identity
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

### Step 2: Update _ViewStart.cshtml

```cshtml
@* Views/_ViewStart.cshtml *@
@{
    Layout = "_Layout";
}
```

### Step 3: Update Authentication UI (if using Azure AD)

**In _Layout.cshtml or shared navigation:**

```cshtml
@if (User.Identity?.IsAuthenticated == true)
{
    <span>Hello, @User.Identity.Name</span>
    <a asp-area="MicrosoftIdentity" asp-controller="Account" asp-action="SignOut">Sign Out</a>
}
else
{
    <a asp-area="MicrosoftIdentity" asp-controller="Account" asp-action="SignIn">Sign In</a>
}
```

### Step 4: Update Tag Helpers (if needed)

Most tag helpers work the same, but verify:

```cshtml
@* These work unchanged: *@
<a asp-controller="Home" asp-action="Index">Home</a>
<form asp-action="Create" method="post">
    <input asp-for="Name" />
    <span asp-validation-for="Name"></span>
</form>
```

### Step 5: Test All Views

```bash
# Run the app
dotnet run

# Navigate to each page and verify:
# - Layout renders correctly
# - Navigation works
# - Forms submit successfully
# - Validation displays properly
```

## Verification

✅ _ViewImports.cshtml updated
✅ _ViewStart.cshtml updated
✅ Authentication UI updated (if applicable)
✅ All views render without errors
✅ Forms and validation work
✅ Tag helpers function correctly

## Common Issues

**Issue:** "@model" directive shows error

**Solution:** Ensure @model uses the full namespace:
```cshtml
@model YourApp.Models.Patient
```

**Issue:** Tag helpers not working

**Solution:** Verify _ViewImports.cshtml has:
```cshtml
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

## Next Steps

**Congratulations!** Code migration is complete.

**Next:** Proceed to **Playbook 13: Testing Modernized Application** to verify everything works.
