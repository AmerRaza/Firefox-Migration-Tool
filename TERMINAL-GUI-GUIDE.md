# 🦊 Firefox Migration Tool - Terminal.Gui Edition

## 🚀 How to Use the GUI Interface

### **Starting the GUI**
```bash
# Launch Terminal.Gui interface
dotnet run --project BrowserMigrationTool.CLI -- --gui

# Or set environment variable
set BMTOOL_UI=gui
dotnet run --project BrowserMigrationTool.CLI
```

### **🎯 Interface Overview**

```
┌─ Firefox Migration Tool v3.0 - Terminal.Gui Edition ─────────────────┐
│ File  Tools  Help                                                     │
├───────────────────────────────────────────────────────────────────────┤
│ ┌─ Firefox Profiles ─────┐  ┌─ Migration Options ─────────────────┐   │
│ │ 👤 MyProfile (15.73 MB) │  │ ☑ 📄 Bookmarks                    │   │
│ │ 👤 Default (68.06 MB)   │  │ ☑ 🔐 Passwords                    │   │
│ │ 👤 Work (116.03 MB)     │  │ ☑ 🍪 Cookies                      │   │
│ └───────────────────────┘  │ ☑ 📚 History                       │   │
│                            │ ☑ 🧩 Extensions                    │   │
│ [📤 Export Profile] [📥 Import Profile] [✅ Validate Package]      │   │
│                            └───────────────────────────────────────┘   │
│ ┌─ Progress ─────────────┐  ┌─ Activity Log ─────────────────────┐   │
│ │ Ready                  │  │ [22:43:21] 🚀 Tool initialized     │   │
│ │ ████████████░░░░░░░░    │  │ [22:43:21] 📍 Platform: Windows    │   │
│ └───────────────────────┘  │ [22:43:22] ✅ Found 4 profiles     │   │
│                            └───────────────────────────────────────┘   │
└───────────────────────────────────────────────────────────────────────┘
```

### **🎮 Controls & Navigation**

#### **Mouse Controls:**
- **Click** profiles to select them
- **Click** checkboxes to toggle data types
- **Click** buttons to perform actions
- **Use** menu bar for additional options

#### **Keyboard Shortcuts:**
- **F1** - Show About/Help
- **F5** - Refresh profile list
- **Ctrl+E** - Export selected profile
- **Ctrl+Q** - Quit application
- **Tab** - Navigate between controls
- **Enter** - Activate selected control
- **Space** - Toggle checkboxes

#### **Menu Navigation:**
- **Alt+F** - File menu (Export, Import, Quit)
- **Alt+T** - Tools menu (Validate, Refresh)
- **Alt+H** - Help menu (About)

### **📋 Step-by-Step Usage**

#### **1. Export a Firefox Profile:**
1. **Select** a profile from the left panel
2. **Check** the data types you want to export
3. **Click** "📤 Export Profile" button
4. **Watch** progress in real-time
5. **Check** activity log for completion

#### **2. Import a Firefox Profile:**
1. **Click** "📥 Import Profile" button
2. **Enter** the path to your migration package
3. **Click** "Import" to start the process
4. **Monitor** progress and logs

#### **3. Validate a Migration Package:**
1. **Click** "✅ Validate Package" button
2. **Enter** the package file path
3. **Click** "Validate" to check integrity
4. **Review** validation results

### **🔧 Advanced Features**

#### **Real-time Monitoring:**
- **Progress Bar** - Shows current operation progress
- **Activity Log** - Live updates with timestamps
- **Status Updates** - Current operation status

#### **Profile Information:**
- **File Sizes** - Displayed next to profile names
- **Selection Details** - Logged when profiles are selected
- **Path Information** - Available in logs

#### **Error Handling:**
- **Dialog Boxes** - Clear error messages
- **Log Entries** - Detailed error information
- **Graceful Recovery** - Operations can be retried

### **💡 Tips & Best Practices**

1. **Profile Selection**: Always select a profile before exporting
2. **Data Types**: Choose only the data you need to reduce export size
3. **Monitoring**: Keep an eye on the activity log for detailed information
4. **Keyboard**: Use keyboard shortcuts for faster navigation
5. **Validation**: Always validate packages before importing

### **🐛 Troubleshooting**

#### **No Profiles Found:**
- Ensure Firefox is installed
- Check if Firefox has been run at least once
- Try refreshing with F5

#### **Export/Import Issues:**
- Check file permissions
- Ensure sufficient disk space
- Verify Firefox is not running during operations

#### **Interface Issues:**
- Resize terminal window if layout looks cramped
- Use a terminal that supports Unicode for best emoji display
- Try different terminal emulators if rendering issues occur

### **🎨 Interface Advantages**

**vs Spectre.Console:**
- ✅ **Multi-panel layout** - See everything at once
- ✅ **Mouse support** - Click to interact
- ✅ **Real-time updates** - Non-blocking progress
- ✅ **Desktop-like feel** - Familiar interface patterns
- ✅ **Better for complex operations** - Migration workflows

**Professional Features:**
- 🎯 **Menu system** - Organized functionality
- 📊 **Live monitoring** - Real-time feedback
- 🖱️ **Point-and-click** - Intuitive interaction
- ⌨️ **Keyboard shortcuts** - Power user efficiency
- 📋 **Multi-tasking** - Monitor while working

This Terminal.Gui interface provides a **significantly better user experience** for browser migration tasks compared to traditional CLI tools!