# Quick Reference: Command Cheatsheet

Essential commands for .NET 8 modernization and Azure management.

## .NET CLI Commands

### Project Management
```bash
# Create new MVC project
dotnet new mvc -n ProjectName --framework net8.0

# Create solution
dotnet new sln -n SolutionName

# Add project to solution
dotnet sln add Project/Project.csproj

# List projects in solution
dotnet sln list
```

### Build & Run
```bash
# Restore dependencies
dotnet restore

# Build project
dotnet build

# Build in Release mode
dotnet build -c Release

# Run application
dotnet run

# Run with specific URL
dotnet run --urls "https://localhost:7001"

# Watch mode (auto-rebuild on changes)
dotnet watch run
```

### Package Management
```bash
# Add NuGet package
dotnet add package PackageName

# Add specific version
dotnet add package PackageName --version 1.2.3

# Remove package
dotnet remove package PackageName

# List packages
dotnet list package

# List outdated packages
dotnet list package --outdated
```

### User Secrets
```bash
# Initialize user secrets
dotnet user-secrets init

# Set a secret
dotnet user-secrets set "Section:Key" "value"

# List all secrets
dotnet user-secrets list

# Remove a secret
dotnet user-secrets remove "Section:Key"

# Clear all secrets
dotnet user-secrets clear
```

### Entity Framework Core
```bash
# Install EF tools globally
dotnet tool install --global dotnet-ef

# Add migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update

# List migrations
dotnet ef migrations list

# Remove last migration
dotnet ef migrations remove

# Generate SQL script
dotnet ef migrations script
```

### Testing
```bash
# Run all tests
dotnet test

# Run tests with detailed output
dotnet test --verbosity detailed

# Run specific test
dotnet test --filter FullyQualifiedName~TestName

# Run tests with coverage
dotnet test /p:CollectCoverage=true
```

### Publishing
```bash
# Publish for deployment
dotnet publish -c Release -o ./publish

# Publish self-contained
dotnet publish -c Release -r linux-x64 --self-contained

# Publish as single file
dotnet publish -c Release -r linux-x64 --self-contained /p:PublishSingleFile=true
```

## Azure CLI Commands

### Authentication
```bash
# Login to Azure
az login

# Login with device code
az login --use-device-code

# Show current subscription
az account show

# List subscriptions
az account list --output table

# Set subscription
az account set --subscription "subscription-name-or-id"

# Logout
az logout
```

### Key Vault
```bash
# Create Key Vault
az keyvault create --name vault-name --resource-group rg-name --location uksouth --enable-rbac-authorization true

# List Key Vaults
az keyvault list --resource-group rg-name

# Add secret
az keyvault secret set --vault-name vault-name --name "SecretName" --value "secret-value"

# Get secret
az keyvault secret show --vault-name vault-name --name "SecretName" --query value -o tsv

# List secrets
az keyvault secret list --vault-name vault-name --query "[].name" -o tsv

# Delete secret
az keyvault secret delete --vault-name vault-name --name "SecretName"

# Grant access
az role assignment create --assignee principal-id --role "Key Vault Secrets User" --scope keyvault-resource-id
```

### App Service
```bash
# Create App Service Plan
az appservice plan create --name plan-name --resource-group rg-name --sku B1 --is-linux

# Create Web App
az webapp create --name app-name --resource-group rg-name --plan plan-name --runtime "DOTNET:8.0"

# List Web Apps
az webapp list --resource-group rg-name --output table

# Enable Managed Identity
az webapp identity assign --name app-name --resource-group rg-name

# Get Managed Identity Principal ID
az webapp identity show --name app-name --resource-group rg-name --query principalId -o tsv

# Set app setting
az webapp config appsettings set --name app-name --resource-group rg-name --settings Key=Value

# List app settings
az webapp config appsettings list --name app-name --resource-group rg-name

# Deploy ZIP
az webapp deploy --name app-name --resource-group rg-name --src-path deploy.zip --type zip

# View logs (live stream)
az webapp log tail --name app-name --resource-group rg-name

# Restart app
az webapp restart --name app-name --resource-group rg-name

# Stop app
az webapp stop --name app-name --resource-group rg-name

# Start app
az webapp start --name app-name --resource-group rg-name

# Delete app
az webapp delete --name app-name --resource-group rg-name
```

### SQL Database
```bash
# Create SQL Server
az sql server create --name server-name --resource-group rg-name --location uksouth --admin-user adminuser --admin-password password

# Create database
az sql db create --name db-name --server server-name --resource-group rg-name --service-objective S0

# Set Azure AD admin
az sql server ad-admin create --resource-group rg-name --server-name server-name --display-name "User Name" --object-id user-object-id

# Add firewall rule
az sql server firewall-rule create --resource-group rg-name --server server-name --name rule-name --start-ip-address 0.0.0.0 --end-ip-address 0.0.0.0

# List databases
az sql db list --server server-name --resource-group rg-name --output table
```

### Resource Groups
```bash
# Create resource group
az group create --name rg-name --location uksouth

# List resource groups
az group list --output table

# Delete resource group
az group delete --name rg-name --yes --no-wait
```

## Git Commands

```bash
# Initialize repository
git init

# Add files
git add .

# Commit
git commit -m "Message"

# Push
git push origin main

# Pull
git pull

# Status
git status

# View log
git log --oneline

# Create branch
git branch branch-name

# Switch branch
git checkout branch-name

# Create and switch branch
git checkout -b branch-name
```

## Common Workflows

### Setup New Project
```bash
dotnet new mvc -n MyApp --framework net8.0
cd MyApp
dotnet user-secrets init
dotnet add package Azure.Identity
dotnet add package Azure.Extensions.AspNetCore.Configuration.Secrets
git init
dotnet run
```

### Add Secret to Key Vault
```bash
az keyvault secret set --vault-name my-vault --name "ApiKey" --value "secret-value"
```

### Deploy to Azure
```bash
dotnet publish -c Release -o ./publish
cd publish && zip -r ../deploy.zip . && cd ..
az webapp deploy --name my-app --resource-group my-rg --src-path deploy.zip --type zip
az webapp log tail --name my-app --resource-group my-rg
```

## Troubleshooting Commands

```bash
# Check .NET version
dotnet --version

# Check Azure CLI version
az --version

# Verify logged in to Azure
az account show

# Test Key Vault access
az keyvault secret show --vault-name vault-name --name test-secret

# View app logs
az webapp log tail --name app-name --resource-group rg-name

# Check Managed Identity
az webapp identity show --name app-name --resource-group rg-name

# List role assignments
az role assignment list --assignee principal-id --all -o table
```
