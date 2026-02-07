# Quick Database Migration Script for KandyKaffe Microservices
# This script applies migrations to create tables in the new databases

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "KandyKaffe - Quick Database Migration" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Define services that need migrations
$services = @(
    @{Name="AuthAPI"; Path="KandyKaffe.Services.AuthAPI"},
    @{Name="ProductAPI"; Path="KandyKaffe.Service.ProductAPI"},
    @{Name="CategoryAPI"; Path="KandyKaffe.Service.CategoryAPI"},
    @{Name="CartAPI"; Path="KandyKaffe.Services.CartAPI"},
    @{Name="CouponAPI"; Path="KandyKaffe.Services.CouponAPI"},
    @{Name="OrderAPI"; Path="KandyKaffe.Services.OrderAPI"},
    @{Name="EmailAPI"; Path="KandyKaffe.Services.EmailAPI"},
    @{Name="RewardAPI"; Path="KandyKaffe.Services.RewardAPI"}
)

Write-Host "Applying migrations to create database tables..." -ForegroundColor Yellow
Write-Host ""

$successCount = 0
$failCount = 0
$skippedCount = 0

foreach ($service in $services) {
    Write-Host "[$($service.Name)]" -ForegroundColor Cyan -NoNewline
    Write-Host " Checking migrations..." -ForegroundColor White
    
    Push-Location $service.Path
    
    try {
        # Check if migrations folder exists
        if (Test-Path "Migrations") {
            Write-Host "  Applying migration..." -ForegroundColor Yellow
            
            $output = dotnet ef database update 2>&1
            
            if ($LASTEXITCODE -eq 0) {
                Write-Host "  ✓ Success" -ForegroundColor Green
                $successCount++
            } else {
                Write-Host "  ✗ Failed" -ForegroundColor Red
                Write-Host "  Error: $output" -ForegroundColor Red
                $failCount++
            }
        } else {
            Write-Host "  ⊘ No migrations found (skipped)" -ForegroundColor Gray
            $skippedCount++
        }
    }
    catch {
        Write-Host "  ✗ Error: $_" -ForegroundColor Red
        $failCount++
    }
    finally {
        Pop-Location
    }
    
    Write-Host ""
}

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Migration Summary" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "✓ Successful: $successCount" -ForegroundColor Green
Write-Host "✗ Failed: $failCount" -ForegroundColor Red
Write-Host "⊘ Skipped: $skippedCount" -ForegroundColor Gray
Write-Host ""

if ($failCount -eq 0) {
    Write-Host "✓ All migrations completed!" -ForegroundColor Green
    Write-Host ""
    Write-Host "You can now run your application." -ForegroundColor White
} else {
    Write-Host "⚠ Some migrations failed. Check errors above." -ForegroundColor Yellow
}

Write-Host ""
