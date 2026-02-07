# sanitize-appsettings.ps1
# This script creates sanitized versions of appsettings.json files for the repository

Write-Host "Sanitizing appsettings.json files..." -ForegroundColor Cyan

# Define the services to process
$services = @(
    "KandyKaffe.Services.AuthAPI",
    "KandyKaffe.Services.EmailAPI",
    "KandyKaffe.Service.ProductAPI",
    "KandyKaffe.Service.CategoryAPI",
    "KandyKaffe.Services.CartAPI",
    "KandyKaffe.Services.CouponAPI",
    "KandyKaffe.Services.OrderAPI",
    "KandyKaffe.Services.RewardAPI",
    "KandyKaffe.GatewaySolution",
    "KandyKaffeWeb_"
)

foreach ($service in $services) {
    $appsettingsPath = Join-Path $PSScriptRoot "$service\appsettings.json"
    
    if (Test-Path $appsettingsPath) {
        Write-Host "Processing: $service" -ForegroundColor Yellow
        
        # Read the file
        $content = Get-Content $appsettingsPath -Raw | ConvertFrom-Json
        
        # Sanitize connection strings
        if ($content.ConnectionStrings) {
            foreach ($prop in $content.ConnectionStrings.PSObject.Properties) {
                $content.ConnectionStrings.$($prop.Name) = "Server=YOUR_SERVER_NAME;database=YOUR_DATABASE_NAME;Integrated Security=true;Encrypt=false"
            }
        }
        
        # Sanitize JWT secrets
        if ($content.ApiSettings.JwtOptions.Secret) {
            $content.ApiSettings.JwtOptions.Secret = "YOUR_JWT_SECRET_KEY_HERE_MINIMUM_32_CHARACTERS"
        }
        
        if ($content.ApiSettings.Secret) {
            $content.ApiSettings.Secret = "YOUR_STRIPE_SECRET_KEY_HERE"
        }
        
        # Sanitize Service Bus connection strings
        if ($content.ServiceBusConnectionString) {
            $content.ServiceBusConnectionString = "YOUR_AZURE_SERVICE_BUS_CONNECTION_STRING_HERE"
        }
        
        # Convert back to JSON with proper formatting
        $sanitizedJson = $content | ConvertTo-Json -Depth 10
        
        # Save as .example.json
        $examplePath = Join-Path $PSScriptRoot "$service\appsettings.example.json"
        Set-Content -Path $examplePath -Value $sanitizedJson
        
        Write-Host "Created: $service\appsettings.example.json" -ForegroundColor Green
    } else {
        Write-Host "Not found: $appsettingsPath" -ForegroundColor DarkYellow
    }
}

Write-Host ""
Write-Host "Sanitization complete!" -ForegroundColor Green
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Cyan
Write-Host "1. Review the generated .example.json files"
Write-Host "2. Optionally, clean your appsettings.json files by copying from examples"
Write-Host "3. Run git status to verify what will be committed"
Write-Host "4. Run git add and commit when ready"
