# remove-appsettings-from-git.ps1
# This script removes appsettings.json files from git tracking while keeping them locally

Write-Host "Removing appsettings.json files from Git tracking..." -ForegroundColor Cyan
Write-Host "Note: Files will remain on your local disk, only removed from Git" -ForegroundColor Yellow
Write-Host ""

# Get all tracked appsettings.json files (excluding examples, Development, and Production)
$trackedFiles = git ls-files | Select-String -Pattern "appsettings.json" | 
    Where-Object { $_ -notmatch "example" -and $_ -notmatch "Development" -and $_ -notmatch "Production" }

if ($trackedFiles.Count -eq 0) {
    Write-Host "No appsettings.json files found in git tracking." -ForegroundColor Green
    exit 0
}

Write-Host "Found $($trackedFiles.Count) appsettings.json files to remove from Git:" -ForegroundColor Yellow
$trackedFiles | ForEach-Object { Write-Host "  - $_" }
Write-Host ""

# Ask for confirmation
$confirmation = Read-Host "Do you want to remove these files from Git tracking? (yes/no)"

if ($confirmation -ne "yes") {
    Write-Host "Aborted. No changes made." -ForegroundColor Red
    exit 1
}

# Remove each file from Git tracking
foreach ($file in $trackedFiles) {
    Write-Host "Removing from Git: $file" -ForegroundColor Yellow
    git rm --cached $file
}

Write-Host ""
Write-Host "Successfully removed files from Git tracking!" -ForegroundColor Green
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Cyan
Write-Host "1. Files are still on your disk and your app will continue to work"
Write-Host "2. Run 'git status' to see the changes"
Write-Host "3. Commit the changes: git commit -m 'chore: Remove sensitive appsettings from git tracking'"
Write-Host "4. The files are now protected by .gitignore and won't be tracked in future commits"
