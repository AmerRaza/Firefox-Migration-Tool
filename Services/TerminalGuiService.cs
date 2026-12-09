using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Terminal.Gui;
using BrowserMigrationTool.CLI.Configuration;

namespace BrowserMigrationTool.CLI.Services;

/// <summary>
/// Modern Terminal.Gui interface for Firefox Migration Tool
/// Provides desktop-like experience in terminal
/// </summary>
public class TerminalGuiService
{
    private readonly CLIService _cliService;
    private readonly ToolConfiguration _config;
    
    // Main UI components
    private Window? _mainWindow;
    private ListView? _profilesList;
    private TextView? _logView;
    private ProgressBar? _progressBar;
    private Label? _statusLabel;
    
    // Data
    private List<BrowserProfile> _availableProfiles = new();
    private BrowserProfile? _selectedProfile;

    public TerminalGuiService(CLIService cliService, ToolConfiguration config)
    {
        _cliService = cliService;
        _config = config;
    }

    public void Run()
    {
        Application.Init();
        
        try
        {
            CreateMainInterface();
            Application.Run(_mainWindow);
        }
        finally
        {
            Application.Shutdown();
        }
    }

    private void CreateMainInterface()
    {
        // Create main window
        _mainWindow = new Window($"🦊 {_config.ToolName} v3.0 - Terminal.Gui Edition")
        {
            X = 0,
            Y = 0,
            Width = Dim.Fill(),
            Height = Dim.Fill()
        };

        // Create menu bar
        var menu = new MenuBar(new MenuBarItem[] {
            new MenuBarItem ("_File", new MenuItem [] {
                new MenuItem ("_Export Profile", "", ExportProfileAction),
                new MenuItem ("_Import Profile", "", ImportProfileAction),
                new MenuItem ("_Quit", "", () => Application.RequestStop())
            }),
            new MenuBarItem ("_Tools", new MenuItem [] {
                new MenuItem ("_Validate Package", "", ValidatePackageAction),
                new MenuItem ("_Refresh Profiles", "", RefreshProfilesAction)
            }),
            new MenuBarItem ("_Help", new MenuItem [] {
                new MenuItem ("_About", "", ShowAboutAction)
            })
        });

        // Profile selection frame
        var profileFrame = new FrameView("📁 Firefox Profiles")
        {
            X = 1,
            Y = 1,
            Width = Dim.Percent(50),
            Height = Dim.Percent(50)
        };

        _profilesList = new ListView()
        {
            X = 0,
            Y = 0,
            Width = Dim.Fill(),
            Height = Dim.Fill()
        };
        _profilesList.SelectedItemChanged += OnProfileSelected;
        profileFrame.Add(_profilesList);

        // Options frame
        var optionsFrame = new FrameView("⚙️ Migration Options")
        {
            X = Pos.Right(profileFrame) + 1,
            Y = 1,
            Width = Dim.Fill() - 1,
            Height = Dim.Percent(50)
        };

        // Data type checkboxes
        var bookmarksCheck = new CheckBox(1, 1, "📄 Bookmarks", true);
        var passwordsCheck = new CheckBox(1, 2, "🔐 Passwords", true);
        var cookiesCheck = new CheckBox(1, 3, "🍪 Cookies", true);
        var historyCheck = new CheckBox(1, 4, "📚 History", true);
        var extensionsCheck = new CheckBox(1, 5, "🧩 Extensions", true);

        optionsFrame.Add(bookmarksCheck, passwordsCheck, cookiesCheck, historyCheck, extensionsCheck);

        // Action buttons - positioned between options and progress panels
        var buttonY = Pos.Bottom(optionsFrame) + 1;
        
        var exportButton = new Button("📤 Export")
        {
            X = 2,
            Y = buttonY
        };
        exportButton.Clicked += ExportProfileAction;

        var importButton = new Button("📥 Import")
        {
            X = Pos.Right(exportButton) + 3,
            Y = buttonY
        };
        importButton.Clicked += ImportProfileAction;

        var validateButton = new Button("✅ Validate")
        {
            X = Pos.Right(importButton) + 3,
            Y = buttonY
        };
        validateButton.Clicked += ValidatePackageAction;

        var refreshButton = new Button("🔄 Refresh")
        {
            X = Pos.Right(validateButton) + 3,
            Y = buttonY
        };
        refreshButton.Clicked += RefreshProfilesAction;

        // Progress section
        var progressFrame = new FrameView("📊 Progress")
        {
            X = 1,
            Y = Pos.Bottom(profileFrame) + 3,
            Width = Dim.Percent(50),
            Height = 10
        };

        _statusLabel = new Label("Ready")
        {
            X = 1,
            Y = 1
        };

        _progressBar = new ProgressBar()
        {
            X = 1,
            Y = 3,
            Width = Dim.Fill() - 2,
            Height = 1
        };

        progressFrame.Add(_statusLabel, _progressBar);

        // Log section
        var logFrame = new FrameView("📋 Activity Log")
        {
            X = Pos.Right(progressFrame) + 1,
            Y = Pos.Bottom(optionsFrame) + 3,
            Width = Dim.Fill() - 1,
            Height = 10
        };

        _logView = new TextView()
        {
            X = 0,
            Y = 0,
            Width = Dim.Fill(),
            Height = Dim.Fill(),
            ReadOnly = true,
            WordWrap = true
        };

        logFrame.Add(_logView);

        // Add all components to main window
        _mainWindow.Add(menu, profileFrame, optionsFrame, exportButton, importButton, validateButton, refreshButton, progressFrame, logFrame);

        // Add keyboard shortcuts
        _mainWindow.KeyPress += (e) =>
        {
            if (e.KeyEvent.Key == Key.F5)
            {
                RefreshProfilesAction();
                e.Handled = true;
            }
            else if (e.KeyEvent.Key == Key.F1)
            {
                ShowAboutAction();
                e.Handled = true;
            }
            else if (e.KeyEvent.Key == (Key.CtrlMask | Key.Q))
            {
                Application.RequestStop();
                e.Handled = true;
            }
            else if (e.KeyEvent.Key == (Key.CtrlMask | Key.E))
            {
                ExportProfileAction();
                e.Handled = true;
            }
        };

        // Initialize with welcome message
        LogMessage("🚀 Firefox Migration Tool (Terminal.Gui) initialized");
        LogMessage($"📍 Platform: {_cliService.GetCurrentPlatform()}");
        LogMessage("💡 Keyboard shortcuts: F1=Help, F5=Refresh, Ctrl+E=Export, Ctrl+Q=Quit");
        LogMessage("📋 Loading Firefox profiles...");

        // Load profiles
        Task.Run(async () => await LoadProfilesAsync());
    }

