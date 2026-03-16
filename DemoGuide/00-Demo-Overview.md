# Demo Guide Overview

This guide helps you present the .NET modernization demo to engineers, even if you don't have deep .NET expertise.

## What This Demo Shows

You'll demonstrate:
1. **Security improvements** - Secrets in Key Vault, not source control
2. **Modern patterns** - Dependency Injection, Options pattern, async/await
3. **Passwordless authentication** - Managed Identity eliminates passwords
4. **Migration path** - Step-by-step playbooks engineers can follow

## Target Audience

- Backend engineers familiar with .NET Framework
- Team leads planning modernization
- DevOps engineers managing deployments
- Anyone curious about modern .NET development

## Demo Duration

- **Short version:** 30 minutes (security focus)
- **Standard version:** 60 minutes (full walkthrough)
- **Extended version:** 90 minutes (with Q&A and deep-dives)

## What You'll Need

### Before the Demo
- ✅ ModernizedApp running locally (https://localhost:5001)
- ✅ LegacyMvcApp code open in editor
- ✅ Azure Portal open (show Key Vault)
- ✅ This demo guide printed or on second screen
- ✅ Water and confidence ☕

### Repository Structure
```
ukhsa-dotnet-modernisation/
├── LegacyMvcApp/          # The "before" - show problems
├── ModernizedApp/         # The "after" - show solutions
├── MigrationPlaybooks/    # How to get from before to after
└── DemoGuide/            # You are here!
```

## Demo Flow (60-minute version)

1. **Introduction** (5 min) - Why modernize?
2. **Legacy Problems** (10 min) - Show Web.config secrets
3. **Modern Solutions** (20 min) - Show ModernizedApp patterns
4. **Migration Process** (15 min) - Walk through playbooks
5. **Benefits Summary** (5 min) - What they'll gain
6. **Q&A** (5 min) - Answer questions

## Key Messages

**For Technical Audiences:**
- "Configuration becomes type-safe and testable"
- "Built-in DI eliminates third-party dependencies"
- "Managed Identity means zero password management"

**For Management:**
- "Reduced security risk - no secrets in code"
- "Faster deployment - no configuration changes"
- "Lower maintenance - Microsoft handles authentication"

## Files in This Guide

- **00-Demo-Overview.md** - You are here
- **01-Preparation-Checklist.md** - Pre-demo setup
- **02-Presentation-Script.md** - Detailed walkthrough
- **03-Talking-Points.md** - Key messages by topic
- **04-FAQ-Answers.md** - Prepared answers to common questions
- **Glossary-DotNet-Terms.md** - Jargon explained simply

## Confidence Boosters

**You don't need to:**
- ❌ Know every .NET detail
- ❌ Live-code anything
- ❌ Answer every technical question on the spot

**You just need to:**
- ✅ Show the "before" vs "after" contrast
- ✅ Explain WHY modernization matters (security!)
- ✅ Point engineers to the playbooks
- ✅ Refer to the glossary when terminology comes up

## If Something Goes Wrong

1. **App won't start:** Show screenshots instead
2. **Question you can't answer:** "Great question! Let me connect you with our .NET specialist"
3. **Time running out:** Skip to Benefits Summary
4. **Lost your place:** Check the script (02-Presentation-Script.md)

## Next Steps

1. Read **01-Preparation-Checklist.md** to set up for demo
2. Review **02-Presentation-Script.md** for detailed walkthrough
3. Familiarize yourself with **03-Talking-Points.md**
4. Print or have **04-FAQ-Answers.md** handy during Q&A
5. Keep **Glossary-DotNet-Terms.md** open during presentation

Good luck! You've got this! 🚀
