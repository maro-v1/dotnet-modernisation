# Playbook 14: Deploy to Azure

## Objective

Deploy your modernized .NET 8 application to Azure App Service with proper configuration.

## Prerequisites

- ✅ Completed Playbook 13 (Testing passed)
- ✅ Azure subscription
- ✅ Azure CLI authenticated
- ✅ Key Vault created and configured

## Estimated Time

1-2 hours

## Steps

### Step 1: Create App Service Plan

```bash
RESOURCE_GROUP="ukhsa-modernization-rg"
LOCATION="uksouth"
APP_SERVICE_PLAN="ukhsa-plan"
APP_NAME="ukhsa-modernized-app"  # Must be globally unique

# Create App Service Plan (Linux, .NET 8)
az appservice plan create \
  --name $APP_SERVICE_PLAN \
  --resource-group $RESOURCE_GROUP \
  --location $LOCATION \
  --is-linux \
  --sku B1  # Basic tier, adjust as needed
```

### Step 2: Create App Service

```bash
# Create Web App
az webapp create \
  --name $APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --plan $APP_SERVICE_PLAN \
  --runtime "DOTNET:8.0"

echo "App URL: https://$APP_NAME.azurewebsites.net"
```

### Step 3: Enable Managed Identity

```bash
# Enable system-assigned managed identity
az webapp identity assign \
  --name $APP_NAME \
  --resource-group $RESOURCE_GROUP

# Get Principal ID
PRINCIPAL_ID=$(az webapp identity show \
  --name $APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --query principalId -o tsv)

echo "Principal ID: $PRINCIPAL_ID"
```

### Step 4: Grant Key Vault Access

```bash
KEY_VAULT_NAME="your-key-vault-name"

# Get Key Vault ID
KEY_VAULT_ID=$(az keyvault show --name $KEY_VAULT_NAME --query id -o tsv)

# Grant access
az role assignment create \
  --assignee $PRINCIPAL_ID \
  --role "Key Vault Secrets User" \
  --scope $KEY_VAULT_ID
```

### Step 5: Configure Application Settings

```bash
KEY_VAULT_URI="https://$KEY_VAULT_NAME.vault.azure.net/"

# Set environment and Key Vault URI
az webapp config appsettings set \
  --name $APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --settings \
    ASPNETCORE_ENVIRONMENT=Production \
    KeyVaultUri=$KEY_VAULT_URI
```

### Step 6: Configure Connection Strings (if needed)

```bash
# For additional non-Key Vault connection strings
az webapp config connection-string set \
  --name $APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --connection-string-type SQLAzure \
  --settings DefaultConnection="Server=...;Authentication=Active Directory Default;"
```

### Step 7: Publish Application

```bash
cd YourModernizedApp

# Publish
dotnet publish -c Release -o ./publish

# Create deployment package
cd publish
zip -r ../deploy.zip .
cd ..

# Deploy to Azure
az webapp deploy \
  --name $APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --src-path deploy.zip \
  --type zip

echo "Deployment complete!"
```

### Step 8: Configure Logging

```bash
# Enable application logging
az webapp log config \
  --name $APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --application-logging filesystem \
  --level information

# View logs
az webapp log tail --name $APP_NAME --resource-group $RESOURCE_GROUP
```

### Step 9: Verify Deployment

```bash
# Check app URL
APP_URL="https://$APP_NAME.azurewebsites.net"
echo "App URL: $APP_URL"

# Open in browser
open $APP_URL  # macOS
# or visit in browser
```

## Verification

✅ App Service created and running
✅ Managed Identity enabled
✅ Key Vault access granted
✅ Application settings configured
✅ Application deployed successfully
✅ Site is accessible via HTTPS
✅ Logs show successful startup
✅ Key Vault secrets loaded
✅ Database connection works

## Next Steps

**Next:** Proceed to **Playbook 15: Secrets Rotation Procedures** for ongoing secret management.