    private async Task LoadProfilesAsync()
    {
        try
        {
            _availableProfiles = await _cliService.GetBrowserProfilesAsync("Firefox");
            
            var profileNames = _availableProfiles.Select(p => 
                $"👤 {p.Name} ({FormatFileSize(GetProfileSize(p.Path))})").ToArray();
            
            if (!profileNames.Any())
            {
                profileNames = new[] { "❌ No Firefox profiles found" };
            }
            
            Application.MainLoop.Invoke(() =>
            {
                _profilesList?.SetSource(profileNames);
            });
            
            LogMessage($"✅ Found {_availableProfiles.Count} Firefox profile(s)");
        }
        catch (Exception ex)
        {
            LogMessage($"❌ Error loading profiles: {ex.Message}");
        }
    }

    private void OnProfileSelected(ListViewItemEventArgs args)
    {
        if (args.Item >= 0 && args.Item < _availableProfiles.Count)
        {
            _selectedProfile = _availableProfiles[args.Item];
            LogMessage($"📋 Selected profile: {_selectedProfile.Name}");
            
            // Show profile details
            var profile = _selectedProfile;
            var size = GetProfileSize(profile.Path);
            var details = $"Profile: {profile.Name}\nPath: {profile.Path}\nSize: {FormatFileSize(size)}";
            
            // You could add a details panel here if needed
            LogMessage($"📊 Profile details - Size: {FormatFileSize(size)}");
        }
    }

