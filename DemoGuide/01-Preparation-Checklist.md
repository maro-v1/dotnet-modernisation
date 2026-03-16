# Preparation Checklist

Complete these steps 1 hour before your demo.

## Environment Setup

### 1. Verify Applications Run

```bash
# Test ModernizedApp
cd ModernizedApp
dotnet run
# Should start on https://localhost:5001

# Open in browser - verify it loads
# Press Ctrl+C to stop
```

**If it doesn't start:**
- Check .NET 8 SDK installed: `dotnet --version`
- Check errors in console
- Have screenshots ready as backup

### 2. Open Required Files

**In VS Code or your editor, open:**
- `LegacyMvcApp/Web.config` - to show secrets
- `LegacyMvcApp/Global.asax.cs` - to show old startup
- `LegacyMvcApp/Controllers/HomeController.cs` - to show ConfigurationManager usage
- `ModernizedApp/Program.cs` - to show modern startup
- `ModernizedApp/appsettings.json` - to show NO secrets
- `ModernizedApp/Models/Configuration/ExternalApiOptions.cs` - to show Options pattern

### 3. Browser Tabs

**Open these tabs:**
- https://localhost:5001 (ModernizedApp running)
- Azure Portal → Your Key Vault (to show secrets stored)
- This demo guide (for reference during presentation)

### 4. Optional: Presentation Slides

If you have slides, have them ready. If not, this demo works without slides - the code speaks for itself.

## Materials Checklist

Print or have accessible:
- [ ] This preparation checklist
- [ ] Presentation script (02-Presentation-Script.md)
- [ ] Talking points (03-Talking-Points.md)
- [ ] FAQ answers (04-FAQ-Answers.md)
- [ ] Glossary (Glossary-DotNet-Terms.md)

## Audience Information

Know your audience:
- [ ] Technical level (junior/mid/senior engineers?)
- [ ] Current .NET knowledge (.NET Framework experience?)
- [ ] Pain points (What problems do they face?)
- [ ] Time allocated for demo
- [ ] Q&A time available

## Demo Notes

Write quick notes:
- Customer/project specific examples?
- Specific security concerns they have?
- Any applications they're considering migrating?

## Technical Backup Plan

If live demo fails:
- [ ] Screenshots of running application ready
- [ ] Code snippets copied to document
- [ ] Azure Portal screenshots of Key Vault

## 5 Minutes Before

- [ ] Close unnecessary applications
- [ ] Turn on Do Not Disturb
- [ ] Increase terminal/editor font size for visibility
- [ ] Have water nearby
- [ ] Take a deep breath - you're ready!

## Quick Test Script

Run this 5 minutes before demo:

```bash
# 1. Check .NET works
dotnet --version
# Should show 8.0.x

# 2. Start ModernizedApp
cd ModernizedApp && dotnet run &
# Should start successfully

# 3. Open in browser
open https://localhost:5001
# Should load without errors

# 4. Stop app
# Press Ctrl+C in terminal
```

**If all checks pass, you're ready! ✅**
