# 🚀 Fully Automated CLI Usage

## Zero-Configuration Setup

The CLI now automatically configures itself for optimal experience:

✅ **Auto-detects terminal capabilities**  
✅ **Auto-configures UTF-8 encoding**  
✅ **Auto-enables emoji and color support**  
✅ **No "Press any key" prompts**  
✅ **No manual terminal setup required**  

## Quick Commands

### Automated Export
```bash
# Auto-export default profile
bmtool export

# Export specific profile
bmtool export --profile "MyProfile" --output ~/Desktop

# Export for specific target platform
bmtool export --target Linux --output ./export.zip
```

### Automated Import
```bash
# Auto-import package
bmtool import --package ~/Desktop/firefox_export.zip

# Import with automatic profile detection
bmtool import --package ./profile.zip --auto-detect
```

### Automated Validation
```bash
# Validate package automatically
bmtool validate --package ~/Desktop/firefox_export.zip
```

### List Profiles (No Prompts)
```bash
# Auto-list all Firefox profiles
bmtool list
```

## Platform-Specific Launchers

### Windows (Fully Automated)
```cmd
REM Uses Windows Terminal if available, falls back gracefully
bmtool-auto.bat export --profile "Default"
```

### Linux/macOS (Fully Automated)
```bash
# Auto-configures terminal environment
chmod +x bmtool-auto.sh
./bmtool-auto.sh export --profile "default-release"
```

## Environment Variables (Optional)

```bash
# Force specific UI mode
export BMTOOL_UI=cli          # Command-line only
export BMTOOL_UI=gui          # Terminal.Gui interface
export BMTOOL_UI=auto         # Auto-detect best mode

# Disable terminal auto-configuration
export BMTOOL_NO_AUTOCONFIG=1

# Force specific encoding
export BMTOOL_ENCODING=utf8
```

## Integration Examples

### CI/CD Pipeline
```yaml
- name: Export Firefox Profile
  run: |
    ./bmtool export --profile "CI-Profile" --output ./artifacts/
    # No prompts, perfect for automation
```

### Batch Processing
```bash
#!/bin/bash
# Process multiple profiles automatically
for profile in $(bmtool list --names-only); do
    bmtool export --profile "$profile" --output "./exports/$profile.zip"
done
```

### Docker Container
```dockerfile
FROM mcr.microsoft.com/dotnet/runtime:9.0
COPY bmtool /app/
WORKDIR /app
# Runs automatically without terminal setup
ENTRYPOINT ["./bmtool"]
```

## What's Automated

### Terminal Detection & Configuration
- ✅ Windows Terminal detection and optimization
- ✅ VS Code terminal detection
- ✅ Linux terminal capability detection
- ✅ UTF-8 encoding auto-configuration
- ✅ ANSI color support auto-detection
- ✅ Emoji support auto-detection

### User Experience
- ✅ No "Press any key to continue" prompts
- ✅ Auto-progress indicators
- ✅ Smart error handling
- ✅ Graceful fallbacks for unsupported terminals
- ✅ Non-intrusive optimization tips

### Cross-Platform
- ✅ Windows: Auto-detects Windows Terminal
- ✅ Linux: Auto-configures modern terminals
- ✅ macOS: Auto-optimizes for Terminal.app
- ✅ Docker: Works in headless environments

The tool now "just works" without any manual configuration! 🎉