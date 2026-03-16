# Playbook 02: Setup Development Environment

## Objective

Install and configure all necessary tools and software for .NET 8 development. By the end of this playbook, your development machine will be ready to build, run, and deploy modern .NET 8 applications.

## Prerequisites

- ✅ Windows 10/11, macOS, or Linux
- ✅ Administrator/sudo access on your machine
- ✅ Internet connection for downloads
- ✅ Completed Playbook 01 (Pre-Migration Assessment)

## Estimated Time

30-60 minutes (depending on download speeds and current setup)

## Why This Matters

Having the right tools configured correctly saves hours of troubleshooting later. This playbook ensures everyone on the team has a consistent development environment.

**For Presenters:** Show that .NET 8 development is modern and cross-platform. The same tools work on Windows, Mac, and Linux.

## Steps

### Step 1: Install .NET 8 SDK

The .NET 8 SDK includes everything needed to build, run, and publish .NET applications.

#### Windows

1. Download .NET 8 SDK from: https://dot.net/download
2. Click "Download .NET 8.0 SDK (x64)"
3. Run the installer
4. Follow the installation wizard

#### macOS

```bash
# Using Homebrew (recommended)
brew install --cask dotnet-sdk

# Or download from https://dot.net/download
```

#### Linux (Ubuntu/Debian)

```bash
# Add Microsoft package repository
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

# Install .NET 8 SDK
sudo apt-get update
sudo apt-get install -y dotnet-sdk-8.0
```

#### Verify Installation

```bash
dotnet --version
# Should output: 8.0.xxx

dotnet --list-sdks
# Should show: 8.0.xxx [path]

dotnet --info
# Shows detailed .NET installation info
```

**Expected Output:**
```
.NET SDK:
 Version:   8.0.100
 Commit:    abc123def
...
```

### Step 2: Install or Update Visual Studio / VS Code

Choose ONE of the following based on your preference:

#### Option A: Visual Studio 2022 (Windows/Mac)

**Windows:**
1. Download from: https://visualstudio.microsoft.com/downloads/
2. Install "Visual Studio 2022" (Community, Professional, or Enterprise)
3. During installation, select workloads:
   - ✅ ASP.NET and web development
   - ✅ Azure development
   - ✅ .NET desktop development

**macOS:**
1. Download Visual Studio 2022 for Mac
2. Install with Web Development workload

**Verify:**
- Open Visual Studio
- Create New Project → Should see ".NET 8" templates
- Tools → Options → Environment → Check version is 17.8+

#### Option B: Visual Studio Code (All Platforms)

**Install VS Code:**
```bash
# macOS (Homebrew)
brew install --cask visual-studio-code

# Windows: Download from https://code.visualstudio.com/
# Linux: Use package manager or snap
```

**Install Required Extensions:**

Open VS Code and install these extensions:
1. **C# Dev Kit** (Microsoft) - Essential for C# development
2. **C#** (Microsoft) - Language support
3. **Azure Account** (Microsoft) - Azure integration
4. **Azure Resources** (Microsoft) - Manage Azure resources
5. **.NET Install Tool** (Microsoft) - SDK management

**Install via Command Palette:**
```
Ctrl+Shift+P (Cmd+Shift+P on Mac)
Type: "Extensions: Install Extensions"
Search and install each extension above
```

**Verify:**
```bash
# Open VS Code
code .

# In VS Code terminal, verify .NET
dotnet --version
# Should show 8.0.xxx
```

### Step 3: Install Azure CLI

The Azure CLI is essential for managing Azure resources (Key Vault, App Service, etc.).

#### Windows

```powershell
# Download and run the MSI installer
# https://aka.ms/installazurecliwindows

# Or use winget
winget install Microsoft.AzureCLI
```

#### macOS

```bash
brew update && brew install azure-cli
```

#### Linux

```bash
curl -sL https://aka.ms/InstallAzureCLIDeb | sudo bash
```

#### Verify Installation

```bash
az --version
# Should show azure-cli version 2.50.0 or higher

# Login to Azure
az login
# Opens browser for authentication

# Verify you're logged in
az account show
# Shows your Azure subscription details
```

