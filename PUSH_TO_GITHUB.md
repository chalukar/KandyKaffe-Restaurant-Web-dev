# Quick Start Guide: Pushing to New GitHub Repository

## ✅ Security Checklist Completed

The following security measures have been implemented:

1. ✅ `.gitignore` updated to exclude production config files
2. ✅ Example configuration files created for all services
3. ✅ Sanitization script created and executed
4. ✅ Security documentation added (SECURITY_SETUP.md)

---

## 🚀 Ready to Push? Follow These Steps:

### Step 1: Add the new remote repository

```powershell
# Add your new GitHub repository as remote
git remote add origin https://github.com/YOUR_USERNAME/KandyKaffeWeb.git

# Or if you already have an origin, rename the old one first:
git remote rename origin old-origin
git remote add origin https://github.com/YOUR_USERNAME/KandyKaffeWeb.git
```

### Step 2: Stage your security changes

```powershell
# Add .gitignore changes
git add .gitignore

# Add all example configuration files
git add **/appsettings.example.json

# Add security documentation
git add SECURITY_SETUP.md
git add sanitize-appsettings.ps1
git add PUSH_TO_GITHUB.md

# Commit the security setup
git commit -m "feat: Add security configuration and sanitize sensitive data"
```

### Step 3: Review what WILL be pushed

**IMPORTANT**: Before pushing, verify that no sensitive data will be uploaded:

```powershell
# Check all staged files
git status

# Search for potential secrets in your tracked files
git diff --cached | Select-String -Pattern "LAPTOP-|Server=.*SQLEXPRESS|14f1feeca525|your-stripe|your-azure"

# List all files that will be pushed
git ls-files
```

### Step 4: Push to the new repository

```powershell
# Push to your new repository (first time)
git push -u origin dev

# Or if you want to push all branches
git push -u origin --all
```

---

## ⚠️ IMPORTANT: Before Pushing

### ❌ DO NOT push if you see ANY of these in `git ls-files`:

- Your actual server name (e.g., `LAPTOP-8G8OI2T9`)
- Actual JWT secrets (e.g., `14f1feeca525de4cdb062806b007da3edac2806a87ff0ea865693300fb8b6e8f9c`)
- Real Stripe API keys
- Real Azure Service Bus connection strings
- Production database connection strings

### ✅ It's SAFE to push when you see:

- `YOUR_SERVER_NAME` (placeholder)
- `YOUR_JWT_SECRET_KEY_HERE_MINIMUM_32_CHARACTERS` (placeholder)
- `YOUR_STRIPE_SECRET_KEY_HERE` (placeholder)
- `YOUR_AZURE_SERVICE_BUS_CONNECTION_STRING_HERE` (placeholder)

---

## 🔧 Optional: Clean Your Existing appsettings.json Files

If you want to replace your development `appsettings.json` files with sanitized versions:

```powershell
# Backup your current settings first!
New-Item -ItemType Directory -Path ".\backup-appsettings" -Force

# Copy all appsettings.json to backup
Get-ChildItem -Recurse -Filter "appsettings.json" | ForEach-Object {
    Copy-Item $_.FullName ".\backup-appsettings\$($_.Directory.Name)-appsettings.json"
}

# Then copy example files over the originals (BE CAREFUL!)
Get-ChildItem -Recurse -Filter "appsettings.example.json" | ForEach-Object {
    $targetPath = $_.FullName -replace '\.example\.json$', '.json'
    Copy-Item $_.FullName $targetPath -Force
}

# Now update each appsettings.json with YOUR local values
```

---

## 🆘 If Something Goes Wrong

### If you accidentally push secrets:

1. **IMMEDIATELY** delete the repository on GitHub
2. Create a new repository with a different name
3. Rotate ALL exposed secrets:
   - Generate new JWT secret keys
   - Reset Stripe API keys
   - Regenerate Azure Service Bus connection strings
   - Change database passwords if they were exposed
4. Start over with the push process

### If your application stops working after cleaning:

1. Your `appsettings.json` files need real values (use your backup)
2. Copy from backup: `Copy-Item .\backup-appsettings\* .\`
3. For production, use environment variables or Azure Key Vault instead

---

## 📚 Next Steps After Pushing

1. **Update your README** with setup instructions
2. **Configure branch protection** on GitHub (protect `main` and `dev` branches)
3. **Set up GitHub Secrets** for CI/CD pipelines
4. **Configure Azure App Service** application settings for production
5. **Enable Dependabot** for security updates
6. **Add status badges** to your README

---

## 🎯 Summary

- ✅ Sensitive data is now excluded from git
- ✅ Example files guide new developers
- ✅ Your actual secrets remain local
- ✅ Production secrets should use Azure Key Vault or environment variables

**You're ready to push to your new GitHub repository!**
