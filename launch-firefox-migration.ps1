# Enhanced Firefox Migration Tool Launcher
# This script ensures the best console experience

Write-Host "Starting Firefox Migration Tool..." -ForegroundColor Green

# Get the directory where this script is located
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptDir

# Check if Windows Terminal is available
$wtPath = Get-Command "wt.exe" -ErrorAction SilentlyContinue

if ($wtPath) {
    Write-Host "Launching in Windows Terminal for best experience..." -ForegroundColor Yellow
    # Launch in Windows Terminal with proper settings
    Start-Process "wt.exe" -ArgumentList "--title `"Firefox Migration Tool`" -d `"$scriptDir`" -- firefox-migration-tool.exe" -Wait
} else {
    Write-Host "Launching in current PowerShell console..." -ForegroundColor Yellow
    # Set up console for best experience
    $OutputEncoding = [System.Text.Encoding]::UTF8
    $Host.UI.RawUI.WindowTitle = 'Firefox Migration Tool'
    
    # Run the executable directly in current console
    & ".\firefox-migration-tool.exe"
}

Write-Host "Firefox Migration Tool session ended." -ForegroundColor Green