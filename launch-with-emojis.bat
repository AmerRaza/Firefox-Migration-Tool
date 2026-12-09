@echo off
REM Force Windows Terminal with emoji support
REM This launcher ensures the best possible emoji experience

echo 🚀 Starting Firefox Migration Tool with emoji support...

REM Try Windows Terminal first (best emoji support)
if exist "%LOCALAPPDATA%\Microsoft\WindowsApps\wt.exe" (
    echo ✅ Using Windows Terminal for optimal emoji display
    wt.exe -p "Command Prompt" --title "🦊 Firefox Migration Tool" -- cmd /c "chcp 65001 >nul && bmtool.exe && pause"
    goto :end
)

REM Try PowerShell (good emoji support)
if exist "%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" (
    echo ✅ Using PowerShell for emoji support
    powershell.exe -Command "& { [Console]::OutputEncoding = [System.Text.Encoding]::UTF8; [Console]::InputEncoding = [System.Text.Encoding]::UTF8; $Host.UI.RawUI.WindowTitle = '🦊 Firefox Migration Tool'; .\bmtool.exe; Read-Host 'Press Enter to exit' }"
    goto :end
)

REM Fallback to CMD with UTF-8
echo ⚠️ Using Command Prompt with UTF-8 encoding
chcp 65001 >nul
title 🦊 Firefox Migration Tool
bmtool.exe
pause

:end
exit /b 0