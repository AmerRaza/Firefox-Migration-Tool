# PowerShell launcher with forced emoji support
# Ensures optimal display of emojis and colors

Write-Host "🚀 Configuring terminal for optimal emoji display..." -ForegroundColor Green

# Force UTF-8 encoding
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
[Console]::InputEncoding = [System.Text.Encoding]::UTF8

# Set console title with emoji
$Host.UI.RawUI.WindowTitle = "🦊 Firefox Migration Tool v3.0"

# Try to set a better font if possible
try {
    # This works in Windows Terminal and some other modern terminals
    $PSStyle.OutputRendering = [System.Management.Automation.OutputRendering]::Ansi
} catch {
    # Ignore if not supported
}

# Set environment variables for best experience
$env:TERM = "xterm-256color"
$env:COLORTERM = "truecolor"

Write-Host "✅ Terminal configured! Starting Firefox Migration Tool..." -ForegroundColor Green
Write-Host ""

# Launch the tool
& ".\bmtool.exe"

Write-Host ""
Write-Host "Press any key to exit..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")