using System;
using System.IO;
using System.Text.Json;

namespace BrowserMigrationTool.CLI.Configuration
{
    public class ToolConfiguration
    {
        public string ToolMode { get; set; } = "Universal"; // Universal, Firefox, Chrome, Edge
        public string? DefaultUI { get; set; } = "spectre"; // spectre, gui, auto
        public string PrimaryBrowser { get; set; } = "Firefox";
        public string ToolName { get; set; } = "Browser Migration Tool";
        public string ToolDescription { get; set; } = "Cross-Platform Browser Migration";
        public string[] SupportedBrowsers { get; set; } = { "Firefox", "Chrome", "Edge" };
        public bool ShowAllBrowsers { get; set; } = true;
        public string DefaultTargetPlatform { get; set; } = "Linux";
        public BrandingConfig Branding { get; set; } = new();
        public FirefoxSpecificConfig? FirefoxSpecific { get; set; }

        public static ToolConfiguration Load(string? configMode = null)
        {
            try
            {
                // Try to load specific configuration first
                if (!string.IsNullOrEmpty(configMode))
                {
                    var specificConfigPath = Path.Combine(AppContext.BaseDirectory, "Configurations", $"{configMode.ToLower()}-config.json");
                    if (File.Exists(specificConfigPath))
                    {
                        var specificJson = File.ReadAllText(specificConfigPath);
                        var specificConfig = JsonSerializer.Deserialize<ToolConfiguration>(specificJson);
                        if (specificConfig != null)
                            return specificConfig;
                    }
                }

                // Fall back to main config
                var configPath = Path.Combine(AppContext.BaseDirectory, "tool-config.json");
                if (File.Exists(configPath))
                {
                    var json = File.ReadAllText(configPath);
                    return JsonSerializer.Deserialize<ToolConfiguration>(json) ?? new ToolConfiguration();
                }
            }
            catch
            {
                // Fall back to default configuration
            }

            return new ToolConfiguration();
        }

        public static ToolConfiguration LoadFirefoxMode()
        {
            return Load("firefox");
        }

        public static ToolConfiguration LoadUniversalMode()
        {
            return Load("universal");
        }

        public void Save()
        {
            try
            {
                var configPath = Path.Combine(AppContext.BaseDirectory, "tool-config.json");
                var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(configPath, json);
            }
            catch
            {
                // Ignore save errors
            }
        }

        public bool IsUniversalMode => ToolMode.Equals("Universal", StringComparison.OrdinalIgnoreCase);
        public bool IsFirefoxMode => ToolMode.Equals("Firefox", StringComparison.OrdinalIgnoreCase);
        public bool IsChromeMode => ToolMode.Equals("Chrome", StringComparison.OrdinalIgnoreCase);
        public bool IsEdgeMode => ToolMode.Equals("Edge", StringComparison.OrdinalIgnoreCase);
    }

    public class BrandingConfig
    {
        public string PrimaryColor { get; set; } = "blue";
        public string AccentColor { get; set; } = "yellow";
        public string BrowserEmoji { get; set; } = "🌍";
        public string WelcomeTitle { get; set; } = "Browser Migration Tool";
        public string WelcomeSubtitle { get; set; } = "Cross-Platform CLI Edition";
        public string CompanyName { get; set; } = "Browser Migration Solutions";
        public string ProductTagline { get; set; } = "Professional Browser Migration";
        public string[] SupportedFeatures { get; set; } = { "Cross-Platform Migration", "Secure Transfer", "Profile Backup" };
    }

    public class FirefoxSpecificConfig
    {
        public string DefaultProfileName { get; set; } = "default-release";
        public string[] SupportedVersions { get; set; } = { "ESR", "Release", "Beta", "Nightly" };
        public string[] PreferredDataTypes { get; set; } = { "bookmarks", "passwords", "history", "extensions", "preferences" };
        public bool CrossPlatformOptimizations { get; set; } = true;
        public bool AutoDetectProfiles { get; set; } = true;
    }
}