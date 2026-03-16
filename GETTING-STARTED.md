# Getting Started with UKHSA .NET Modernization

**5-minute guide to understanding and using this repository**

---

## What Am I Looking At?

This repository demonstrates how to modernize legacy .NET Framework 4.8 applications to modern .NET 8, with a focus on eliminating security risks from storing secrets in source control.

**The Big Picture:**
1. **LegacyMvcApp/** shows the OLD way (secrets in files - bad ❌)
2. **ModernizedApp/** shows the NEW way (secrets in Azure Key Vault - good ✅)
3. **MigrationPlaybooks/** shows HOW to get from old to new
4. **DemoGuide/** shows how to PRESENT this to others

---

## Choose Your Path

### 🎤 "I'm Presenting This Demo"

**You need:** Confidence to show engineers the security improvements and migration process.

**Start here:**
1. Read [DemoGuide/00-Demo-Overview.md](DemoGuide/00-Demo-Overview.md)
2. Review [DemoGuide/01-Preparation-Checklist.md](DemoGuide/01-Preparation-Checklist.md)
3. Follow [DemoGuide/02-Presentation-Script.md](DemoGuide/02-Presentation-Script.md) during demo
4. Keep [DemoGuide/Glossary-DotNet-Terms.md](DemoGuide/Glossary-DotNet-Terms.md) open for terminology

**Time needed:** 1 hour to prepare, 60-minute demo

**Don't worry:** You don't need to be a .NET expert. The script walks you through everything.

---

### 👨‍💻 "I'm Migrating My Application"

**You need:** Step-by-step guidance to modernize your .NET Framework app.

**Start here:**
1. Read [MigrationPlaybooks/00-Overview.md](MigrationPlaybooks/00-Overview.md)
2. Complete [MigrationPlaybooks/01-PreMigration-Assessment.md](MigrationPlaybooks/01-PreMigration-Assessment.md)
3. Follow playbooks 02-15 in order
4. Reference [ModernizedApp/](ModernizedApp/) for working examples

**Time needed:** 5-6 weeks for typical application

**Key resources:**
- [MigrationPlaybooks/QuickReference-CommandCheatsheet.md](MigrationPlaybooks/QuickReference-CommandCheatsheet.md) - Common commands
- [MigrationPlaybooks/Troubleshooting-CommonIssues.md](MigrationPlaybooks/Troubleshooting-CommonIssues.md) - Solutions to problems

---

### 🔍 "I Want to Understand the Problem"

**You need:** To see what's wrong with the legacy approach.

**Do this:**
1. Open `LegacyMvcApp/Web.config`
2. Look at lines 15-30 (appSettings) and 50-60 (connectionStrings)
3. Notice: API keys, passwords, and credentials in plain text
4. Realize: This file is committed to Git (everyone can see these secrets!)

**Now see the solution:**
1. Open `ModernizedApp/appsettings.json`
2. Notice: NO secrets! Just configuration structure
3. Read `ModernizedApp/Program.cs` lines 20-30
4. See: Secrets loaded from Azure Key Vault at runtime

**The "aha!" moment:** Secrets never touch source control in the modern approach.

---

### 📚 "I Want to Learn Modern .NET Patterns"

**You need:** Reference code showing best practices.

**Explore:**
1. [ModernizedApp/README.md](ModernizedApp/README.md) - Comprehensive overview
2. [ModernizedApp/Program.cs](ModernizedApp/Program.cs) - Modern hosting (heavily commented)
3. [ModernizedApp/Models/Configuration/](ModernizedApp/Models/Configuration/) - Options pattern
4. [ModernizedApp/Services/DataService.cs](ModernizedApp/Services/DataService.cs) - Dependency injection
5. [ModernizedApp/Controllers/HomeController.cs](ModernizedApp/Controllers/HomeController.cs) - Modern controller

**Key concepts explained:**
- Options Pattern (strongly-typed configuration)
- Dependency Injection (built-in DI container)
- Managed Identity (passwordless authentication)
- Azure Key Vault integration

---

### 👔 "I'm a Manager Evaluating This"

**You need:** To understand the business case and timeline.

**Read these sections:**
1. [README.md](README.md) - "The Security Problem (Why Modernize?)" section
2. [README.md](README.md) - "Migration Timeline" section (5-6 weeks typical)
3. [DemoGuide/04-FAQ-Answers.md](DemoGuide/04-FAQ-Answers.md) - "Migration Planning" section
4. [DemoGuide/03-Talking-Points.md](DemoGuide/03-Talking-Points.md) - "For Management" section

**Key points:**
- **Security:** Eliminates secrets from source control (major risk reduction)
- **Compliance:** Audit trails for all secret access
- **Operational:** Rotate secrets without code changes
- **Timeline:** 5-6 weeks for medium application
- **Cost:** Azure Key Vault ~$3-5/month, one-time migration effort

---

## Quick Comparison: See the Difference

**Open these two files side-by-side:**

| Legacy (BAD ❌) | Modern (GOOD ✅) |
|----------------|-----------------|
| `LegacyMvcApp/Web.config` | `ModernizedApp/appsettings.json` |
| Contains secrets, passwords, API keys | Contains zero secrets |
| Committed to Git | Safe to commit |

**Open these two files to see code differences:**

| Legacy (BAD ❌) | Modern (GOOD ✅) |
|----------------|-----------------|
| `LegacyMvcApp/Global.asax.cs` | `ModernizedApp/Program.cs` |
| Complex startup, static config | Simple, clear, injected config |

**The modern approach is:**
- More secure (no secrets in files)
- Simpler (less boilerplate)
- More maintainable (dependency injection, type safety)
- More testable (everything is injected)

---

## Common Questions Answered Quickly

### "How long does migration take?"
**Answer:** 5-6 weeks for a typical application (5-10 controllers). Smaller apps: 2-3 weeks. Larger apps: 10-12 weeks.

### "Can I do it incrementally?"
**Answer:** Yes! You can run both .NET Framework and .NET 8 side-by-side, migrating features gradually. Some teams run hybrid for 6-12 months.

### "Do I need Azure?"
**Answer:** The specific Key Vault and Managed Identity steps require Azure. The general patterns (DI, Options, etc.) work anywhere, but you'd use different secret storage (AWS Secrets Manager, HashiCorp Vault, etc.).

### "Will my database schema change?"
**Answer:** No! Database schema stays the same. You're just changing HOW you connect (Managed Identity instead of passwords).

### "What if I get stuck?"
**Answer:**
- Check [MigrationPlaybooks/Troubleshooting-CommonIssues.md](MigrationPlaybooks/Troubleshooting-CommonIssues.md)
- Review the relevant playbook's "Common Issues" section
- Reference [ModernizedApp/](ModernizedApp/) for working examples
- Consult the UKHSA modernization team

### "Can I see a quick demo?"
**Answer:** Yes!
1. Run: `cd ModernizedApp && dotnet run`
2. Open: https://localhost:5001
3. Compare the running app with the legacy code

---

## Repository Navigation

### Where to Find Things

**Want to see the problem?**
→ [LegacyMvcApp/Web.config](LegacyMvcApp/Web.config)

**Want to see the solution?**
→ [ModernizedApp/](ModernizedApp/)

**Want step-by-step migration instructions?**
→ [MigrationPlaybooks/](MigrationPlaybooks/)

**Want to present this to others?**
→ [DemoGuide/](DemoGuide/)

**Need a specific command?**
→ [MigrationPlaybooks/QuickReference-CommandCheatsheet.md](MigrationPlaybooks/QuickReference-CommandCheatsheet.md)

**Hit a problem?**
→ [MigrationPlaybooks/Troubleshooting-CommonIssues.md](MigrationPlaybooks/Troubleshooting-CommonIssues.md)

**Don't understand a term?**
→ [DemoGuide/Glossary-DotNet-Terms.md](DemoGuide/Glossary-DotNet-Terms.md)

---

## What to Do Next

Based on your role, your next step is:

### If Presenting
→ Read [DemoGuide/00-Demo-Overview.md](DemoGuide/00-Demo-Overview.md)

### If Migrating
→ Read [MigrationPlaybooks/00-Overview.md](MigrationPlaybooks/00-Overview.md)

### If Learning
→ Explore [ModernizedApp/README.md](ModernizedApp/README.md)

### If Evaluating
→ Review [README.md](README.md) "The Security Problem" section

---

## Key Takeaways

**The Problem:**
Legacy .NET Framework apps store secrets in Web.config files committed to source control. Anyone with repository access sees production database passwords, API keys, and credentials.

**The Solution:**
Modern .NET 8 apps store secrets in Azure Key Vault, accessed via Managed Identity (no passwords!). Zero secrets in source control.

**This Repository:**
- Shows both approaches (LegacyMvcApp vs. ModernizedApp)
- Provides 15 step-by-step migration playbooks
- Includes complete presentation materials
- Offers troubleshooting and quick references

**The Result:**
Secure, maintainable, compliant applications ready for the future.

---

## Need More Help?

- **General questions:** Read [README.md](README.md)
- **Presentation help:** See [DemoGuide/04-FAQ-Answers.md](DemoGuide/04-FAQ-Answers.md)
- **Migration help:** Check [MigrationPlaybooks/Troubleshooting-CommonIssues.md](MigrationPlaybooks/Troubleshooting-CommonIssues.md)
- **Technical deep-dive:** Explore [ModernizedApp/README.md](ModernizedApp/README.md)
- **UKHSA team:** Contact through internal channels

---

## Summary: Your Next Action

**Right now, you should:**

1. **If presenting** → Open [DemoGuide/00-Demo-Overview.md](DemoGuide/00-Demo-Overview.md)
2. **If migrating** → Open [MigrationPlaybooks/00-Overview.md](MigrationPlaybooks/00-Overview.md)
3. **If learning** → Open [ModernizedApp/README.md](ModernizedApp/README.md)
4. **If deciding** → Read [README.md](README.md) "The Security Problem" section

**The most important thing:** Understand that legacy apps have a serious security problem (secrets in source control), and modern patterns solve it completely.

---

**Questions?** Everything you need is in this repository. Start with the path that matches your role above, and the guides will take you from there.

**Ready?** Pick your path and let's get started! 🚀