    private async Task StartExportAsync()
    {
        if (_selectedProfile == null)
        {
            ShowMessage("Error", "Please select a profile to export");
            return;
        }

        LogMessage($"🚀 Starting export of profile: {_selectedProfile.Name}");
        
        var options = new ExportOptions
        {
            Browser = "Firefox",
            Profile = _selectedProfile.Name,
            OutputPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            DataTypes = new List<string> { "Bookmarks", "Passwords", "Cookies", "History", "Extensions" },
            TargetPlatform = "Linux"
        };

        try
        {
            UpdateStatus("Exporting profile...");
            UpdateProgress(0);
            
            var result = await _cliService.ExportProfileAsync(options, progress =>
            {
                Application.MainLoop.Invoke(() =>
                {
                    UpdateProgress((float)(progress / 100.0));
                    UpdateStatus($"Exporting... {progress:F0}%");
                });
            });

            if (result.Success)
            {
                UpdateStatus("Export completed successfully!");
                UpdateProgress(1.0f);
                LogMessage($"✅ Export completed: {result.FilePath}");
                ShowMessage("Success", $"Profile exported successfully!\n\nFile: {result.FilePath}");
            }
            else
            {
                UpdateStatus("Export failed");
                UpdateProgress(0);
                LogMessage($"❌ Export failed: {string.Join(", ", result.Errors)}");
                ShowMessage("Error", $"Export failed:\n{string.Join("\n", result.Errors)}");
            }
        }
        catch (Exception ex)
        {
            LogMessage($"❌ Export error: {ex.Message}");
            ShowMessage("Error", $"Export error: {ex.Message}");
        }
    }

    private void ShowImportDialog()
    {
        LogMessage("📥 Starting import process...");
        
        // Create a simple input dialog for package path
        var packagePath = "";
        var dialog = new Dialog("Import Firefox Profile", 60, 10);
        
        var pathLabel = new Label("Package file path:")
        {
            X = 1,
            Y = 1
        };
        
        var pathEntry = new TextField("")
        {
            X = 1,
            Y = 2,
            Width = Dim.Fill() - 2
        };
        
        var browseButton = new Button("Browse...")
        {
            X = 1,
            Y = 4
        };
        browseButton.Clicked += () =>
        {
            pathEntry.Text = @"C:\Users\YourUser\Desktop\firefox_export.zip";
            LogMessage("📁 Browse functionality - would open file dialog");
        };
        
        var importButton = new Button("Import")
        {
            X = Pos.Right(browseButton) + 2,
            Y = 4
        };
        importButton.Clicked += () =>
        {
            packagePath = pathEntry.Text.ToString();
            if (!string.IsNullOrEmpty(packagePath))
            {
                LogMessage($"📥 Importing from: {packagePath}");
                ShowMessage("Import", $"Would import from:\n{packagePath}");
                Application.RequestStop();
            }
        };
        
        var cancelButton = new Button("Cancel")
        {
            X = Pos.Right(importButton) + 2,
            Y = 4
        };
        cancelButton.Clicked += () => Application.RequestStop();
        
        dialog.Add(pathLabel, pathEntry, browseButton, importButton, cancelButton);
        Application.Run(dialog);
    }

