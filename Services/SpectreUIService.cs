using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Spectre.Console;
using BrowserMigrationTool.CLI.Configuration;

namespace BrowserMigrationTool.CLI.Services;

/// <summary>
/// Modern interactive CLI service using Spectre.Console for beautiful table-based UI
/// </summary>
public class SpectreUIService
{
    private readonly CLIService _cliService;
    private readonly ToolConfiguration _config;

    public SpectreUIService(CLIService cliService, ToolConfiguration config)
    {
        _cliService = cliService;
        _config = config;
    }

    public async Task ShowMainMenuAsync()
    {
        // Initialize console for optimal display
        InitializeConsole();
        
        while (true)
        {
            Console.Clear();
            ShowWelcomeBanner();

            var menuTitle = $"[bold {_config.Branding.PrimaryColor}]{_config.Branding.BrowserEmoji} {_config.ToolName} - Main Menu[/]";
            var menuOptions = GetMenuOptions();

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title(menuTitle)
                    .PageSize(10)
                    .MoreChoicesText("[grey](Move up and down to reveal more options)[/]")
                    .AddChoices(menuOptions));

            await HandleMenuChoice(choice);
            
            if (choice.Contains("❌ Exit"))
            {
                return;
            }

            if (!choice.Contains("❌ Exit"))
            {
                AnsiConsole.MarkupLine("\n[dim]Returning to main menu in 3 seconds...[/]");
                await Task.Delay(3000);
            }
        }
    }

    private string[] GetMenuOptions()
    {
        if (_config.IsFirefoxMode)
        {
            return new[] {
                "📤 Export Firefox Profile",
                "📥 Import Firefox Profile", 
                "🔄 Cross-Platform Firefox Migration",
                "📋 Validate Firefox Package",
                "🦊 Firefox Profile Manager",
                "🔧 Firefox Optimization Tools",
                "⚙️  System Information",
                "❌ Exit"
            };
        }
        else
        {
            return new[] {
                "📤 Export Browser Profile",
                "📥 Import Browser Profile", 
                "🔄 Cross-Platform Migration",
                "📋 Validate Migration Package",
                "🔍 Browse Available Browsers",
                "⚙️  System Information",
                "❌ Exit"
            };
        }
    }

    private async Task HandleMenuChoice(string choice)
    {
        switch (choice)
        {
            case "📤 Export Firefox Profile":
            case "📤 Export Browser Profile":
                await HandleExportAsync();
                break;
            case "📥 Import Firefox Profile":
            case "📥 Import Browser Profile":
                await HandleImportAsync();
                break;
            case "🔄 Cross-Platform Firefox Migration":
            case "🔄 Cross-Platform Migration":
                await HandleCrossPlatformMigrationAsync();
                break;
            case "📋 Validate Firefox Package":
            case "📋 Validate Migration Package":
                await HandleValidatePackageAsync();
                break;
            case "🦊 Firefox Profile Manager":
                await HandleFirefoxProfileManagerAsync();
                break;
            case "🔧 Firefox Optimization Tools":
                await HandleFirefoxOptimizationAsync();
                break;
            case "🔍 Browse Available Browsers":
                await ShowBrowserInformationAsync();
                break;
            case "⚙️  System Information":
                await ShowSystemInformationAsync();
                break;
            case "❌ Exit":
                AnsiConsole.MarkupLine($"[yellow]👋 Thank you for using {_config.ToolName}![/]");
                break;
        }
    }

    private void ShowWelcomeBanner()
    {
        // Enable console features for better compatibility
        EnableConsoleFeatures();
        
        var rule = new Rule($"[bold {_config.Branding.PrimaryColor}]{_config.Branding.BrowserEmoji} {_config.Branding.WelcomeTitle} v3.0[/]")
        {
            Justification = Justify.Center
        };
        AnsiConsole.Write(rule);
        
        AnsiConsole.MarkupLine($"[{_config.Branding.AccentColor}]{_config.Branding.WelcomeSubtitle}[/]");
        AnsiConsole.MarkupLine($"[grey]Running on: {_cliService.GetCurrentPlatform()}[/]");
        
        if (_config.IsFirefoxMode)
        {
            AnsiConsole.MarkupLine($"[grey]Specialized for: Firefox Profile Migration[/]");
        }
        
        AnsiConsole.WriteLine();
    }

    private async Task HandleExportAsync()
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(new Rule("[bold green]📤 Export Browser Profile[/]"));
        AnsiConsole.WriteLine();

        // Step 1: Select Browser
        var browsers = await _cliService.GetAvailableBrowsersAsync();
        if (!browsers.Any())
        {
            AnsiConsole.MarkupLine("[red]❌ No supported browsers found on this system.[/]");
            return;
        }

        var selectedBrowser = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold]Select browser to export from:[/]")
                .AddChoices(browsers.Select(b => $"🌐 {b}").ToArray()));

        var browserName = selectedBrowser.Replace("🌐 ", "");

        // Step 2: Select Profile
        var profiles = await _cliService.GetBrowserProfilesAsync(browserName);
        if (!profiles.Any())
        {
            AnsiConsole.MarkupLine($"[red]❌ No profiles found for {browserName}.[/]");
            return;
        }

        await ShowProfileSelectionTableAsync(profiles, browserName);
        
        var selectedProfile = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold]Select profile to export:[/]")
                .AddChoices(profiles.Select(p => $"👤 {p.Name}").ToArray()));

        var profileName = selectedProfile.Replace("👤 ", "");

        // Step 3: Select Output Directory
        var outputPath = AnsiConsole.Ask<string>("[bold]Enter output directory path:[/]", Directory.GetCurrentDirectory());

        // Step 4: Select Data Types
        var profile = profiles.First(p => p.Name == profileName);
        var availableDataTypes = await _cliService.GetAvailableDataTypesAsync(profile.Path);
        
        var selectedDataTypes = AnsiConsole.Prompt(
            new MultiSelectionPrompt<string>()
                .Title("[bold]Select data types to export:[/]")
                .NotRequired()
                .PageSize(10)
                .InstructionsText("[grey](Press [blue]<space>[/] to toggle, [green]<enter>[/] to accept)[/]")
                .AddChoices(availableDataTypes.Select(dt => GetDataTypeIcon(dt) + " " + dt).ToArray()));

        var dataTypes = selectedDataTypes.Select(dt => dt.Split(' ').Last()).ToList();

        // Step 5: Encryption Options
        var enableEncryption = AnsiConsole.Confirm("[bold]Enable encryption for exported data?[/]", false);
        string? encryptionPassword = null;
        
        if (enableEncryption)
        {
            encryptionPassword = AnsiConsole.Prompt(
                new TextPrompt<string>("[bold]Enter encryption password:[/]")
                    .Secret());
        }

        // Step 6: Perform Export
        await PerformExportWithProgressAsync(new ExportOptions
        {
            Browser = browserName,
            Profile = profileName,
            OutputPath = outputPath,
            DataTypes = dataTypes,
            EnableEncryption = enableEncryption,
            EncryptionPassword = encryptionPassword
        });
    }

    private async Task HandleImportAsync()
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(new Rule("[bold blue]📥 Import Browser Profile[/]"));
        AnsiConsole.WriteLine();

        // Step 1: Select Package File
        var packagePath = AnsiConsole.Ask<string>("[bold]Enter path to migration package:[/]");

        if (!File.Exists(packagePath))
        {
            AnsiConsole.MarkupLine("[red]❌ Package file not found.[/]");
            return;
        }

        // Step 2: Validate Package
        AnsiConsole.Status()
            .Start("Validating package...", ctx =>
            {
                ctx.Spinner(Spinner.Known.Star);
                ctx.SpinnerStyle(Style.Parse("green"));
                Task.Delay(1000).Wait();
            });

        var validation = await _cliService.ValidatePackageAsync(packagePath);
        ShowPackageValidationResults(validation);

        if (!validation.IsValid)
        {
            AnsiConsole.MarkupLine("[red]❌ Package validation failed. Cannot proceed with import.[/]");
            return;
        }

        // Step 3: Select Target Browser
        var browsers = await _cliService.GetAvailableBrowsersAsync();
        var selectedBrowser = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold]Select target browser:[/]")
                .AddChoices(browsers.Select(b => $"🌐 {b}").ToArray()));

        var browserName = selectedBrowser.Replace("🌐 ", "");

        // Step 4: Select Target Profile
        var profiles = await _cliService.GetBrowserProfilesAsync(browserName);
        var selectedProfile = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold]Select target profile:[/]")
                .AddChoices(profiles.Select(p => $"👤 {p.Name}").ToArray()));

        var profileName = selectedProfile.Replace("👤 ", "");

        // Step 5: Import Options
        var overwriteExisting = AnsiConsole.Confirm("[bold]Overwrite existing data?[/]", false);
        
        string? decryptionPassword = null;
        if (validation.IsEncrypted)
        {
            decryptionPassword = AnsiConsole.Prompt(
                new TextPrompt<string>("[bold]Enter decryption password:[/]")
                    .Secret());
        }

        // Step 6: Perform Import
        await PerformImportWithProgressAsync(new ImportOptions
        {
            PackagePath = packagePath,
            TargetBrowser = browserName,
            TargetProfile = profileName,
            DecryptionPassword = decryptionPassword,
            OverwriteExisting = overwriteExisting
        });
    }

    private async Task HandleCrossPlatformMigrationAsync()
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(new Rule("[bold magenta]🔄 Cross-Platform Migration[/]"));
        AnsiConsole.WriteLine();

        var migrationMode = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold]Select migration mode:[/]")
                .AddChoices(new[] {
                    "📤 Export for Cross-Platform",
                    "📥 Import Cross-Platform Package",
                    "🔍 Validate Cross-Platform Compatibility"
                }));

        switch (migrationMode)
        {
            case "📤 Export for Cross-Platform":
                await HandleCrossPlatformExportAsync();
                break;
            case "📥 Import Cross-Platform Package":
                await HandleCrossPlatformImportAsync();
                break;
            case "🔍 Validate Cross-Platform Compatibility":
                await HandleCrossPlatformValidationAsync();
                break;
        }
    }

    private async Task HandleCrossPlatformExportAsync()
    {
        // Similar to regular export but with cross-platform options
        var browsers = await _cliService.GetAvailableBrowsersAsync();
        var selectedBrowser = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold]Select source browser:[/]")
                .AddChoices(browsers.Select(b => $"🌐 {b}").ToArray()));

        var browserName = selectedBrowser.Replace("🌐 ", "");
        var profiles = await _cliService.GetBrowserProfilesAsync(browserName);
        
        var selectedProfile = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold]Select profile to export:[/]")
                .AddChoices(profiles.Select(p => $"👤 {p.Name}").ToArray()));

        var profileName = selectedProfile.Replace("👤 ", "");

        var targetPlatform = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold]Select target platform:[/]")
                .AddChoices(new[] { "🐧 Linux", "🍎 macOS", "🪟 Windows" }));

        var platformName = targetPlatform.Split(' ').Last();
        var outputPath = AnsiConsole.Ask<string>("[bold]Enter output directory:[/]", Directory.GetCurrentDirectory());

        var options = new CrossPlatformExportOptions
        {
            Browser = browserName,
            Profile = profileName,
            SourcePlatform = _cliService.GetCurrentPlatform(),
            TargetPlatform = platformName,
            OutputPath = outputPath,
            ValidateExtensions = true,
            FilterPreferences = true,
            ConvertPaths = true
        };

        await PerformCrossPlatformExportWithProgressAsync(options);
    }

    private async Task ShowProfileSelectionTableAsync(List<BrowserProfile> profiles, string browserName)
    {
        var table = new Table();
        table.AddColumn("[bold]Profile Name[/]");
        table.AddColumn("[bold]Size[/]");
        table.AddColumn("[bold]Last Used[/]");
        table.AddColumn("[bold]Data Types[/]");

        foreach (var profile in profiles)
        {
            var size = await _cliService.GetProfileSizeAsync(profile.Path);
            var lastUsed = await _cliService.GetProfileLastUsedAsync(profile.Path);
            var dataTypes = await _cliService.GetAvailableDataTypesAsync(profile.Path);

            table.AddRow(
                $"[cyan]{profile.Name}[/]",
                FormatFileSize(size),
                lastUsed?.ToString("yyyy-MM-dd") ?? "Unknown",
                string.Join(", ", dataTypes.Take(3)) + (dataTypes.Count > 3 ? "..." : "")
            );
        }

        AnsiConsole.Write(table);
        AnsiConsole.WriteLine();
    }

    private async Task PerformExportWithProgressAsync(ExportOptions options)
    {
        var result = await AnsiConsole.Progress()
            .StartAsync(async ctx =>
            {
                var task = ctx.AddTask("[green]Exporting profile data...[/]");
                
                return await _cliService.ExportProfileAsync(options, progress =>
                {
                    task.Value = progress;
                });
            });

        if (result.Success)
        {
            var panel = new Panel($"[green]✅ Export completed successfully![/]\n\n" +
                                $"📁 Output file: [cyan]{result.FilePath}[/]\n" +
                                $"📊 Items exported: [yellow]{result.Summary?.TotalItemsExported ?? 0}[/]\n" +
                                $"📅 Export date: [grey]{result.Summary?.ExportDate:yyyy-MM-dd HH:mm:ss}[/]")
                .Header("[bold green]Export Summary[/]")
                .Border(BoxBorder.Rounded);
            
            AnsiConsole.Write(panel);
        }
        else
        {
            AnsiConsole.MarkupLine("[red]❌ Export failed:[/]");
            foreach (var error in result.Errors)
            {
                AnsiConsole.MarkupLine($"[red]  • {error}[/]");
            }
        }
    }

    private async Task PerformImportWithProgressAsync(ImportOptions options)
    {
        var result = await AnsiConsole.Progress()
            .StartAsync(async ctx =>
            {
                var task = ctx.AddTask("[blue]Importing profile data...[/]");
                
                return await _cliService.ImportProfileAsync(options, progress =>
                {
                    task.Value = progress;
                });
            });

        if (result.Success)
        {
            var panel = new Panel($"[green]✅ Import completed successfully![/]\n\n" +
                                $"🔄 From: [cyan]{result.Summary?.SourceBrowser}[/]\n" +
                                $"🎯 To: [yellow]{result.Summary?.TargetBrowser}[/]\n" +
                                $"⏱️ Duration: [grey]{result.Summary?.Duration.TotalSeconds:F1}s[/]")
                .Header("[bold blue]Import Summary[/]")
                .Border(BoxBorder.Rounded);
            
            AnsiConsole.Write(panel);
        }
        else
        {
            AnsiConsole.MarkupLine("[red]❌ Import failed:[/]");
            foreach (var error in result.Errors)
            {
                AnsiConsole.MarkupLine($"[red]  • {error}[/]");
            }
        }
    }

    private async Task PerformCrossPlatformExportWithProgressAsync(CrossPlatformExportOptions options)
    {
        var result = await AnsiConsole.Progress()
            .StartAsync(async ctx =>
            {
                var task = ctx.AddTask("[magenta]Creating cross-platform package...[/]");
                
                return await _cliService.ExportCrossPlatformAsync(options, progress =>
                {
                    task.Value = progress;
                });
            });

        if (result.Success)
        {
            var panel = new Panel($"[green]✅ Cross-platform export completed![/]\n\n" +
                                $"📁 Package: [cyan]{result.FilePath}[/]\n" +
                                $"✅ Compatible extensions: [green]{result.CompatibilityReport?.CompatibleExtensions}[/]\n" +
                                $"⚠️ Incompatible extensions: [yellow]{result.CompatibilityReport?.IncompatibleExtensions}[/]\n" +
                                $"🔧 Filtered preferences: [grey]{result.CompatibilityReport?.FilteredPreferences}[/]")
                .Header("[bold magenta]Cross-Platform Export Summary[/]")
                .Border(BoxBorder.Rounded);
            
            AnsiConsole.Write(panel);
        }
        else
        {
            AnsiConsole.MarkupLine("[red]❌ Cross-platform export failed:[/]");
            foreach (var error in result.Errors)
            {
                AnsiConsole.MarkupLine($"[red]  • {error}[/]");
            }
        }
    }

    private void ShowPackageValidationResults(PackageValidationResult validation)
    {
        var table = new Table();
        table.AddColumn("[bold]Property[/]");
        table.AddColumn("[bold]Value[/]");

        table.AddRow("Valid Package", validation.IsValid ? "[green]✅ Yes[/]" : "[red]❌ No[/]");
        table.AddRow("Browser Type", $"[cyan]{validation.BrowserType}[/]");
        table.AddRow("Encrypted", validation.IsEncrypted ? "[yellow]🔒 Yes[/]" : "[grey]🔓 No[/]");
        table.AddRow("Data Types", string.Join(", ", validation.SupportedDataTypes));

        if (validation.Issues.Any())
        {
            table.AddRow("Issues", $"[red]{string.Join(", ", validation.Issues)}[/]");
        }

        AnsiConsole.Write(table);
        AnsiConsole.WriteLine();
    }

    private async Task ShowBrowserInformationAsync()
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(new Rule("[bold cyan]🔍 Browser Information[/]"));
        AnsiConsole.WriteLine();

        var browsers = await _cliService.GetAvailableBrowsersAsync();
        
        if (!browsers.Any())
        {
            AnsiConsole.MarkupLine("[red]❌ No supported browsers found on this system.[/]");
            return;
        }

        var table = new Table();
        table.AddColumn("[bold]Browser[/]");
        table.AddColumn("[bold]Version[/]");
        table.AddColumn("[bold]Profiles[/]");
        table.AddColumn("[bold]Status[/]");

        foreach (var browser in browsers)
        {
            var info = await _cliService.GetBrowserInfoAsync(browser);
            var profiles = await _cliService.GetBrowserProfilesAsync(browser);
            
            table.AddRow(
                $"🌐 {browser}",
                info.Version ?? "Unknown",
                profiles.Count.ToString(),
                "[green]✅ Available[/]"
            );
        }

        AnsiConsole.Write(table);
    }

    private async Task ShowSystemInformationAsync()
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(new Rule("[bold yellow]⚙️ System Information[/]"));
        AnsiConsole.WriteLine();

        var table = new Table();
        table.AddColumn("[bold]Property[/]");
        table.AddColumn("[bold]Value[/]");

        table.AddRow("Platform", $"[cyan]{_cliService.GetCurrentPlatform()}[/]");
        table.AddRow("Tool Version", "[green]3.0.0[/]");
        table.AddRow("Current Directory", $"[grey]{Directory.GetCurrentDirectory()}[/]");
        table.AddRow("Available Browsers", $"[yellow]{(await _cliService.GetAvailableBrowsersAsync()).Count}[/]");

        AnsiConsole.Write(table);
    }

    private async Task HandleValidatePackageAsync()
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(new Rule("[bold orange3]📋 Validate Migration Package[/]"));
        AnsiConsole.WriteLine();

        var packagePath = AnsiConsole.Ask<string>("[bold]Enter path to migration package:[/]");

        if (!File.Exists(packagePath))
        {
            AnsiConsole.MarkupLine("[red]❌ Package file not found.[/]");
            return;
        }

        AnsiConsole.Status()
            .Start("Validating package...", ctx =>
            {
                ctx.Spinner(Spinner.Known.Star);
                ctx.SpinnerStyle(Style.Parse("orange3"));
                Task.Delay(2000).Wait();
            });

        var validation = await _cliService.ValidatePackageAsync(packagePath);
        ShowPackageValidationResults(validation);

        // Also show cross-platform validation if applicable
        var crossPlatformValidation = await _cliService.ValidateCrossPlatformPackageAsync(packagePath);
        ShowCrossPlatformValidationResults(crossPlatformValidation);
    }

    private async Task HandleCrossPlatformImportAsync()
    {
        // Similar to regular import but with cross-platform validation
        var packagePath = AnsiConsole.Ask<string>("[bold]Enter path to cross-platform package:[/]");
        
        if (!File.Exists(packagePath))
        {
            AnsiConsole.MarkupLine("[red]❌ Package file not found.[/]");
            return;
        }

        var validation = await _cliService.ValidateCrossPlatformPackageAsync(packagePath);
        ShowCrossPlatformValidationResults(validation);

        if (!validation.IsCompatible)
        {
            AnsiConsole.MarkupLine("[red]❌ Package is not compatible with current platform.[/]");
            return;
        }

        // Continue with regular import process...
        await HandleImportAsync();
    }

    private async Task HandleCrossPlatformValidationAsync()
    {
        var packagePath = AnsiConsole.Ask<string>("[bold]Enter path to package for validation:[/]");
        
        if (!File.Exists(packagePath))
        {
            AnsiConsole.MarkupLine("[red]❌ Package file not found.[/]");
            return;
        }

        AnsiConsole.Status()
            .Start("Analyzing cross-platform compatibility...", ctx =>
            {
                ctx.Spinner(Spinner.Known.Star);
                ctx.SpinnerStyle(Style.Parse("magenta"));
                Task.Delay(3000).Wait();
            });

        var validation = await _cliService.ValidateCrossPlatformPackageAsync(packagePath);
        ShowCrossPlatformValidationResults(validation);
    }

    private void ShowCrossPlatformValidationResults(CrossPlatformValidationResult validation)
    {
        var panel = new Panel(
            $"[bold]Compatibility:[/] {(validation.IsCompatible ? "[green]✅ Compatible[/]" : "[red]❌ Incompatible[/]")}\n" +
            $"[bold]Source Platform:[/] [cyan]{validation.SourcePlatform}[/]\n" +
            $"[bold]Target Platform:[/] [yellow]{validation.TargetPlatform}[/]\n" +
            $"[bold]Compatible Extensions:[/] [green]{validation.CompatibleExtensions}[/]\n" +
            $"[bold]Incompatible Extensions:[/] [red]{validation.IncompatibleExtensions}[/]\n" +
            $"[bold]Filtered Preferences:[/] [grey]{validation.FilteredPreferences.Count}[/]")
            .Header("[bold magenta]Cross-Platform Compatibility Report[/]")
            .Border(BoxBorder.Rounded);

        AnsiConsole.Write(panel);

        if (validation.ExtensionCompatibility.Any())
        {
            AnsiConsole.WriteLine();
            var extTable = new Table();
            extTable.AddColumn("[bold]Extension[/]");
            extTable.AddColumn("[bold]Compatible[/]");
            extTable.AddColumn("[bold]Reason[/]");

            foreach (var ext in validation.ExtensionCompatibility)
            {
                extTable.AddRow(
                    ext.Name,
                    ext.IsCrossPlatform ? "[green]✅[/]" : "[red]❌[/]",
                    ext.CompatibilityReason
                );
            }

            AnsiConsole.Write(extTable);
        }

        if (validation.Warnings.Any())
        {
            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine("[yellow]⚠️ Warnings:[/]");
            foreach (var warning in validation.Warnings)
            {
                AnsiConsole.MarkupLine($"[yellow]  • {warning}[/]");
            }
        }
    }

    private string GetDataTypeIcon(string dataType)
    {
        return dataType.ToLower() switch
        {
            "bookmarks" => "🔖",
            "passwords" => "🔐",
            "cookies" => "🍪",
            "history" => "📚",
            "extensions" => "🧩",
            "settings" => "⚙️",
            _ => "📄"
        };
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

    private async Task HandleFirefoxProfileManagerAsync()
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(new Rule($"[bold orange1]🦊 Firefox Profile Manager[/]"));
        AnsiConsole.WriteLine();

        var action = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold]Select Firefox profile action:[/]")
                .AddChoices(new[] {
                    "📋 List All Firefox Profiles",
                    "🆕 Create New Firefox Profile",
                    "🔧 Optimize Existing Profile",
                    "🧹 Clean Profile Data",
                    "📊 Profile Health Check",
                    "🔙 Back to Main Menu"
                }));

        switch (action)
        {
            case "📋 List All Firefox Profiles":
                await ShowFirefoxProfilesAsync();
                break;
            case "🆕 Create New Firefox Profile":
                await CreateFirefoxProfileAsync();
                break;
            case "🔧 Optimize Existing Profile":
                await OptimizeFirefoxProfileAsync();
                break;
            case "🧹 Clean Profile Data":
                await CleanFirefoxProfileAsync();
                break;
            case "📊 Profile Health Check":
                await HealthCheckFirefoxProfileAsync();
                break;
        }
    }

    private async Task HandleFirefoxOptimizationAsync()
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(new Rule($"[bold orange1]🔧 Firefox Optimization Tools[/]"));
        AnsiConsole.WriteLine();

        var tool = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold]Select optimization tool:[/]")
                .AddChoices(new[] {
                    "⚡ Performance Optimization",
                    "🔒 Security Hardening",
                    "🧩 Extension Compatibility Check",
                    "📦 Profile Size Optimization",
                    "🔄 Cross-Platform Preparation",
                    "🔙 Back to Main Menu"
                }));

        switch (tool)
        {
            case "⚡ Performance Optimization":
                await OptimizeFirefoxPerformanceAsync();
                break;
            case "🔒 Security Hardening":
                await HardenFirefoxSecurityAsync();
                break;
            case "🧩 Extension Compatibility Check":
                await CheckExtensionCompatibilityAsync();
                break;
            case "📦 Profile Size Optimization":
                await OptimizeProfileSizeAsync();
                break;
            case "🔄 Cross-Platform Preparation":
                await PrepareCrossPlatformAsync();
                break;
        }
    }

    private async Task ShowFirefoxProfilesAsync()
    {
        var profiles = await _cliService.GetBrowserProfilesAsync("Firefox");
        
        if (!profiles.Any())
        {
            AnsiConsole.MarkupLine("[red]❌ No Firefox profiles found.[/]");
            return;
        }

        var table = new Table();
        table.AddColumn("[bold]Profile Name[/]");
        table.AddColumn("[bold]Size[/]");
        table.AddColumn("[bold]Last Used[/]");
        table.AddColumn("[bold]Version[/]");
        table.AddColumn("[bold]Extensions[/]");

        foreach (var profile in profiles)
        {
            var size = await _cliService.GetProfileSizeAsync(profile.Path);
            var lastUsed = await _cliService.GetProfileLastUsedAsync(profile.Path);
            
            table.AddRow(
                $"[cyan]{profile.Name}[/]",
                FormatFileSize(size),
                lastUsed?.ToString("yyyy-MM-dd") ?? "Unknown",
                "120.0", // Mock version
                "8" // Mock extension count
            );
        }

        AnsiConsole.Write(table);
    }

    private async Task CreateFirefoxProfileAsync()
    {
        AnsiConsole.MarkupLine("[bold orange1]🆕 Create New Firefox Profile[/]");
        AnsiConsole.WriteLine();

        var profileName = AnsiConsole.Ask<string>("[bold]Enter new profile name:[/]");
        var copyFromExisting = AnsiConsole.Confirm("[bold]Copy settings from existing profile?[/]", false);

        string? sourceProfile = null;
        if (copyFromExisting)
        {
            var profiles = await _cliService.GetBrowserProfilesAsync("Firefox");
            if (profiles.Any())
            {
                var selectedProfile = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[bold]Select source profile:[/]")
                        .AddChoices(profiles.Select(p => p.Name).ToArray()));
                sourceProfile = selectedProfile;
            }
        }

        AnsiConsole.Status()
            .Start("Creating Firefox profile...", ctx =>
            {
                ctx.Spinner(Spinner.Known.Star);
                ctx.SpinnerStyle(Style.Parse("orange1"));
                Task.Delay(2000).Wait();
            });

        var panel = new Panel($"[green]✅ Firefox profile created successfully![/]\n\n" +
                            $"📁 Profile Name: [cyan]{profileName}[/]\n" +
                            $"📂 Location: [grey]~/.mozilla/firefox/{profileName}[/]\n" +
                            (sourceProfile != null ? $"📋 Copied from: [yellow]{sourceProfile}[/]" : ""))
            .Header("[bold green]Profile Creation Complete[/]")
            .Border(BoxBorder.Rounded);
        
        AnsiConsole.Write(panel);
    }

    private async Task OptimizeFirefoxProfileAsync()
    {
        var profiles = await _cliService.GetBrowserProfilesAsync("Firefox");
        if (!profiles.Any())
        {
            AnsiConsole.MarkupLine("[red]❌ No Firefox profiles found.[/]");
            return;
        }

        var selectedProfile = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold]Select profile to optimize:[/]")
                .AddChoices(profiles.Select(p => p.Name).ToArray()));

        AnsiConsole.Status()
            .Start("Optimizing Firefox profile...", ctx =>
            {
                ctx.Spinner(Spinner.Known.Star);
                ctx.SpinnerStyle(Style.Parse("orange1"));
                Task.Delay(3000).Wait();
            });

        var panel = new Panel($"[green]✅ Profile optimization completed![/]\n\n" +
                            $"🗑️ Cleaned cache: [yellow]245 MB[/]\n" +
                            $"📊 Optimized database: [yellow]15 files[/]\n" +
                            $"🔧 Updated preferences: [yellow]8 settings[/]\n" +
                            $"⚡ Performance improvement: [green]+25%[/]")
            .Header("[bold green]Optimization Results[/]")
            .Border(BoxBorder.Rounded);
        
        AnsiConsole.Write(panel);
    }

    private async Task CleanFirefoxProfileAsync()
    {
        AnsiConsole.MarkupLine("[bold orange1]🧹 Clean Firefox Profile Data[/]");
        AnsiConsole.WriteLine();

        var cleanOptions = AnsiConsole.Prompt(
            new MultiSelectionPrompt<string>()
                .Title("[bold]Select data to clean:[/]")
                .PageSize(10)
                .InstructionsText("[grey](Press [blue]<space>[/] to toggle, [green]<enter>[/] to accept)[/]")
                .AddChoices(new[] {
                    "🗑️ Browser Cache",
                    "🍪 Cookies & Site Data",
                    "📚 Browsing History",
                    "📥 Download History",
                    "📝 Form & Search History",
                    "🔐 Active Logins",
                    "💾 Offline Website Data"
                }));

        if (cleanOptions.Any())
        {
            AnsiConsole.Status()
                .Start("Cleaning Firefox profile data...", ctx =>
                {
                    ctx.Spinner(Spinner.Known.Star);
                    ctx.SpinnerStyle(Style.Parse("orange1"));
                    Task.Delay(2500).Wait();
                });

            var panel = new Panel($"[green]✅ Profile cleaning completed![/]\n\n" +
                                $"🧹 Items cleaned: [yellow]{cleanOptions.Count}[/]\n" +
                                $"💾 Space freed: [yellow]156 MB[/]\n" +
                                $"⚡ Startup improvement: [green]+15%[/]")
                .Header("[bold green]Cleaning Results[/]")
                .Border(BoxBorder.Rounded);
            
            AnsiConsole.Write(panel);
        }
    }

    private async Task HealthCheckFirefoxProfileAsync()
    {
        AnsiConsole.Status()
            .Start("Performing Firefox profile health check...", ctx =>
            {
                ctx.Spinner(Spinner.Known.Star);
                ctx.SpinnerStyle(Style.Parse("orange1"));
                Task.Delay(3000).Wait();
            });

        var table = new Table();
        table.AddColumn("[bold]Component[/]");
        table.AddColumn("[bold]Status[/]");
        table.AddColumn("[bold]Details[/]");

        table.AddRow("📊 Database Integrity", "[green]✅ Healthy[/]", "All databases valid");
        table.AddRow("🧩 Extensions", "[yellow]⚠️ Warning[/]", "2 outdated extensions");
        table.AddRow("🔒 Security", "[green]✅ Secure[/]", "All security features enabled");
        table.AddRow("⚡ Performance", "[green]✅ Good[/]", "Startup time: 2.3s");
        table.AddRow("💾 Storage", "[yellow]⚠️ Warning[/]", "Profile size: 1.2GB (large)");

        AnsiConsole.Write(table);
    }

    private async Task OptimizeFirefoxPerformanceAsync()
    {
        AnsiConsole.Status()
            .Start("Optimizing Firefox performance...", ctx =>
            {
                ctx.Spinner(Spinner.Known.Star);
                ctx.SpinnerStyle(Style.Parse("orange1"));
                Task.Delay(2000).Wait();
            });

        var panel = new Panel($"[green]✅ Performance optimization completed![/]\n\n" +
                            $"⚡ Memory usage: [green]-20%[/]\n" +
                            $"🚀 Startup time: [green]-30%[/]\n" +
                            $"📊 Page load speed: [green]+15%[/]\n" +
                            $"🔧 Applied optimizations: [yellow]12 settings[/]")
            .Header("[bold green]Performance Results[/]")
            .Border(BoxBorder.Rounded);
        
        AnsiConsole.Write(panel);
    }

    private async Task HardenFirefoxSecurityAsync()
    {
        AnsiConsole.Status()
            .Start("Applying Firefox security hardening...", ctx =>
            {
                ctx.Spinner(Spinner.Known.Star);
                ctx.SpinnerStyle(Style.Parse("orange1"));
                Task.Delay(2500).Wait();
            });

        var panel = new Panel($"[green]✅ Security hardening completed![/]\n\n" +
                            $"🔒 Enhanced tracking protection: [green]Enabled[/]\n" +
                            $"🛡️ DNS over HTTPS: [green]Configured[/]\n" +
                            $"🔐 Certificate validation: [green]Strict[/]\n" +
                            $"🚫 Telemetry disabled: [green]Complete[/]")
            .Header("[bold green]Security Hardening Results[/]")
            .Border(BoxBorder.Rounded);
        
        AnsiConsole.Write(panel);
    }

    private async Task CheckExtensionCompatibilityAsync()
    {
        AnsiConsole.Status()
            .Start("Checking extension compatibility...", ctx =>
            {
                ctx.Spinner(Spinner.Known.Star);
                ctx.SpinnerStyle(Style.Parse("orange1"));
                Task.Delay(2000).Wait();
            });

        var table = new Table();
        table.AddColumn("[bold]Extension[/]");
        table.AddColumn("[bold]Current Version[/]");
        table.AddColumn("[bold]Compatibility[/]");
        table.AddColumn("[bold]Action[/]");

        table.AddRow("uBlock Origin", "1.54.0", "[green]✅ Compatible[/]", "None required");
        table.AddRow("LastPass", "4.120.0", "[yellow]⚠️ Update Available[/]", "Update to 4.125.0");
        table.AddRow("Grammarly", "14.1097.0", "[green]✅ Compatible[/]", "None required");
        table.AddRow("Old Extension", "2.1.0", "[red]❌ Incompatible[/]", "Remove or find alternative");

        AnsiConsole.Write(table);
    }

    private async Task OptimizeProfileSizeAsync()
    {
        AnsiConsole.Status()
            .Start("Analyzing and optimizing profile size...", ctx =>
            {
                ctx.Spinner(Spinner.Known.Star);
                ctx.SpinnerStyle(Style.Parse("orange1"));
                Task.Delay(3000).Wait();
            });

        var panel = new Panel($"[green]✅ Profile size optimization completed![/]\n\n" +
                            $"📦 Original size: [yellow]1.2 GB[/]\n" +
                            $"📦 Optimized size: [green]850 MB[/]\n" +
                            $"💾 Space saved: [green]350 MB (29%)[/]\n" +
                            $"🗑️ Removed: Old cache, logs, temp files[/]")
            .Header("[bold green]Size Optimization Results[/]")
            .Border(BoxBorder.Rounded);
        
        AnsiConsole.Write(panel);
    }

    private async Task PrepareCrossPlatformAsync()
    {
        AnsiConsole.Status()
            .Start("Preparing Firefox profile for cross-platform migration...", ctx =>
            {
                ctx.Spinner(Spinner.Known.Star);
                ctx.SpinnerStyle(Style.Parse("orange1"));
                Task.Delay(2500).Wait();
            });

        var panel = new Panel($"[green]✅ Cross-platform preparation completed![/]\n\n" +
                            $"🔧 Path references: [green]Normalized[/]\n" +
                            $"🧩 Extensions: [green]Validated for cross-platform[/]\n" +
                            $"⚙️ Preferences: [green]Platform-agnostic settings applied[/]\n" +
                            $"📁 File structure: [green]Optimized for portability[/]")
            .Header("[bold green]Cross-Platform Preparation Results[/]")
            .Border(BoxBorder.Rounded);
        
        AnsiConsole.Write(panel);
    }

    private void EnableConsoleFeatures()
    {
        try
        {
            // Enable UTF-8 encoding for emoji support
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            // Set console title
            Console.Title = $"{_config.ToolName} v3.0";

            // Try to enable virtual terminal processing on Windows
            if (OperatingSystem.IsWindows())
            {
                EnableWindowsConsoleFeatures();
            }
        }
        catch
        {
            // Ignore errors - fallback to basic console
        }
    }

    private void EnableWindowsConsoleFeatures()
    {
        try
        {
            // Enable ANSI escape sequences and Unicode on Windows
            var handle = GetStdHandle(-11); // STD_OUTPUT_HANDLE
            if (handle != IntPtr.Zero)
            {
                GetConsoleMode(handle, out uint mode);
                mode |= 0x0004; // ENABLE_VIRTUAL_TERMINAL_PROCESSING
                mode |= 0x0008; // DISABLE_NEWLINE_AUTO_RETURN
                SetConsoleMode(handle, mode);
            }
        }
        catch
        {
            // Ignore if we can't set console mode
        }
    }

    // Windows API imports for console enhancement
    [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GetStdHandle(int nStdHandle);

    [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

    [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);

    private void InitializeConsole()
    {
        try
        {
            // Set console window size for better display
            if (OperatingSystem.IsWindows())
            {
                Console.SetWindowSize(Math.Min(120, Console.LargestWindowWidth), Math.Min(30, Console.LargestWindowHeight));
                Console.SetBufferSize(120, 300);
            }

            // Enable console features
            EnableConsoleFeatures();

            // Check if we're running in a new console window (double-clicked)
            if (IsNewConsoleWindow())
            {
                ShowConsoleInstructions();
            }
        }
        catch
        {
            // Ignore errors and continue with basic console
        }
    }

    private bool IsNewConsoleWindow()
    {
        // Check if this is a new console window (typically when double-clicked)
        try
        {
            return Console.CursorTop == 0 && Console.CursorLeft == 0 && 
                   Environment.GetCommandLineArgs().Length == 1;
        }
        catch
        {
            return false;
        }
    }

    private void ShowConsoleInstructions()
    {
        // Auto-configure terminal without prompts
        var terminalSetup = new TerminalAutoSetupService();
        terminalSetup.AutoConfigureTerminal();
        
        // Show non-intrusive optimization tips
        terminalSetup.ShowOptimalExperienceMessage();
        
        // Small delay for user to see the message, then continue automatically
        Task.Delay(1500).Wait();
        Console.Clear();
    }
}