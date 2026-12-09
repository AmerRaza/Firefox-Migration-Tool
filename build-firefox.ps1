# Firefox Migration Tool Build Script
Write-Host "Building Firefox Migration Tool..." -ForegroundColor Green

# Create Firefox-specific build directory
$firefoxBuildDir = "bin/Firefox"
if (Test-Path $firefoxBuildDir) {
    Remove-Item $firefoxBuildDir -Recurse -Force
}
New-Item -ItemType Directory -Path $firefoxBuildDir -Force

# Build the CLI project
Write-Host "Building CLI project..." -ForegroundColor Yellow
dotnet build -c Release -o $firefoxBuildDir

# Copy Firefox configuration
Write-Host "Copying Firefox configuration..." -ForegroundColor Yellow
Copy-Item "Configurations/firefox-config.json" "$firefoxBuildDir/tool-config.json" -Force

# Rename executable to Firefox-specific name
Write-Host "Renaming executable..." -ForegroundColor Yellow
if (Test-Path "$firefoxBuildDir/bmtool.exe") {
    Rename-Item "$firefoxBuildDir/bmtool.exe" "firefox-migration-tool.exe"
}

# Copy enhanced launchers
Write-Host "Copying enhanced launchers..." -ForegroundColor Yellow
Copy-Item "launch-firefox-migration.bat" "$firefoxBuildDir/" -Force
Copy-Item "launch-firefox-migration.ps1" "$firefoxBuildDir/" -Force
Copy-Item "start-firefox-migration.bat" "$firefoxBuildDir/" -Force

# Create simple launcher script
$launcherScript = @"
@echo off
echo Starting Firefox Migration Tool...
firefox-migration-tool.exe --firefox %*
"@

$launcherScript | Out-File "$firefoxBuildDir/firefox-migration.bat" -Encoding ASCII

# Create README for users
$readmeContent = @"
# Firefox Migration Tool v3.0

## How to Run

For the BEST experience with emojis and formatting:
1. Use 'start-firefox-migration.bat' (RECOMMENDED - most reliable)
2. Use 'launch-firefox-migration.bat' (enhanced launcher)
3. Or use 'launch-firefox-migration.ps1' in PowerShell

For basic usage:
- Double-click 'firefox-migration-tool.exe'
- Or run 'firefox-migration.bat'

## Requirements
- Windows 10/11
- Windows Terminal (recommended for best display)
- Font with emoji support (like Cascadia Code)

## Features
- Beautiful interactive menus with arrow key navigation
- Firefox-specific profile management
- Cross-platform migration tools
- Performance optimization
- Security hardening

Enjoy your Firefox Migration Tool! 🦊
"@

$readmeContent | Out-File "$firefoxBuildDir/README.txt" -Encoding UTF8

Write-Host "Firefox Migration Tool build completed!" -ForegroundColor Green
Write-Host "Output directory: $firefoxBuildDir" -ForegroundColor Cyan
Write-Host "Executable: firefox-migration-tool.exe" -ForegroundColor Cyan
Write-Host "RECOMMENDED Launcher: start-firefox-migration.bat" -ForegroundColor Green
Write-Host "Enhanced Launcher: launch-firefox-migration.bat" -ForegroundColor Cyan
Write-Host "PowerShell Launcher: launch-firefox-migration.ps1" -ForegroundColor Cyan
Write-Host "Simple Launcher: firefox-migration.bat" -ForegroundColor Cyan