    private void ShowValidateDialog()
    {
        LogMessage("🔍 Starting validation process...");
        
        var dialog = new Dialog("Validate Migration Package", 60, 8);
        
        var pathLabel = new Label("Package file path:")
        {
            X = 1,
            Y = 1
        };
        
        var pathEntry = new TextField("")
        {
            X = 1,
            Y = 2,
            Width = Dim.Fill() - 2
        };
        
        var validateButton = new Button("Validate")
        {
            X = 1,
            Y = 4
        };
        validateButton.Clicked += () =>
        {
            var packagePath = pathEntry.Text.ToString();
            if (!string.IsNullOrEmpty(packagePath))
            {
                LogMessage($"🔍 Validating: {packagePath}");
                Task.Run(async () => await ValidatePackageAsync(packagePath));
                Application.RequestStop();
            }
        };
        
        var cancelButton = new Button("Cancel")
        {
            X = Pos.Right(validateButton) + 2,
            Y = 4
        };
        cancelButton.Clicked += () => Application.RequestStop();
        
        dialog.Add(pathLabel, pathEntry, validateButton, cancelButton);
        Application.Run(dialog);
    }

    private async Task ValidatePackageAsync(string packagePath)
    {
        try
        {
            Application.MainLoop.Invoke(() => UpdateStatus("Validating package..."));
            
            var result = await _cliService.ValidatePackageAsync(packagePath);
            
            var message = $"Package Validation Results:\n\n" +
                         $"Valid: {(result.IsValid ? "✅ Yes" : "❌ No")}\n" +
                         $"Browser: {result.BrowserType}\n" +
                         $"Encrypted: {(result.IsEncrypted ? "🔒 Yes" : "🔓 No")}\n" +
                         $"Data Types: {string.Join(", ", result.SupportedDataTypes)}";
            
            if (result.Issues.Any())
            {
                message += $"\n\nIssues:\n{string.Join("\n", result.Issues)}";
            }
            
            Application.MainLoop.Invoke(() =>
            {
                ShowMessage("Validation Results", message);
                LogMessage($"✅ Package validation completed");
                UpdateStatus("Ready");
            });
        }
        catch (Exception ex)
        {
            Application.MainLoop.Invoke(() =>
            {
                ShowMessage("Error", $"Validation error: {ex.Message}");
                LogMessage($"❌ Validation error: {ex.Message}");
                UpdateStatus("Ready");
            });
        }
    }

    private void ShowAbout()
    {
        var about = $"🦊 {_config.ToolName} v3.0\n\n" +
                   $"{_config.ToolDescription}\n\n" +
                   $"Terminal.Gui Edition\n" +
                   $"Professional Firefox profile migration with cross-platform support.\n\n" +
                   $"© 2024 Browser Migration Tool Team";
        
        ShowMessage("About", about);
    }

    private void UpdateStatus(string status)
    {
        if (_statusLabel != null)
        {
            _statusLabel.Text = status;
        }
    }

    private void UpdateProgress(float progress)
    {
        if (_progressBar != null)
        {
            _progressBar.Fraction = progress;
        }
    }

    private void LogMessage(string message)
    {
        var timestamp = DateTime.Now.ToString("HH:mm:ss");
        var logEntry = $"[{timestamp}] {message}\n";
        
        Application.MainLoop.Invoke(() =>
        {
            if (_logView != null)
            {
                _logView.Text += logEntry;
                // Auto-scroll to bottom
                _logView.MoveEnd();
            }
        });
    }

    private void ShowMessage(string title, string message)
    {
        MessageBox.Query(title, message, "OK");
    }

    // Action methods for menu and button events
    private void ExportProfileAction()
    {
        Task.Run(async () => await StartExportAsync());
    }

    private void ImportProfileAction()
    {
        ShowImportDialog();
    }

    private void ValidatePackageAction()
    {
        ShowValidateDialog();
    }

    private void RefreshProfilesAction()
    {
        Task.Run(async () => await LoadProfilesAsync());
    }

    private void ShowAboutAction()
    {
        ShowAbout();
    }

    private long GetProfileSize(string profilePath)
    {
        try
        {
            if (!Directory.Exists(profilePath))
                return 0;
            return new DirectoryInfo(profilePath).EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length);
        }
        catch
        {
            return 0;
        }
    }

    private string FormatFileSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }
}