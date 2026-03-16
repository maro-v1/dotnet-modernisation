# Playbook 05: Setup Azure Key Vault

## Objective

Create and configure Azure Key Vault to securely store production secrets, eliminating passwords from configuration files forever.

## Prerequisites

- ✅ Completed Playbook 04 (Configuration migrated)
- ✅ Azure subscription with Contributor or Owner access
- ✅ Azure CLI installed and authenticated (`az login`)
- ✅ List of all secrets from your application

## Estimated Time

1 hour

## Steps

### Step 1: Create Key Vault

```bash
# Set variables
RESOURCE_GROUP="ukhsa-modernization-rg"
LOCATION="uksouth"
KEY_VAULT_NAME="ukhsa-kv-prod-$(date +%s)"  # Must be globally unique

# Create resource group (if not exists)
az group create --name $RESOURCE_GROUP --location $LOCATION

# Create Key Vault with RBAC
az keyvault create \
  --name $KEY_VAULT_NAME \
  --resource-group $RESOURCE_GROUP \
  --location $LOCATION \
  --enable-rbac-authorization true

# Get Key Vault URI (save this!)
KEY_VAULT_URI=$(az keyvault show --name $KEY_VAULT_NAME --query properties.vaultUri -o tsv)
echo "Key Vault URI: $KEY_VAULT_URI"
```

### Step 2: Grant Yourself Access (for setup)

```bash
# Get your user object ID
MY_USER_ID=$(az ad signed-in-user show --query id -o tsv)

# Get Key Vault resource ID
KEY_VAULT_ID=$(az keyvault show --name $KEY_VAULT_NAME --query id -o tsv)

# Grant yourself "Key Vault Secrets Officer" role (can create/read/delete secrets)
az role assignment create \
  --assignee $MY_USER_ID \
  --role "Key Vault Secrets Officer" \
  --scope $KEY_VAULT_ID

echo "Access granted! You can now add secrets."
```

### Step 3: Add Secrets to Key Vault

**Secret Naming Convention:** Replace `:` with `--` (double dash)

```bash
# Example: ExternalApi:ApiKey → ExternalApi--ApiKey

# Add External API Key
az keyvault secret set \
  --vault-name $KEY_VAULT_NAME \
  --name "ExternalApi--ApiKey" \
  --value "your-actual-api-key"

# Add Azure AD Client Secret
az keyvault secret set \
  --vault-name $KEY_VAULT_NAME \
  --name "AzureAd--ClientSecret" \
  --value "your-client-secret"

# Add SFTP Password
az keyvault secret set \
  --vault-name $KEY_VAULT_NAME \
  --name "Sftp--Password" \
  --value "your-sftp-password"

# Add any other secrets from your assessment
```

**From assessment document:** Add ALL secrets you identified in Playbook 01.

### Step 4: Verify Secrets

```bash
# List all secrets
az keyvault secret list --vault-name $KEY_VAULT_NAME --query "[].name" -o tsv

# Read a secret (to verify)
az keyvault secret show \
  --vault-name $KEY_VAULT_NAME \
  --name "ExternalApi--ApiKey" \
  --query value -o tsv
```

### Step 5: Update appsettings.json with Key Vault URI

**Add to appsettings.json:**
```json
{
  "KeyVaultUri": ""
  // Will be set via environment variable in Azure
}
```

**Or set as environment variable in Azure App Service** (recommended):
```bash
# Will do this in Playbook 14 during deployment
# For now, just note the Key Vault URI
```

## Verification

✅ Key Vault created successfully
✅ You have "Key Vault Secrets Officer" role
✅ All application secrets stored in Key Vault
✅ Secrets use correct naming convention (-- not :)
✅ Key Vault URI saved for later use

**Test reading a secret:**
```bash
az keyvault secret show --vault-name $KEY_VAULT_NAME --name "ExternalApi--ApiKey"
# Should succeed without errors
```

## For Presenters

**Key Points:**
- "Key Vault is the single source of truth for secrets"
- "Secrets are encrypted at rest and in transit"
- "All access is logged - full audit trail"
- "Can rotate secrets without touching code"

## Next Steps

**Next:** Proceed to **Playbook 06: Configure Managed Identity** to enable passwordless access to Key Vault.

**Important:** Don't delete User Secrets yet - we'll need them until Playbook 14 (deployment).
