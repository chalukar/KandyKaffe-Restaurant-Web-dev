# KandyKaffeWeb - Security Configuration Guide

## 🔒 Security Setup Instructions

This repository uses **appsettings.json** files for configuration. To protect sensitive data, follow these steps:

---

## 📋 Initial Setup for Developers

### 1. **Copy Example Configuration Files**

After cloning this repository, you need to create your own `appsettings.json` files from the provided examples:

```powershell
# For each microservice, copy the example file
Copy-Item "KandyKaffe.Services.AuthAPI\appsettings.example.json" "KandyKaffe.Services.AuthAPI\appsettings.json"
Copy-Item "KandyKaffe.Services.EmailAPI\appsettings.example.json" "KandyKaffe.Services.EmailAPI\appsettings.json"
Copy-Item "KandyKaffe.Service.ProductAPI\appsettings.example.json" "KandyKaffe.Service.ProductAPI\appsettings.json"
# Repeat for other services as needed
```

### 2. **Update Configuration Values**

Edit each `appsettings.json` file with your local/development values:

#### **Connection Strings**
- Replace `YOUR_SERVER_NAME` with your SQL Server instance name
- Example: `Server=LAPTOP-XYZ\\SQLEXPRESS;database=KK_AuthApi_Db;Integrated Security=true;Encrypt=false`

#### **JWT Secret Key**
- Generate a secure random key (minimum 32 characters)
- Use PowerShell to generate:
  ```powershell
  [Convert]::ToBase64String((1..64 | ForEach-Object { Get-Random -Maximum 256 }))
  ```

#### **External API Keys**
- **Stripe**: Get your test/live key from [Stripe Dashboard](https://dashboard.stripe.com/apikeys)
- **Azure Service Bus**: Get connection string from Azure Portal

---

## 🚀 Production Deployment

### Option 1: Environment Variables (Recommended for Azure/Docker)

Instead of `appsettings.Production.json`, use environment variables:

```bash
# Example for Azure App Service
ConnectionStrings__DevConnection="YOUR_PRODUCTION_DB_CONNECTION"
ApiSettings__JwtOptions__Secret="YOUR_PRODUCTION_JWT_SECRET"
ServiceBusConnectionString="YOUR_PROD_AZURE_SERVICE_BUS"
```

### Option 2: Azure Key Vault (Best for Production)

1. Store secrets in Azure Key Vault
2. Update your `Program.cs` to use Key Vault:

```csharp
builder.Configuration.AddAzureKeyVault(
    new Uri($"https://{keyVaultName}.vault.azure.net/"),
    new DefaultAzureCredential());
```

### Option 3: User Secrets (Development Only)

For local development, use .NET User Secrets:

```powershell
# Navigate to project directory
cd KandyKaffe.Services.AuthAPI

# Initialize user secrets
dotnet user-secrets init

# Set individual secrets
dotnet user-secrets set "ApiSettings:JwtOptions:Secret" "your-secret-here"
dotnet user-secrets set "ConnectionStrings:DevConnection" "your-connection-string"
```

---

## 🔍 What's Protected

The following files are **excluded from git** (in `.gitignore`):

- ✅ `appsettings.Production.json`
- ✅ `appsettings.Staging.json`
- ✅ `appsettings.*.local.json`
- ✅ `.env` files
- ✅ `secrets.json`

The following files **SHOULD BE** committed to git:

- ✅ `appsettings.example.json` (template files with placeholders)
- ✅ `appsettings.Development.json` (if it contains NO secrets)
- ⚠️ `appsettings.json` - **ONLY if you remove all sensitive data first**

---

## ⚠️ Before Pushing to GitHub

1. **Run this check**:
   ```powershell
   # Check what will be committed
   git status
   
   # Search for potential secrets in staged files
   git diff --cached | Select-String -Pattern "Server=|Secret|Password|ConnectionString"
   ```

2. **Clean existing secrets** from `appsettings.json` files
3. **Test your application** still works with example files
4. **Commit the changes**:
   ```powershell
   git add .gitignore
   git add **/appsettings.example.json
   git commit -m "feat: Add security configuration with example files"
   ```

---

## 🛡️ Security Best Practices

1. **Never commit**:
   - Database passwords
   - API keys (Stripe, Azure, etc.)
   - JWT secret keys
   - Connection strings with credentials

2. **Always use**:
   - Environment variables for production
   - Azure Key Vault for sensitive data
   - .NET User Secrets for local development
   - Example configuration files with placeholders

3. **Rotate secrets regularly**:
   - Change JWT secrets every 90 days
   - Rotate API keys if compromised
   - Update database credentials periodically

---

## 🆘 If You Accidentally Committed Secrets

If you've already committed sensitive data:

```powershell
# 1. Remove the file from git history (use BFG Repo-Cleaner or git-filter-repo)
# 2. Force push (if working on a new repo)
git push --force

# 3. IMMEDIATELY rotate all exposed secrets:
#    - Generate new JWT secrets
#    - Rotate API keys
#    - Change database passwords
```

---

## 📞 Support

For questions about configuration, contact the development team.