**Expected Output:**
```json
{
  "id": "subscription-id",
  "name": "Your Subscription Name",
  "state": "Enabled",
  "tenantId": "tenant-id"
}
```

### Step 4: Install Git (if not already installed)

```bash
# Check if Git is installed
git --version

# If not installed:

# Windows
winget install Git.Git

# macOS
brew install git

# Linux
sudo apt-get install git
```

**Configure Git:**
```bash
git config --global user.name "Your Name"
git config --global user.email "your.email@example.com"
```

### Step 5: Install Entity Framework Core Tools (Optional but Recommended)

If you use Entity Framework for database access:

```bash
# Install global EF Core tools
dotnet tool install --global dotnet-ef

# Verify installation
dotnet ef --version
# Should show: Entity Framework Core .NET Command-line Tools 8.0.x
```

**These tools enable database migrations:**
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Step 6: Configure User Secrets for Local Development

User Secrets allow you to store secrets locally without committing them to source control.

#### Setup User Secrets

```bash
# Navigate to your project folder (will do this later in Playbook 03)
cd YourModernApp

# Initialize user secrets
dotnet user-secrets init

# Verify
dotnet user-secrets list
# Should show: "No secrets configured for this application"
```

**Where are secrets stored?**
- **Windows:** `%APPDATA%\Microsoft\UserSecrets\<user_secrets_id>\secrets.json`
- **macOS/Linux:** `~/.microsoft/usersecrets/<user_secrets_id>/secrets.json`

These files are OUTSIDE your project folder and never committed to Git!

#### Add Sample Secrets

```bash
# Add a test secret
dotnet user-secrets set "TestSecret" "TestValue"

# List secrets
dotnet user-secrets list
# Shows: TestSecret = TestValue

# Remove a secret
dotnet user-secrets remove "TestSecret"
```

**You'll add real secrets in Playbook 04.**

### Step 7: Install Optional but Useful Tools

#### Azure Data Studio (for database management)

Download from: https://aka.ms/azuredatastudio

**Benefits:**
- Visual database management
- Query editor with IntelliSense
- Cross-platform
- Better than SQL Server Management Studio for modern dev

#### Postman or Insomnia (for API testing)

**Postman:**
- Download from: https://www.postman.com/downloads/

**Insomnia:**
- Download from: https://insomnia.rest/download

**Use for:**
- Testing API endpoints
- Debugging authentication flows
- Verifying external API integrations

#### .NET Upgrade Assistant (Optional)

Helps analyze and upgrade existing projects:

```bash
dotnet tool install --global upgrade-assistant

# Analyze a project
upgrade-assistant analyze YourLegacyApp.csproj
```

### Step 8: Configure PowerShell (Windows) or Terminal (Mac/Linux)

#### Windows: Install PowerShell 7

```powershell
winget install Microsoft.PowerShell
```

**Why?** PowerShell 7 is cross-platform and has better Azure CLI integration.

#### macOS/Linux: Configure Terminal

Use your preferred terminal (Terminal, iTerm2, etc.). Ensure you have:

```bash
# Check shell
echo $SHELL

# Recommended: zsh or bash
```

#### Add Useful Aliases

Add to your shell profile (~/.bashrc, ~/.zshrc, or PowerShell profile):

```bash
# .NET aliases
alias dnb='dotnet build'
alias dnr='dotnet run'
alias dnt='dotnet test'
alias dnp='dotnet publish'

# Azure aliases
alias azl='az login'
alias azls='az account show'

# Git aliases
alias gs='git status'
alias gp='git pull'
```

### Step 9: Verify Complete Setup

Run this verification script to confirm everything is installed:

```bash
echo "=== .NET SDK ==="
dotnet --version

echo ""
echo "=== Azure CLI ==="
az --version | head -n 1

echo ""
echo "=== Git ==="
git --version

echo ""
echo "=== EF Core Tools ==="
dotnet ef --version

echo ""
echo "=== Azure Login Status ==="
az account show --query "name" -o tsv

echo ""
echo "=== .NET Workloads ==="
dotnet workload list
```

