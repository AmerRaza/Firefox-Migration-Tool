using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Spectre.Console;

namespace BrowserMigrationTool.CLI.Services;

/// <summary>
/// Main service for CLI operations - interfaces with existing browser migration services
/// </summary>
public class CLIService
{
    public string GetCurrentPlatform()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            return "Windows";
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            return "macOS";
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            return "Linux";
        return "Unknown";
    }

    public async Task<List<string>> GetAvailableBrowsersAsync()
    {
        var browsers = new List<string>();
        
        // This would integrate with your existing browser detection
        // For now, return mock data based on platform
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            if (File.Exists(@"C:\Program Files\Mozilla Firefox\firefox.exe") || 
                File.Exists(@"C:\Program Files (x86)\Mozilla Firefox\firefox.exe"))
                browsers.Add("Firefox");
                
            if (File.Exists(@"C:\Program Files\Google\Chrome\Application\chrome.exe") ||
                File.Exists(@"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe"))
                browsers.Add("Chrome");
                
            if (File.Exists(@"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"))
                browsers.Add("Edge");
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            if (Directory.Exists("/Applications/Firefox.app"))
                browsers.Add("Firefox");
            if (Directory.Exists("/Applications/Google Chrome.app"))
                browsers.Add("Chrome");
            if (Directory.Exists("/Applications/Safari.app"))
                browsers.Add("Safari");
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            // Check common Linux browser locations
            var linuxBrowsers = new Dictionary<string, string[]>
            {
                ["Firefox"] = new[] { "/usr/bin/firefox", "/usr/local/bin/firefox" },
                ["Chrome"] = new[] { "/usr/bin/google-chrome", "/usr/bin/google-chrome-stable" },
                ["Chromium"] = new[] { "/usr/bin/chromium", "/usr/bin/chromium-browser" }
            };
            
            foreach (var browser in linuxBrowsers)
            {
                if (browser.Value.Any(File.Exists))
                    browsers.Add(browser.Key);
            }
        }
        
        return browsers;
    }

    public async Task<List<BrowserProfile>> GetBrowserProfilesAsync(string browser)
    {
        var profiles = new List<BrowserProfile>();
        
        try
        {
            if (browser.ToLower() == "firefox")
            {
                // Simplified Firefox profile detection
                string profilesPath = GetBrowserProfilesPath("firefox");
                
                if (Directory.Exists(profilesPath))
                {
                    var profileDirs = Directory.GetDirectories(profilesPath);
                    
                    foreach (var profileDir in profileDirs)
                    {
                        // Check if this is a valid Firefox profile
                        if (File.Exists(Path.Combine(profileDir, "prefs.js")) ||
                            File.Exists(Path.Combine(profileDir, "places.sqlite")))
                        {
                            var profileName = ExtractFirefoxProfileName(Path.GetFileName(profileDir));
                            
                            profiles.Add(new BrowserProfile
                            {
                                Name = profileName,
                                Path = profileDir,
                                Email = await TryGetProfileEmail(profileDir, browser)
                            });
                        }
                    }
                }
            }
            else
            {
                // Basic support for other browsers
                string profilesPath = GetBrowserProfilesPath(browser);
                
                if (Directory.Exists(profilesPath))
                {
                    var profileDirs = Directory.GetDirectories(profilesPath);
                    
                    foreach (var profileDir in profileDirs)
                    {
                        var profileName = Path.GetFileName(profileDir);
                        
                        // Basic validation - check for key files
                        bool isValidProfile = browser.ToLower() switch
                        {
                            "chrome" => File.Exists(Path.Combine(profileDir, "Preferences")),
                            "edge" => File.Exists(Path.Combine(profileDir, "Preferences")),
                            _ => Directory.GetFiles(profileDir).Length > 0
                        };
                        
                        if (isValidProfile)
                        {
                            profiles.Add(new BrowserProfile
                            {
                                Name = profileName,
                                Path = profileDir,
                                Email = await TryGetProfileEmail(profileDir, browser)
                            });
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting profiles for {browser}: {ex.Message}");
        }
        
        return profiles;
    }

    public async Task<ExportResult> ExportProfileAsync(ExportOptions options, Action<double> progressCallback)
    {
        try
        {
            progressCallback(5);
            
            // For Firefox, use the cross-platform service
            if (options.Browser.ToLower() == "firefox")
            {
                var profilePath = await GetFirefoxProfilePath(options.Profile);
                if (string.IsNullOrEmpty(profilePath))
                {
                    return new ExportResult
                    {
                        Success = false,
                        Errors = { $"Firefox profile '{options.Profile}' not found" }
                    };
                }

                var firefoxService = new FirefoxCrossPlatformService();
                var result = await firefoxService.ExportFirefoxForCrossPlatform(
                    profilePath, 
                    options.OutputPath, 
                    options.TargetPlatform ?? "linux", 
                    progressCallback);

                if (result.Success)
                {
                    return new ExportResult
                    {
                        Success = true,
                        FilePath = result.FilePath,
                        Summary = new ExportSummary
                        {
                            BrowserName = "Firefox",
                            ProfileName = options.Profile,
                            TotalItemsExported = result.CopiedFiles,
                            ExportDate = DateTime.Now
                        }
                    };
                }
                else
                {
                    return new ExportResult
                    {
                        Success = false,
                        Errors = { result.Error ?? "Unknown error" }
                    };
                }
            }
            else
            {
                return new ExportResult
                {
                    Success = false,
                    Errors = { "Only Firefox is currently supported for cross-platform export" }
                };
            }
        }
        catch (Exception ex)
        {
            return new ExportResult
            {
                Success = false,
                Errors = { $"Export failed: {ex.Message}" }
            };
        }
    }

    public async Task<ImportResult> ImportProfileAsync(ImportOptions options, Action<double> progressCallback)
    {
        try
        {
            progressCallback(5);

            // For Firefox, use the cross-platform service
            if (options.TargetBrowser.ToLower() == "firefox")
            {
                var targetProfilePath = await GetFirefoxProfilePath(options.TargetProfile);
                if (string.IsNullOrEmpty(targetProfilePath))
                {
                    return new ImportResult
                    {
                        Success = false,
                        Errors = { $"Firefox profile '{options.TargetProfile}' not found" }
                    };
                }

                var firefoxService = new FirefoxCrossPlatformService();
                var result = await firefoxService.ImportFirefoxFromCrossPlatform(
                    options.PackagePath,
                    targetProfilePath,
                    progressCallback);

                if (result.Success)
                {
                    return new ImportResult
                    {
                        Success = true,
                        Summary = new ImportSummary
                        {
                            SourceBrowser = result.SourcePlatform ?? "Unknown",
                            TargetBrowser = "Firefox",
                            ImportDate = DateTime.Now,
                            Duration = TimeSpan.FromSeconds(5) // Approximate
                        }
                    };
                }
                else
                {
                    return new ImportResult
                    {
                        Success = false,
                        Errors = { result.Error ?? "Unknown error" }
                    };
                }
            }
            else
            {
                return new ImportResult
                {
                    Success = false,
                    Errors = { "Only Firefox is currently supported for cross-platform import" }
                };
            }
        }
        catch (Exception ex)
        {
            return new ImportResult
            {
                Success = false,
                Errors = { $"Import failed: {ex.Message}" }
            };
        }
    }

    public async Task<PackageValidationResult> ValidatePackageAsync(string packagePath)
    {
        var result = new PackageValidationResult();
        
        try
        {
            if (!File.Exists(packagePath))
            {
                result.Issues.Add("Package file not found");
                return result;
            }
            
            var fileInfo = new FileInfo(packagePath);
            result.IsValid = fileInfo.Extension.ToLower() == ".zip" && fileInfo.Length > 0;
            result.BrowserType = "Firefox"; // Mock detection
            result.SupportedDataTypes = new List<string> { "bookmarks", "passwords", "cookies", "history" };
            result.IsEncrypted = packagePath.Contains("encrypted");
            
            if (!result.IsValid)
            {
                result.Issues.Add("Invalid package format");
            }
        }
        catch (Exception ex)
        {
            result.Issues.Add($"Validation error: {ex.Message}");
        }
        
        return result;
    }

    public async Task<CrossPlatformValidationResult> ValidateCrossPlatformPackageAsync(string packagePath)
    {
        var result = new CrossPlatformValidationResult();
        
        try
        {
            // Mock cross-platform validation
            result.IsCompatible = packagePath.Contains("cross-platform") || packagePath.Contains("firefox");
            result.SourcePlatform = "Linux";
            result.TargetPlatform = GetCurrentPlatform();
            result.CompatibleExtensions = 5;
            result.IncompatibleExtensions = 1;
            result.FilteredPreferences = new List<string> 
            { 
                "browser.shell.checkDefaultBrowser",
                "font.name.serif.x-western"
            };
            
            if (result.IncompatibleExtensions > 0)
            {
                result.Warnings.Add($"{result.IncompatibleExtensions} extension(s) may not work on {result.TargetPlatform}");
            }
            
            result.ExtensionCompatibility = new List<ExtensionCompatibilityInfo>
            {
                new ExtensionCompatibilityInfo
                {
                    Name = "uBlock Origin",
                    IsCrossPlatform = true,
                    CompatibilityReason = "Web extension - fully cross-platform"
                },
                new ExtensionCompatibilityInfo
                {
                    Name = "Native App Extension",
                    IsCrossPlatform = false,
                    CompatibilityReason = "Contains native components"
                }
            };
        }
        catch (Exception ex)
        {
            result.CompatibilityIssues.Add($"Validation error: {ex.Message}");
        }
        
        return result;
    }

    public async Task<CrossPlatformExportResult> ExportCrossPlatformAsync(CrossPlatformExportOptions options, Action<double> progressCallback)
    {
        progressCallback(10);
        await Task.Delay(500);
        
        progressCallback(50);
        await Task.Delay(500);
        
        progressCallback(90);
        await Task.Delay(300);
        
        progressCallback(100);
        
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var fileName = $"{options.Browser}_{options.SourcePlatform}_to_{options.TargetPlatform}_{timestamp}.zip";
        var filePath = Path.Combine(options.OutputPath, fileName);
        
        // Create mock cross-platform export
        await File.WriteAllTextAsync(filePath, $"Mock cross-platform export: {options.SourcePlatform} → {options.TargetPlatform}");
        
        return new CrossPlatformExportResult
        {
            Success = true,
            FilePath = filePath,
            CompatibilityReport = new CompatibilityReport
            {
                CompatibleExtensions = 5,
                IncompatibleExtensions = 1,
                FilteredPreferences = 3
            }
        };
    }

    public async Task<BrowserInfo> GetBrowserInfoAsync(string browser)
    {
        // Mock browser info
        return new BrowserInfo
        {
            Name = browser,
            Path = GetBrowserExecutablePath(browser),
            Version = "120.0.0"
        };
    }

    public async Task<long> GetProfileSizeAsync(string profilePath)
    {
        try
        {
            if (!Directory.Exists(profilePath))
                return 0;
                
            var dirInfo = new DirectoryInfo(profilePath);
            return dirInfo.EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length);
        }
        catch
        {
            return 0;
        }
    }

    public async Task<DateTime?> GetProfileLastUsedAsync(string profilePath)
    {
        try
        {
            if (!Directory.Exists(profilePath))
                return null;
                
            return Directory.GetLastWriteTime(profilePath);
        }
        catch
        {
            return null;
        }
    }

    public async Task<List<string>> GetAvailableDataTypesAsync(string profilePath)
    {
        var dataTypes = new List<string>();
        
        try
        {
            if (File.Exists(Path.Combine(profilePath, "places.sqlite")))
            {
                dataTypes.AddRange(new[] { "bookmarks", "history" });
            }
            
            if (File.Exists(Path.Combine(profilePath, "cookies.sqlite")))
            {
                dataTypes.Add("cookies");
            }
            
            if (File.Exists(Path.Combine(profilePath, "logins.json")))
            {
                dataTypes.Add("passwords");
            }
            
            if (Directory.Exists(Path.Combine(profilePath, "extensions")))
            {
                dataTypes.Add("extensions");
            }
        }
        catch
        {
            // Return default data types on error
            dataTypes.AddRange(new[] { "bookmarks", "history", "cookies" });
        }
        
        return dataTypes;
    }

    public async Task<int> EstimateDataTypeItemsAsync(string packagePath, string dataType)
    {
        // Mock estimation
        return dataType switch
        {
            "bookmarks" => 150,
            "passwords" => 45,
            "cookies" => 2500,
            "history" => 10000,
            "extensions" => 8,
            _ => 0
        };
    }

    private string GetBrowserProfilesPath(string browser)
    {
        var platform = GetCurrentPlatform();
        
        return browser.ToLower() switch
        {
            "firefox" => platform switch
            {
                "Windows" => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Mozilla", "Firefox", "Profiles"),
                "macOS" => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Library", "Application Support", "Firefox", "Profiles"),
                "Linux" => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".mozilla", "firefox"),
                _ => ""
            },
            "chrome" => platform switch
            {
                "Windows" => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Google", "Chrome", "User Data"),
                "macOS" => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Library", "Application Support", "Google", "Chrome"),
                "Linux" => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config", "google-chrome"),
                _ => ""
            },
            _ => ""
        };
    }

    private string? GetBrowserExecutablePath(string browser)
    {
        var platform = GetCurrentPlatform();
        
        return browser.ToLower() switch
        {
            "firefox" => platform switch
            {
                "Windows" => @"C:\Program Files\Mozilla Firefox\firefox.exe",
                "macOS" => "/Applications/Firefox.app/Contents/MacOS/firefox",
                "Linux" => "/usr/bin/firefox",
                _ => null
            },
            "chrome" => platform switch
            {
                "Windows" => @"C:\Program Files\Google\Chrome\Application\chrome.exe",
                "macOS" => "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome",
                "Linux" => "/usr/bin/google-chrome",
                _ => null
            },
            _ => null
        };
    }

    private async Task<string?> TryGetProfileEmail(string profilePath, string browser)
    {
        try
        {
            if (browser.ToLower() == "firefox")
            {
                // Try to read email from prefs.js
                var prefsFile = Path.Combine(profilePath, "prefs.js");
                if (File.Exists(prefsFile))
                {
                    var content = await File.ReadAllTextAsync(prefsFile);
                    // Look for email-related preferences
                    // This is a simplified implementation
                    return null; // Would implement actual email extraction
                }
            }
        }
        catch
        {
            // Ignore errors
        }
        
        return null;
    }

    private async Task<BrowserProfile?> GetBrowserProfileAsync(string browser, string profileName)
    {
        var profiles = await GetBrowserProfilesAsync(browser);
        return profiles.FirstOrDefault(p => p.Name.Equals(profileName, StringComparison.OrdinalIgnoreCase));
    }

    private async Task<string?> GetFirefoxProfilePath(string profileName)
    {
        var profiles = await GetBrowserProfilesAsync("firefox");
        var profile = profiles.FirstOrDefault(p => p.Name.Equals(profileName, StringComparison.OrdinalIgnoreCase));
        return profile?.Path;
    }

    private string ExtractFirefoxProfileName(string directoryName)
    {
        // Firefox profile directories are typically named like:
        // "xxxxxxxx.profile-name" where x's are random characters
        if (directoryName.Contains("."))
        {
            int dotIndex = directoryName.IndexOf('.');
            if (dotIndex > 0 && dotIndex < directoryName.Length - 1)
            {
                string profileName = directoryName.Substring(dotIndex + 1);
                profileName = profileName.Replace("-", " ");
                return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(profileName);
            }
        }
        return directoryName;
    }
}

// Data models for CLI service
public class BrowserProfile
{
    public string Name { get; set; } = "";
    public string Path { get; set; } = "";
    public string? Email { get; set; }
}

public class ExportOptions
{
    public string Browser { get; set; } = "";
    public string Profile { get; set; } = "";
    public string OutputPath { get; set; } = "";
    public List<string> DataTypes { get; set; } = new();
    public bool EnableEncryption { get; set; }
    public string? EncryptionPassword { get; set; }
    public string? TargetPlatform { get; set; }
}

public class ImportOptions
{
    public string PackagePath { get; set; } = "";
    public string TargetBrowser { get; set; } = "";
    public string TargetProfile { get; set; } = "";
    public string? DecryptionPassword { get; set; }
    public bool OverwriteExisting { get; set; }
}

public class CrossPlatformExportOptions
{
    public string Browser { get; set; } = "";
    public string Profile { get; set; } = "";
    public string SourcePlatform { get; set; } = "";
    public string TargetPlatform { get; set; } = "";
    public string OutputPath { get; set; } = "";
    public bool ValidateExtensions { get; set; }
    public bool FilterPreferences { get; set; }
    public bool ConvertPaths { get; set; }
}

public class ExportResult
{
    public bool Success { get; set; }
    public string? FilePath { get; set; }
    public ExportSummary? Summary { get; set; }
    public List<string> Errors { get; set; } = new();
}

public class ImportResult
{
    public bool Success { get; set; }
    public ImportSummary? Summary { get; set; }
    public List<string> Errors { get; set; } = new();
}

public class CrossPlatformExportResult
{
    public bool Success { get; set; }
    public string? FilePath { get; set; }
    public CompatibilityReport? CompatibilityReport { get; set; }
    public List<string> Errors { get; set; } = new();
}

public class ExportSummary
{
    public string BrowserName { get; set; } = "";
    public string ProfileName { get; set; } = "";
    public int TotalItemsExported { get; set; }
    public DateTime ExportDate { get; set; }
}

public class ImportSummary
{
    public string SourceBrowser { get; set; } = "";
    public string TargetBrowser { get; set; } = "";
    public DateTime ImportDate { get; set; }
    public TimeSpan Duration { get; set; }
}

public class PackageValidationResult
{
    public bool IsValid { get; set; }
    public string BrowserType { get; set; } = "";
    public List<string> SupportedDataTypes { get; set; } = new();
    public List<string> Issues { get; set; } = new();
    public bool IsEncrypted { get; set; }
    public bool IsCrossPlatform { get; set; }
}

public class CrossPlatformValidationResult
{
    public bool IsCompatible { get; set; }
    public string SourcePlatform { get; set; } = "";
    public string TargetPlatform { get; set; } = "";
    public int CompatibleExtensions { get; set; }
    public int IncompatibleExtensions { get; set; }
    public List<string> FilteredPreferences { get; set; } = new();
    public List<string> CompatibilityIssues { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public List<ExtensionCompatibilityInfo> ExtensionCompatibility { get; set; } = new();
}

public class ExtensionCompatibilityInfo
{
    public string Name { get; set; } = "";
    public bool IsCrossPlatform { get; set; }
    public string CompatibilityReason { get; set; } = "";
}

public class CompatibilityReport
{
    public int CompatibleExtensions { get; set; }
    public int IncompatibleExtensions { get; set; }
    public int FilteredPreferences { get; set; }
}

public class BrowserInfo
{
    public string Name { get; set; } = "";
    public string? Path { get; set; }
    public string? Version { get; set; }
}