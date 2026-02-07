# Database Migration Script for KandyKaffe Microservices
# This script will create separate databases for each microservice

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "KandyKaffe Database Migration Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Define services and their project paths
$services = @(
    @{Name="AuthAPI"; Path="KandyKaffe.Services.AuthAPI"; DB="KK_AuthApi_Db"},
    @{Name="ProductAPI"; Path="KandyKaffe.Service.ProductAPI"; DB="KK_ProductApi_Db"},
    @{Name="CategoryAPI"; Path="KandyKaffe.Service.CategoryAPI"; DB="KK_CategoryApi_Db"},
    @{Name="CartAPI"; Path="KandyKaffe.Services.CartAPI"; DB="KK_CartApi_Db"},
    @{Name="CouponAPI"; Path="KandyKaffe.Services.CouponAPI"; DB="KK_CouponApi_Db"},
    @{Name="OrderAPI"; Path="KandyKaffe.Services.OrderAPI"; DB="KK_OrderApi_Db"},
    @{Name="EmailAPI"; Path="KandyKaffe.Services.EmailAPI"; DB="KK_EmailApi_Db"},
    @{Name="RewardAPI"; Path="KandyKaffe.Services.RewardAPI"; DB="KK_RewardApi_Db"}
)

Write-Host "This script will:" -ForegroundColor Yellow
Write-Host "1. Apply migrations to create separate databases for each service" -ForegroundColor Yellow
Write-Host "2. Create super admin account in AuthAPI" -ForegroundColor Yellow
Write-Host ""
Write-Host "Super Admin Credentials:" -ForegroundColor Green
Write-Host "  Email: superadmin@kandykaffe.dev" -ForegroundColor White
Write-Host "  Password: Dev@Admin123!" -ForegroundColor White
Write-Host ""

$confirm = Read-Host "Do you want to proceed? (Y/N)"
if ($confirm -ne "Y" -and $confirm -ne "y") {
    Write-Host "Migration cancelled." -ForegroundColor Red
    exit
}

Write-Host ""
Write-Host "Starting migration process..." -ForegroundColor Cyan
Write-Host ""

$successCount = 0
$failCount = 0

foreach ($service in $services) {
    Write-Host "----------------------------------------" -ForegroundColor Gray
    Write-Host "Processing: $($service.Name)" -ForegroundColor Cyan
    Write-Host "Database: $($service.DB)" -ForegroundColor White
    
    try {
        # Run migration
        Write-Host "  Running migration..." -ForegroundColor Yellow
        dotnet ef database update --project $service.Path
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host "  ✓ Migration successful for $($service.Name)" -ForegroundColor Green
            $successCount++
        } else {
            Write-Host "  ✗ Migration failed for $($service.Name)" -ForegroundColor Red
            $failCount++
        }
    }
    catch {
        Write-Host "  ✗ Error: $_" -ForegroundColor Red
        $failCount++
    }
    
    Write-Host ""
}

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Migration Summary" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Successful: $successCount" -ForegroundColor Green
Write-Host "Failed: $failCount" -ForegroundColor Red
Write-Host ""

if ($failCount -eq 0) {
    Write-Host "✓ All migrations completed successfully!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Next Steps:" -ForegroundColor Yellow
    Write-Host "1. Start the AuthAPI service to create the super admin account" -ForegroundColor White
    Write-Host "2. Verify databases in SQL Server Management Studio" -ForegroundColor White
    Write-Host "3. Test super admin login" -ForegroundColor White
} else {
    Write-Host "⚠ Some migrations failed. Please check the errors above." -ForegroundColor Yellow
}

Write-Host ""
Write-Host "Press any key to exit..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