**Expected Output (all should succeed):**
```
=== .NET SDK ===
8.0.100

=== Azure CLI ===
azure-cli 2.54.0

=== Git ===
git version 2.42.0

=== EF Core Tools ===
Entity Framework Core .NET Command-line Tools 8.0.0

=== Azure Login Status ===
Your Subscription Name

=== .NET Workloads ===
[List of installed workloads]
```

### Step 10: Create a Test .NET 8 Application

Verify you can create and run a .NET 8 application:

```bash
# Create a test folder
mkdir ~/dotnet8-test
cd ~/dotnet8-test

# Create a new web application
dotnet new webapp -n TestApp

# Navigate to the project
cd TestApp

# Run the application
dotnet run
```

**Expected Output:**
```
Building...
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

**Open in browser:** https://localhost:5001

You should see a "Welcome to ASP.NET Core" page. If so, your setup is complete!

**Clean up:**
```bash
cd ~
rm -rf ~/dotnet8-test
```

## Verification

After completing this playbook, verify:

✅ .NET 8 SDK installed and working (`dotnet --version` shows 8.0+)
✅ Visual Studio 2022 or VS Code installed with C# extensions
✅ Azure CLI installed and authenticated (`az account show` works)
✅ Git installed and configured
✅ EF Core tools installed (optional)
✅ User Secrets initialized
✅ Test application runs successfully

## Common Issues

### Issue: .NET SDK not found after installation

**Symptom:** `dotnet: command not found` or `'dotnet' is not recognized`

**Solution:**
1. Close and reopen your terminal/command prompt
2. Check PATH: `echo $PATH` (Mac/Linux) or `$env:PATH` (Windows)
3. Reinstall .NET SDK and restart computer
4. Verify installation directory exists

### Issue: Azure CLI login fails

**Symptom:** `az login` opens browser but authentication fails

**Solution:**
1. Clear browser cache and cookies
2. Try: `az login --use-device-code` (alternative auth method)
3. Check corporate firewall/proxy settings
4. Ensure you have an Azure subscription

### Issue: Visual Studio doesn't show .NET 8 templates

**Symptom:** Creating new project doesn't show .NET 8 options

**Solution:**
1. Update Visual Studio to latest version (17.8+)
2. Verify .NET 8 SDK is installed: `dotnet --list-sdks`
3. In Visual Studio: Tools → Options → Projects and Solutions → .NET Core → Check for updates
4. Restart Visual Studio

### Issue: User Secrets not working

**Symptom:** `dotnet user-secrets` command not recognized

**Solution:**
1. Must be in a project folder with a .csproj file
2. Run `dotnet user-secrets init` first
3. Check that <UserSecretsId> exists in .csproj file

### Issue: Port 5001 already in use

**Symptom:** `Failed to bind to address https://localhost:5001`

**Solution:**
```bash
# Find process using port 5001
# Windows:
netstat -ano | findstr :5001

# Mac/Linux:
lsof -i :5001

# Kill the process or use a different port
dotnet run --urls "https://localhost:7001"
```

## For Presenters

**Key Talking Points:**
- ".NET 8 is truly cross-platform - same tools on Windows, Mac, and Linux"
- "Azure CLI makes cloud management scriptable and repeatable"
- "User Secrets keep local dev secrets safe - they're never committed to Git"
- "Modern tooling is free - VS Code + C# Dev Kit costs nothing"

**Demo Flow:**
1. Show `dotnet --version` to prove .NET 8 is installed
2. Run `az account show` to show Azure connectivity
3. Create a simple webapp with `dotnet new webapp`
4. Run it and show in browser
5. Emphasize: "This entire setup took 30 minutes, and now we can build modern cloud apps"

## Next Steps

Congratulations! Your development environment is ready for .NET 8 development.

**Next:** Proceed to **Playbook 03: Create New .NET 8 Project** to set up your modernized application structure.

**What to bring:**
- Your assessment document from Playbook 01
- Access to your legacy application source code
- Coffee ☕ - we're about to start building!
