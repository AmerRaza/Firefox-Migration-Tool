@echo off
REM Test emoji support in different terminal configurations

echo Testing emoji support in different configurations...
echo.

echo === Test 1: Basic Command Prompt ===
echo 🦊 Firefox 📤 Export 📥 Import 🔧 Settings
echo.

echo === Test 2: UTF-8 Command Prompt ===
chcp 65001 >nul
echo 🦊 Firefox 📤 Export 📥 Import 🔧 Settings
echo.

echo === Test 3: With Windows Terminal (if available) ===
if exist "%LOCALAPPDATA%\Microsoft\WindowsApps\wt.exe" (
    echo Windows Terminal detected - launching test...
    wt.exe -p "Command Prompt" -- cmd /c "chcp 65001 >nul && echo 🦊 Firefox 📤 Export 📥 Import 🔧 Settings && pause"
) else (
    echo Windows Terminal not found
)

echo.
echo === Test 4: Launch tool with forced emoji support ===
set BMTOOL_UI=spectre
bmtool.exe --spectre

pause