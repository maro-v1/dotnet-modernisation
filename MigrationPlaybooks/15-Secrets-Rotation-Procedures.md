# Playbook 15: Secrets Rotation Procedures

## Objective

Establish procedures for rotating secrets in Azure Key Vault without code changes or downtime.

## Prerequisites

- ✅ Application deployed (Playbook 14)
- ✅ Secrets stored in Key Vault
- ✅ Access to Key Vault

## Estimated Time

1 hour to setup, 15 minutes per rotation

## Why Rotate Secrets?

- Security best practice (limit exposure window)
- Compliance requirements (GDPR, SOC 2, etc.)
- Response to potential compromise
- Routine maintenance (90-day policy common)

## Rotation Procedures

### 1. Database Passwords (If Not Using Managed Identity)

**If using Managed Identity:** No rotation needed! 🎉

**If using SQL authentication:**
```bash
# Generate new password
NEW_PASSWORD=$(openssl rand -base64 32)

# Update password in Azure SQL
az sql server update \
  --name $SQL_SERVER \
  --resource-group $RESOURCE_GROUP \
  --admin-password "$NEW_PASSWORD"

# Update Key Vault secret
az keyvault secret set \
  --vault-name $KEY_VAULT_NAME \
  --name "Database--Password" \
  --value "$NEW_PASSWORD"

# Restart app to pick up new secret
az webapp restart --name $APP_NAME --resource-group $RESOURCE_GROUP
```

### 2. API Keys

```bash
# Generate new API key (at the API provider)
# Example: regenerate in SendGrid, Stripe, etc.

# Update Key Vault
az keyvault secret set \
  --vault-name $KEY_VAULT_NAME \
  --name "ExternalApi--ApiKey" \
  --value "new-api-key-value"

# Restart app
az webapp restart --name $APP_NAME --resource-group $RESOURCE_GROUP
```

### 3. Azure AD Client Secret

```bash
# Create new client secret in Azure Portal:
# Azure AD → App Registrations → Your App → Certificates & secrets → New client secret

# Update Key Vault
az keyvault secret set \
  --vault-name $KEY_VAULT_NAME \
  --name "AzureAd--ClientSecret" \
  --value "new-client-secret"

# Restart app
az webapp restart --name $APP_NAME --resource-group $RESOURCE_GROUP

# After verifying app works, delete old secret from Azure AD
```

### 4. SFTP Passwords/Keys

```bash
# Update password on SFTP server first

# Update Key Vault
az keyvault secret set \
  --vault-name $KEY_VAULT_NAME \
  --name "Sftp--Password" \
  --value "new-password"

# Restart app
az webapp restart --name $APP_NAME --resource-group $RESOURCE_GROUP
```

## Rotation Schedule

| Secret Type | Recommended Frequency | Priority |
|-------------|----------------------|----------|
| Database Passwords | 90 days or use Managed Identity | High |
| API Keys | 90 days | High |
| Azure AD Client Secret | Annually or when compromised | Medium |
| SFTP Credentials | 90 days | High |

## Automated Rotation (Advanced)

**Setup Key Vault secret expiration notifications:**
```bash
# Enable Event Grid integration (requires separate setup)
# Receive notifications before secrets expire
# Automate rotation with Azure Functions or Logic Apps
```

## Verification After Rotation

✅ New secret stored in Key Vault
✅ Old secret backed up (if needed)
✅ Application restarted
✅ Application starts successfully
✅ No authentication errors in logs
✅ All integrations still work

## Best Practices

1. **Always test in staging first**
2. **Never rotate all secrets at once** (rotate one at a time)
3. **Keep old secret valid for 24-48 hours** (rollback if needed)
4. **Document rotation in change log**
5. **Monitor application after rotation**
6. **Use Managed Identity where possible** (eliminates rotation needs)

## Emergency Rotation (Compromised Secret)

```bash
# 1. Generate new secret immediately
# 2. Update Key Vault
# 3. Restart app
# 4. Verify app works
# 5. Revoke old secret
# 6. Review logs for unauthorized access
# 7. Document incident
```

## Congratulations! 🎉

You've completed the .NET 8 modernization migration!

**What you've achieved:**
- ✅ Modernized to .NET 8
- ✅ Eliminated secrets from source control
- ✅ Implemented Managed Identity (passwordless!)
- ✅ Configured Azure Key Vault
- ✅ Deployed to Azure
- ✅ Established secret rotation procedures

**Next Steps:**
- Monitor application performance
- Setup Application Insights for telemetry
- Configure CI/CD pipelines
- Train team on new patterns
- Document lessons learned
