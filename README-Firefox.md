# Firefox Migration Tool 🦊

Professional Firefox Profile Migration & Cross-Platform Transfer CLI

## Overview

The Firefox Migration Tool is a specialized command-line application designed specifically for Firefox users who need to migrate their profiles across different platforms (Windows, macOS, Linux). Built with modern Spectre.Console interface for beautiful, interactive user experience.

## Key Features

### 🦊 Firefox-Specific Features
- **Firefox Profile Manager** - Create, optimize, and manage Firefox profiles
- **Cross-Platform Migration** - Seamlessly transfer Firefox profiles between operating systems
- **Extension Compatibility Check** - Validate extensions for cross-platform compatibility
- **Performance Optimization** - Optimize Firefox profiles for better performance
- **Security Hardening** - Apply security best practices to Firefox profiles

### 🎯 Specialized Tools
- **Profile Health Check** - Comprehensive analysis of Firefox profile integrity
- **Size Optimization** - Reduce profile size while maintaining functionality
- **Data Cleaning** - Selective cleaning of Firefox profile data
- **Cross-Platform Preparation** - Prepare profiles for migration to different platforms

### 🎨 Modern Interface
- **Arrow Key Navigation** - Navigate menus with arrow keys, no typing numbers
- **Beautiful Tables** - Clean, formatted tables with borders and colors
- **Progress Bars** - Real-time progress indication for operations
- **Interactive Prompts** - Multi-selection, confirmation, and secure input prompts

## Quick Start

### Installation
1. Download the Firefox Migration Tool
2. Extract to your preferred directory
3. Run `firefox-migration-tool.exe` or `firefox-migration.bat`

### Basic Usage

#### Launch Interactive Mode
```bash
firefox-migration-tool.exe
```

#### Command Line Options
```bash
# Launch in Firefox mode explicitly
firefox-migration-tool.exe --firefox

# Export Firefox profile
firefox-migration-tool.exe export --browser firefox --profile "default-release"

# Import Firefox profile
firefox-migration-tool.exe import --package "firefox-backup.zip" --target firefox
```

## Main Menu Options

### 📤 Export Firefox Profile
Export your Firefox profile with all data types:
- 🔖 Bookmarks
- 🔐 Passwords (encrypted)
- 🍪 Cookies & Site Data
- 📚 Browsing History
- 🧩 Extensions & Add-ons
- ⚙️ Preferences & Settings

### 📥 Import Firefox Profile
Import previously exported Firefox profiles with validation and compatibility checks.

### 🔄 Cross-Platform Firefox Migration
Specialized migration between different operating systems with:
- Path normalization
- Extension compatibility validation
- Platform-specific preference filtering
- File structure optimization

### 🦊 Firefox Profile Manager
Comprehensive Firefox profile management:
- List all Firefox profiles with details
- Create new profiles with custom settings
- Optimize existing profiles for performance
- Clean profile data selectively
- Perform health checks on profiles

### 🔧 Firefox Optimization Tools
Advanced optimization features:
- **Performance Optimization** - Improve startup time and memory usage
- **Security Hardening** - Apply security best practices
- **Extension Compatibility** - Check and update extensions
- **Profile Size Optimization** - Reduce profile size
- **Cross-Platform Preparation** - Prepare for migration

## Supported Platforms

- ✅ **Windows** (Windows 10/11)
- ✅ **macOS** (macOS 10.15+)
- ✅ **Linux** (Ubuntu, Debian, CentOS, Fedora)

## Firefox Versions Supported

- ✅ **Firefox ESR** (Extended Support Release)
- ✅ **Firefox Release** (Stable)
- ✅ **Firefox Beta**
- ✅ **Firefox Nightly**

## Configuration

The tool uses `firefox-config.json` for Firefox-specific settings:

```json
{
  "ToolMode": "Firefox",
  "PrimaryBrowser": "Firefox",
  "ToolName": "Firefox Migration Tool",
  "SupportedBrowsers": ["Firefox"],
  "FirefoxSpecific": {
    "DefaultProfileName": "default-release",
    "SupportedVersions": ["ESR", "Release", "Beta", "Nightly"],
    "PreferredDataTypes": ["bookmarks", "passwords", "history", "extensions"],
    "CrossPlatformOptimizations": true
  }
}
```

## Security Features

- 🔒 **Encrypted Exports** - Optional password-protected exports
- 🛡️ **Secure Transfer** - Validation and integrity checks
- 🔐 **Password Protection** - Secure handling of sensitive data
- 🚫 **Privacy Protection** - No data collection or telemetry

## Business Use Cases

### For IT Administrators
- Bulk Firefox profile migration across organization
- Standardized Firefox configuration deployment
- Cross-platform workstation migrations

### For Power Users
- Personal Firefox profile backup and restore
- Multi-platform Firefox synchronization
- Firefox profile optimization and maintenance

### For Developers
- Development environment Firefox profile management
- Testing across different Firefox configurations
- Automated Firefox profile setup for CI/CD

## Licensing

This is a commercial product designed for professional use. Contact us for licensing options:
- **Individual License** - For personal use
- **Business License** - For commercial organizations
- **Enterprise License** - For large-scale deployments

## Support

- 📧 Email: support@firefox-migration-tool.com
- 📖 Documentation: Available in the `docs/` directory
- 🐛 Issues: Report via our support system

## Version Information

- **Version**: 3.0.0
- **Build**: Firefox-Specialized Edition
- **Framework**: .NET 9.0
- **UI Library**: Spectre.Console 0.53.0

---

**Firefox Migration Tool** - Professional Firefox Profile Migration Made Easy 🦊