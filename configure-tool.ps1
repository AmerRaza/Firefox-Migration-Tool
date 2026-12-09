# Browser Migration Tool Configuration Script
param(
    [Parameter(Mandatory=$false)]
    [ValidateSet("Universal", "Firefox", "Chrome", "Edge")]
    [string]$Mode = "Universal"
)

Write-Host "🔧 Configuring Browser Migration Tool..." -ForegroundColor Blue
Write-Host ""

$configFile = switch ($Mode) {
    "Firefox" { "Configurations/firefox-mode.json" }
    "Chrome" { "Configurations/chrome-mode.json" }
    "Edge" { "Configurations/edge-mode.json" }
    default { "Configurations/universal-mode.json" }
}

if (Test-Path $configFile) {
    Copy-Item $configFile "tool-config.json" -Force
    Write-Host "✅ Tool configured for $Mode mode!" -ForegroundColor Green
    Write-Host ""
    
    switch ($Mode) {
        "Firefox" {
            Write-Host "🦊 Firefox Migration Tool is ready!" -ForegroundColor Orange
            Write-Host "   Optimized for Firefox cross-platform migration" -ForegroundColor Gray
        }
        "Chrome" {
            Write-Host "🟢 Chrome Migration Tool is ready!" -ForegroundColor Green
            Write-Host "   Optimized for Chrome/Chromium migration" -ForegroundColor Gray
        }
        "Edge" {
            Write-Host "🔷 Edge Migration Tool is ready!" -ForegroundColor Blue
            Write-Host "   Optimized for Microsoft Edge migration" -ForegroundColor Gray
        }
        default {
            Write-Host "🌍 Universal Browser Migration Tool is ready!" -ForegroundColor Blue
            Write-Host "   Support for all major browsers" -ForegroundColor Gray
        }
    }
    
    Write-Host ""
    Write-Host "Run 'dotnet run' to start the interactive wizard!" -ForegroundColor Yellow
} else {
    Write-Host "❌ Configuration file not found: $configFile" -ForegroundColor Red
}