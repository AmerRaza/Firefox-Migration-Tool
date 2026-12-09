using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Data.SQLite;
using Newtonsoft.Json;

namespace BrowserMigrationTool.CLI.Services
{
    /// <summary>
    /// Simplified Firefox cross-platform migration service for urgent CLI use
    /// </summary>
    public class FirefoxCrossPlatformService
    {
        public async Task<FirefoxExportResult> ExportFirefoxForCrossPlatform(string profilePath, string outputPath, string targetPlatform, Action<double> progressCallback)
        {
            try
            {
                progressCallback(5);
                
                if (!Directory.Exists(profilePath))
                {
                    return new FirefoxExportResult
                    {
                        Success = false,
                        Error = $"Firefox profile not found: {profilePath}"
                    };
                }

                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var currentPlatform = GetCurrentPlatform();
                var fileName = $"Firefox_{currentPlatform}_to_{targetPlatform}_{timestamp}.zip";
                var zipPath = Path.Combine(outputPath, fileName);

                progressCallback(10);

                // Create temporary directory for export
                var tempDir = Path.Combine(Path.GetTempPath(), $"firefox_export_{Guid.NewGuid()}");
                Directory.CreateDirectory(tempDir);

                try
                {
                    // Create cross-platform metadata
                    await CreateCrossPlatformMetadata(tempDir, profilePath, currentPlatform, targetPlatform);
                    progressCallback(20);

                    // Copy essential Firefox files
                    var copiedFiles = await CopyEssentialFirefoxFiles(profilePath, tempDir, progressCallback);
                    progressCallback(70);

                    // Create cross-platform compatibility report
                    var compatibilityReport = await CreateCompatibilityReport(profilePath, currentPlatform, targetPlatform);
                    await File.WriteAllTextAsync(Path.Combine(tempDir, "compatibility_report.json"), 
                        JsonConvert.SerializeObject(compatibilityReport, Formatting.Indented));
                    progressCallback(80);

                    // Create the ZIP package
                    if (File.Exists(zipPath))
                        File.Delete(zipPath);

                    ZipFile.CreateFromDirectory(tempDir, zipPath);
                    progressCallback(95);

                    var fileInfo = new FileInfo(zipPath);
                    progressCallback(100);

                    return new FirefoxExportResult
                    {
                        Success = true,
                        FilePath = zipPath,
                        FileSize = fileInfo.Length,
                        CopiedFiles = copiedFiles,
                        CompatibilityReport = compatibilityReport
                    };
                }
                finally
                {
                    // Cleanup temp directory
                    if (Directory.Exists(tempDir))
                    {
                        try
                        {
                            Directory.Delete(tempDir, true);
                        }
                        catch
                        {
                            // Ignore cleanup errors
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return new FirefoxExportResult
                {
                    Success = false,
                    Error = $"Export failed: {ex.Message}"
                };
            }
        }

        public async Task<FirefoxImportResult> ImportFirefoxFromCrossPlatform(string packagePath, string targetProfilePath, Action<double> progressCallback)
        {
            try
            {
                progressCallback(5);

                if (!File.Exists(packagePath))
                {
                    return new FirefoxImportResult
                    {
                        Success = false,
                        Error = $"Package file not found: {packagePath}"
                    };
                }

                if (!Directory.Exists(targetProfilePath))
                {
                    Directory.CreateDirectory(targetProfilePath);
                }

                progressCallback(10);

                // Close Firefox if running
                await CloseFirefoxProcesses();
                progressCallback(15);

                using (var archive = ZipFile.OpenRead(packagePath))
                {
                    // Validate cross-platform package
                    var validation = await ValidateCrossPlatformPackage(archive);
                    if (!validation.IsValid)
                    {
                        return new FirefoxImportResult
                        {
                            Success = false,
                            Error = $"Invalid cross-platform package: {string.Join(", ", validation.Issues)}"
                        };
                    }

                    progressCallback(25);

                    // Import Firefox files
                    var importedFiles = await ImportFirefoxFiles(archive, targetProfilePath, progressCallback);
                    progressCallback(90);

                    // Apply cross-platform adaptations
                    await ApplyCrossPlatformAdaptations(targetProfilePath, validation.SourcePlatform, GetCurrentPlatform());
                    progressCallback(100);

                    return new FirefoxImportResult
                    {
                        Success = true,
                        ImportedFiles = importedFiles,
                        SourcePlatform = validation.SourcePlatform,
                        TargetPlatform = GetCurrentPlatform()
                    };
                }
            }
            catch (Exception ex)
            {
                return new FirefoxImportResult
                {
                    Success = false,
                    Error = $"Import failed: {ex.Message}"
                };
            }
        }

        private async Task CreateCrossPlatformMetadata(string tempDir, string profilePath, string sourcePlatform, string targetPlatform)
        {
            var metadata = new
            {
                ExportDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                ExportTool = "Browser Migration Tool CLI",
                Version = "3.0.0",
                BrowserType = "Firefox",
                SourcePlatform = sourcePlatform,
                TargetPlatform = targetPlatform,
                ProfilePath = profilePath,
                CrossPlatformCompatible = true,
                SupportedDataTypes = new[] { "Cookies", "Passwords", "Bookmarks", "History", "Extensions", "Preferences" }
            };

            await File.WriteAllTextAsync(Path.Combine(tempDir, "cross_platform_metadata.json"), 
                JsonConvert.SerializeObject(metadata, Formatting.Indented));
        }

        private async Task<int> CopyEssentialFirefoxFiles(string profilePath, string tempDir, Action<double> progressCallback)
        {
            var firefoxFiles = new Dictionary<string, string[]>
            {
                ["Core"] = new[] { "prefs.js", "user.js" },
                ["Cookies"] = new[] { "cookies.sqlite", "cookies.sqlite-shm", "cookies.sqlite-wal" },
                ["Passwords"] = new[] { "key4.db", "logins.json", "cert9.db" },
                ["Bookmarks"] = new[] { "places.sqlite", "places.sqlite-shm", "places.sqlite-wal", "favicons.sqlite" },
                ["Extensions"] = new[] { "extensions.json", "extension-settings.json", "addonStartup.json.lz4" },
                ["Sessions"] = new[] { "sessionstore.jsonlz4", "recovery.jsonlz4" },
                ["Autofill"] = new[] { "formhistory.sqlite" }
            };

            int copiedFiles = 0;
            int totalFiles = firefoxFiles.Values.SelectMany(f => f).Count();
            int currentFile = 0;

            foreach (var category in firefoxFiles)
            {
                var categoryDir = Path.Combine(tempDir, category.Key);
                Directory.CreateDirectory(categoryDir);

                foreach (var fileName in category.Value)
                {
                    var sourceFile = Path.Combine(profilePath, fileName);
                    var targetFile = Path.Combine(categoryDir, fileName);

                    if (File.Exists(sourceFile))
                    {
                        try
                        {
                            File.Copy(sourceFile, targetFile, true);
                            copiedFiles++;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Warning: Could not copy {fileName}: {ex.Message}");
                        }
                    }

                    currentFile++;
                    var fileProgress = 20 + (currentFile * 50.0 / totalFiles);
                    progressCallback(fileProgress);
                }
            }

            // Copy extensions directory if it exists
            var extensionsDir = Path.Combine(profilePath, "extensions");
            if (Directory.Exists(extensionsDir))
            {
                var targetExtensionsDir = Path.Combine(tempDir, "Extensions");
                await CopyDirectoryRecursively(extensionsDir, targetExtensionsDir);
                copiedFiles += Directory.GetFiles(extensionsDir, "*", SearchOption.AllDirectories).Length;
            }

            return copiedFiles;
        }

        private async Task CopyDirectoryRecursively(string sourceDir, string targetDir)
        {
            Directory.CreateDirectory(targetDir);

            foreach (var file in Directory.GetFiles(sourceDir))
            {
                var fileName = Path.GetFileName(file);
                var targetFile = Path.Combine(targetDir, fileName);
                File.Copy(file, targetFile, true);
            }

            foreach (var subDir in Directory.GetDirectories(sourceDir))
            {
                var dirName = Path.GetFileName(subDir);
                var targetSubDir = Path.Combine(targetDir, dirName);
                await CopyDirectoryRecursively(subDir, targetSubDir);
            }
        }

        private async Task<CrossPlatformCompatibilityReport> CreateCompatibilityReport(string profilePath, string sourcePlatform, string targetPlatform)
        {
            var report = new CrossPlatformCompatibilityReport
            {
                SourcePlatform = sourcePlatform,
                TargetPlatform = targetPlatform,
                CompatibilityLevel = "High",
                Issues = new List<string>(),
                Recommendations = new List<string>()
            };

            // Check for platform-specific issues
            if (sourcePlatform != targetPlatform)
            {
                report.Recommendations.Add("Review extension compatibility after import");
                report.Recommendations.Add("Check font preferences may need adjustment");
                
                if ((sourcePlatform == "Windows" && targetPlatform == "Linux") ||
                    (sourcePlatform == "Linux" && targetPlatform == "Windows"))
                {
                    report.Recommendations.Add("File path preferences will be automatically adapted");
                }
            }

            // Count data items
            report.EstimatedBookmarks = await CountFirefoxBookmarks(profilePath);
            report.EstimatedPasswords = await CountFirefoxPasswords(profilePath);
            report.EstimatedCookies = await CountFirefoxCookies(profilePath);

            return report;
        }

        private async Task<PackageValidation> ValidateCrossPlatformPackage(ZipArchive archive)
        {
            var validation = new PackageValidation { IsValid = true, Issues = new List<string>() };

            // Check for cross-platform metadata
            var metadataEntry = archive.Entries.FirstOrDefault(e => e.Name == "cross_platform_metadata.json");
            if (metadataEntry == null)
            {
                validation.Issues.Add("Missing cross-platform metadata");
                validation.IsValid = false;
                return validation;
            }

            // Read metadata
            using (var stream = metadataEntry.Open())
            using (var reader = new StreamReader(stream))
            {
                var metadataJson = await reader.ReadToEndAsync();
                try
                {
                    var metadata = JsonConvert.DeserializeObject<dynamic>(metadataJson);
                    validation.SourcePlatform = metadata?.SourcePlatform?.ToString() ?? "Unknown";
                    validation.BrowserType = metadata?.BrowserType?.ToString() ?? "Unknown";
                    
                    if (validation.BrowserType != "Firefox")
                    {
                        validation.Issues.Add("Package is not a Firefox cross-platform export");
                        validation.IsValid = false;
                    }
                }
                catch
                {
                    validation.Issues.Add("Invalid metadata format");
                    validation.IsValid = false;
                }
            }

            return validation;
        }

        private async Task<int> ImportFirefoxFiles(ZipArchive archive, string targetProfilePath, Action<double> progressCallback)
        {
            int importedFiles = 0;
            var entries = archive.Entries.Where(e => !string.IsNullOrEmpty(e.Name) && 
                                                    !e.Name.EndsWith(".json") && 
                                                    !e.Name.EndsWith(".txt")).ToList();

            for (int i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                
                // Skip metadata files
                if (entry.Name.Contains("metadata") || entry.Name.Contains("report"))
                    continue;

                // Determine target path
                var relativePath = entry.FullName;
                if (relativePath.Contains("/"))
                {
                    // Remove category folder from path for direct profile import
                    var parts = relativePath.Split('/');
                    if (parts.Length > 1)
                    {
                        relativePath = parts[parts.Length - 1]; // Just the filename
                    }
                }

                var targetFile = Path.Combine(targetProfilePath, relativePath);
                var targetDir = Path.GetDirectoryName(targetFile);
                
                if (!string.IsNullOrEmpty(targetDir) && !Directory.Exists(targetDir))
                {
                    Directory.CreateDirectory(targetDir);
                }

                try
                {
                    using (var sourceStream = entry.Open())
                    using (var targetStream = File.Create(targetFile))
                    {
                        await sourceStream.CopyToAsync(targetStream);
                    }
                    importedFiles++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Warning: Could not import {entry.Name}: {ex.Message}");
                }

                var progress = 25 + (i * 65.0 / entries.Count);
                progressCallback(progress);
            }

            return importedFiles;
        }

        private async Task ApplyCrossPlatformAdaptations(string profilePath, string sourcePlatform, string targetPlatform)
        {
            if (sourcePlatform == targetPlatform)
                return;

            // Adapt preferences for cross-platform compatibility
            var prefsFile = Path.Combine(profilePath, "prefs.js");
            if (File.Exists(prefsFile))
            {
                var prefs = await File.ReadAllTextAsync(prefsFile);
                
                // Remove platform-specific preferences
                var linesToRemove = new[]
                {
                    "browser.shell.checkDefaultBrowser",
                    "font.name.serif.x-western",
                    "font.name.sans-serif.x-western",
                    "browser.download.dir"
                };

                var lines = prefs.Split('\n').ToList();
                lines.RemoveAll(line => linesToRemove.Any(remove => line.Contains(remove)));
                
                await File.WriteAllTextAsync(prefsFile, string.Join('\n', lines));
            }
        }

        private async Task CloseFirefoxProcesses()
        {
            try
            {
                var processes = System.Diagnostics.Process.GetProcessesByName("firefox");
                foreach (var process in processes)
                {
                    try
                    {
                        process.CloseMainWindow();
                        if (!process.WaitForExit(5000))
                        {
                            process.Kill();
                        }
                    }
                    catch
                    {
                        // Ignore errors
                    }
                }
                
                if (processes.Length > 0)
                {
                    await Task.Delay(2000); // Wait for file locks to release
                }
            }
            catch
            {
                // Ignore errors
            }
        }

        private async Task<int> CountFirefoxBookmarks(string profilePath)
        {
            try
            {
                var placesDb = Path.Combine(profilePath, "places.sqlite");
                if (!File.Exists(placesDb))
                    return 0;

                var tempDb = Path.Combine(Path.GetTempPath(), $"places_temp_{Guid.NewGuid()}.sqlite");
                File.Copy(placesDb, tempDb);

                try
                {
                    using var connection = new SQLiteConnection($"Data Source={tempDb}");
                    connection.Open();
                    using var command = new SQLiteCommand("SELECT COUNT(*) FROM moz_bookmarks WHERE type = 1", connection);
                    var result = await command.ExecuteScalarAsync();
                    return Convert.ToInt32(result);
                }
                finally
                {
                    if (File.Exists(tempDb))
                        File.Delete(tempDb);
                }
            }
            catch
            {
                return 0;
            }
        }

        private async Task<int> CountFirefoxPasswords(string profilePath)
        {
            try
            {
                var loginsFile = Path.Combine(profilePath, "logins.json");
                if (!File.Exists(loginsFile))
                    return 0;

                var content = await File.ReadAllTextAsync(loginsFile);
                var data = JsonConvert.DeserializeObject<dynamic>(content);
                return data?.logins?.Count ?? 0;
            }
            catch
            {
                return 0;
            }
        }

        private async Task<int> CountFirefoxCookies(string profilePath)
        {
            try
            {
                var cookiesDb = Path.Combine(profilePath, "cookies.sqlite");
                if (!File.Exists(cookiesDb))
                    return 0;

                var tempDb = Path.Combine(Path.GetTempPath(), $"cookies_temp_{Guid.NewGuid()}.sqlite");
                File.Copy(cookiesDb, tempDb);

                try
                {
                    using var connection = new SQLiteConnection($"Data Source={tempDb}");
                    connection.Open();
                    using var command = new SQLiteCommand("SELECT COUNT(*) FROM moz_cookies", connection);
                    var result = await command.ExecuteScalarAsync();
                    return Convert.ToInt32(result);
                }
                finally
                {
                    if (File.Exists(tempDb))
                        File.Delete(tempDb);
                }
            }
            catch
            {
                return 0;
            }
        }

        private string GetCurrentPlatform()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return "Windows";
            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                return "macOS";
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                return "Linux";
            return "Unknown";
        }
    }

    // Data models for Firefox cross-platform service
    public class FirefoxExportResult
    {
        public bool Success { get; set; }
        public string? FilePath { get; set; }
        public long FileSize { get; set; }
        public int CopiedFiles { get; set; }
        public string? Error { get; set; }
        public CrossPlatformCompatibilityReport? CompatibilityReport { get; set; }
    }

    public class FirefoxImportResult
    {
        public bool Success { get; set; }
        public int ImportedFiles { get; set; }
        public string? SourcePlatform { get; set; }
        public string? TargetPlatform { get; set; }
        public string? Error { get; set; }
    }

    public class CrossPlatformCompatibilityReport
    {
        public string SourcePlatform { get; set; } = "";
        public string TargetPlatform { get; set; } = "";
        public string CompatibilityLevel { get; set; } = "";
        public List<string> Issues { get; set; } = new();
        public List<string> Recommendations { get; set; } = new();
        public int EstimatedBookmarks { get; set; }
        public int EstimatedPasswords { get; set; }
        public int EstimatedCookies { get; set; }
    }

    public class PackageValidation
    {
        public bool IsValid { get; set; }
        public List<string> Issues { get; set; } = new();
        public string SourcePlatform { get; set; } = "";
        public string BrowserType { get; set; } = "";
    }
}