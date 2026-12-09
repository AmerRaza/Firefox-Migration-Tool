using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BrowserMigrationTool.CLI.Configuration;
using BrowserMigrationTool.CLI.Services;
using Spectre.Console;

namespace BrowserMigrationTool.CLI.Services
{
    public class InteractiveWizardService
    {
        private readonly ToolConfiguration _config;
        private readonly CLIService _cliService;
        private readonly LicenseManager _licenseManager;

        public InteractiveWizardService(ToolConfiguration config)
        {
            _config = config;
            _cliService = new CLIService();
            _licenseManager = new LicenseManager();
        }

        public async Task RunMainWizardAsync()
        {
            // Show splash screen and licensing
            await ShowSplashScreen();
            
            // Show license agreement
            if (!await ShowLicenseAgreement())
            {
                AnsiConsole.MarkupLine("[red]License not accepted. Exiting...[/]");
                return;
            }

            // Show welcome banner
            ShowWelcomeBanner();

            if (_config.IsUniversalMode)
            {
                await RunUniversalModeWizard();
            }
            else
            {
                await RunBrowserSpecificWizard();
            }
        }

        private async Task ShowSplashScreen()
        {
            AnsiConsole.Clear();
            
            // Animated loading
            await AnsiConsole.Status()
                .StartAsync("Loading Firefox Migration Tool...", async ctx =>
                {
                    ctx.Spinner(Spinner.Known.Star);
                    ctx.SpinnerStyle(Style.Parse("green"));
                    
                    await Task.Delay(1500);
                    ctx.Status("Initializing components...");
                    await Task.Delay(1000);
                    ctx.Status("Ready!");
                    await Task.Delay(500);
                });

            AnsiConsole.Clear();

            // Show impressive title
            var title = new FigletText("Firefox Migration Tool")
                .Centered()
                .Color(Color.Orange1);

            AnsiConsole.Write(title);

            // Show version and info
            var infoPanel = new Panel(new Markup(
                "[bold orange1]🦊 Firefox Migration Tool v3.0.0[/]\n" +
                "[dim]Cross-Platform Firefox Profile Migration Specialist[/]\n\n" +
                $"[green]Platform:[/] {GetCurrentPlatform()}\n" +
                $"[green]Runtime:[/] .NET 9.0\n" +
                $"[green]Build:[/] Release\n\n" +
                "[yellow]© 2024 Firefox Migration Tool Team[/]\n" +
                "[dim]Built with ❤️ for the Firefox community[/]"))
            {
                Header = new PanelHeader("🌟 Welcome"),
                Border = BoxBorder.Double,
                BorderStyle = new Style(Color.Orange1),
                Padding = new Padding(2, 1)
            };

            AnsiConsole.Write(infoPanel);
            AnsiConsole.WriteLine();
            
            AnsiConsole.MarkupLine("[dim]Press any key to continue...[/]");
            Console.ReadKey(true);
        }

        private async Task<bool> ShowLicenseAgreement()
        {
            AnsiConsole.Clear();
            
            var licensePanel = new Panel(new Markup(
                "[bold yellow]📜 SOFTWARE LICENSE AGREEMENT[/]\n\n" +
                "[white]Firefox Migration Tool v3.0.0[/]\n\n" +
                "[green]COMMUNITY EDITION - FREE LICENSE[/]\n\n" +
                "[white]This software is provided free of charge for personal and educational use.[/]\n\n" +
                "[yellow]TERMS:[/]\n" +
                "• ✅ Free for personal use\n" +
                "• ✅ Cross-platform Firefox migration\n" +
                "• ✅ 1 free migration included\n" +
                "• ✅ No warranty provided\n" +
                "• ⚠️  Use at your own risk\n" +
                "• 💰 Premium features available for purchase\n\n" +
                "[red]DISCLAIMER:[/]\n" +
                "[dim]This software is provided 'as is' without warranty of any kind.\n" +
                "Always backup your Firefox profile before migration.\n" +
                "The authors are not responsible for data loss.[/]\n\n" +
                "[green]By using this software, you agree to these terms.[/]"))
            {
                Header = new PanelHeader("📋 License Agreement"),
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Yellow),
                Padding = new Padding(1)
            };

            AnsiConsole.Write(licensePanel);
            AnsiConsole.WriteLine();

            return AnsiConsole.Confirm("[green]Do you accept the license agreement?[/]");
        }

        private void ShowWelcomeBanner()
        {
            AnsiConsole.Clear();

            var welcomePanel = new Panel(new Markup(
                $"[bold orange1]🦊 {_config.ToolName}[/]\n" +
                $"[dim]{_config.Branding.WelcomeSubtitle}[/]\n\n" +
                $"[green]License:[/] Community Edition (1 free migration)\n" +
                $"[green]Platform:[/] {GetCurrentPlatform()}\n" +
                $"[green]Version:[/] 3.0.0\n\n" +
                GetModeSpecificWelcomeMessage()))
            {
                Header = new PanelHeader("🚀 Ready to Migrate"),
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Orange1),
                Padding = new Padding(1)
            };

            AnsiConsole.Write(welcomePanel);
            AnsiConsole.WriteLine();
        }

        private string GetModeSpecificWelcomeMessage()
        {
            return _config.ToolMode switch
            {
                "Firefox" => "[orange1]🦊 Firefox Migration Specialist[/]\n[dim]Optimized for Firefox cross-platform migration[/]",
                "Chrome" => "[green]🟢 Chrome Migration Specialist[/]\n[dim]Optimized for Chrome/Chromium migration[/]",
                "Edge" => "[blue]🔷 Edge Migration Specialist[/]\n[dim]Optimized for Microsoft Edge migration[/]",
                _ => "[yellow]🌍 Universal Browser Migration[/]\n[dim]Support for all major browsers[/]"
            };
        }

        private async Task RunUniversalModeWizard()
        {
            var mainChoice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]What would you like to do?[/]")
                    .AddChoices(
                        "🔍 Choose Browser & Migrate",
                        "📦 Import Package",
                        "📋 List Available Browsers",
                        "🔧 Configure Tool",
                        "❓ Help & Documentation",
                        "🚪 Exit"));

            switch (mainChoice)
            {
                case "🔍 Choose Browser & Migrate":
                    await RunBrowserSelectionWizard();
                    break;
                case "📦 Import Package":
                    await RunDirectImportWizard();
                    break;
                case "📋 List Available Browsers":
                    await ShowBrowserList();
                    break;
                case "🔧 Configure Tool":
                    await RunConfigurationWizard();
                    break;
                case "❓ Help & Documentation":
                    ShowHelpInformation();
                    break;
                case "🚪 Exit":
                    AnsiConsole.MarkupLine("[yellow]Goodbye! 👋[/]");
                    return;
            }

            // Ask if user wants to continue
            if (AnsiConsole.Confirm("\n[blue]Would you like to perform another operation?[/]"))
            {
                await RunMainWizardAsync();
            }
        }

        private async Task RunBrowserSpecificWizard()
        {
            var browserName = _config.PrimaryBrowser;
            var browserEmoji = GetBrowserEmoji(browserName);

            while (true)
            {
                ShowMainMenu(browserName, browserEmoji);

                var choice = AnsiConsole.Ask<string>("[green]Enter your choice (1-5):[/] ");

                switch (choice.Trim())
                {
                    case "1":
                        await RunExportWizard(browserName);
                        break;
                    case "2":
                        await RunImportWizard(browserName);
                        break;
                    case "3":
                        await ShowBrowserProfiles(browserName);
                        AnsiConsole.MarkupLine("\n[dim]Press any key to continue...[/]");
                        Console.ReadKey();
                        break;
                    case "4":
                        ShowBrowserSpecificHelp(browserName);
                        AnsiConsole.MarkupLine("\n[dim]Press any key to continue...[/]");
                        Console.ReadKey();
                        break;
                    case "5":
                        if (AnsiConsole.Confirm("[yellow]Are you sure you want to exit?[/]"))
                        {
                            ShowExitMessage();
                            return;
                        }
                        break;
                    default:
                        AnsiConsole.MarkupLine("[red]Invalid choice! Please enter 1, 2, 3, 4, or 5.[/]");
                        AnsiConsole.MarkupLine("[dim]Press any key to continue...[/]");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void ShowMainMenu(string browserName, string browserEmoji)
        {
            AnsiConsole.Clear();
            
            // Show current status
            var statusPanel = new Panel(new Markup(
                $"[bold orange1]🦊 {browserName} Migration Wizard[/]\n" +
                $"[dim]Cross-Platform Profile Migration Specialist[/]\n\n" +
                $"[green]Status:[/] Ready for migration\n" +
                $"[green]License:[/] Community Edition\n" +
                $"[green]Migrations Remaining:[/] 1 free migration"))
            {
                Header = new PanelHeader("🎯 Current Session"),
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Blue),
                Padding = new Padding(1)
            };

            AnsiConsole.Write(statusPanel);
            AnsiConsole.WriteLine();

            // Show menu options
            var menuTable = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Orange1)
                .AddColumn(new TableColumn("[bold]Option[/]").Centered())
                .AddColumn(new TableColumn("[bold]Description[/]").LeftAligned())
                .AddColumn(new TableColumn("[bold]Action[/]").LeftAligned());

            menuTable.AddRow("[green]1[/]", $"📤 Export {browserName} Profile", "Create migration package");
            menuTable.AddRow("[blue]2[/]", $"📥 Import to {browserName}", "Import migration package");
            menuTable.AddRow("[yellow]3[/]", $"📋 List {browserName} Profiles", "View available profiles");
            menuTable.AddRow("[cyan]4[/]", "💡 Help & Documentation", "Get help and guidance");
            menuTable.AddRow("[red]5[/]", "🚪 Exit Application", "Close the migration tool");

            var menuPanel = new Panel(menuTable)
            {
                Header = new PanelHeader($"🦊 {browserName} Migration Options"),
                Border = BoxBorder.Double,
                BorderStyle = new Style(Color.Orange1),
                Padding = new Padding(1)
            };

            AnsiConsole.Write(menuPanel);
            AnsiConsole.WriteLine();
        }

        private void ShowExitMessage()
        {
            AnsiConsole.Clear();
            
            var exitPanel = new Panel(new Markup(
                "[bold yellow]🦊 Thank you for using Firefox Migration Tool![/]\n\n" +
                "[green]Migration Summary:[/]\n" +
                "• Tool ready for Firefox cross-platform migration\n" +
                "• Community edition with 1 free migration\n" +
                "• Supports Windows, Linux, and macOS\n\n" +
                "[blue]Need more migrations?[/]\n" +
                "• Visit our website for premium packages\n" +
                "• Get unlimited migrations and priority support\n\n" +
                "[yellow]Happy migrating! 🚀[/]\n" +
                "[dim]Built with ❤️ for the Firefox community[/]"))
            {
                Header = new PanelHeader("👋 Goodbye"),
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Yellow),
                Padding = new Padding(1)
            };

            AnsiConsole.Write(exitPanel);
            AnsiConsole.WriteLine();
            
            AnsiConsole.MarkupLine("[dim]Press any key to exit...[/]");
            Console.ReadKey();
        }

        private async Task RunBrowserSelectionWizard()
        {
            AnsiConsole.MarkupLine("[bold blue]🔍 Browser Selection Wizard[/]");
            AnsiConsole.WriteLine();

            // Get available browsers
            var availableBrowsers = await _cliService.GetAvailableBrowsersAsync();
            
            if (availableBrowsers.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]❌ No browsers found on this system![/]");
                return;
            }

            // Show browser selection with emojis and details
            var browserChoices = availableBrowsers.Select(browser => 
                $"{GetBrowserEmoji(browser)} {browser}").ToList();

            var selectedBrowser = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]Select a browser:[/]")
                    .AddChoices(browserChoices));

            var browserName = selectedBrowser.Split(' ')[1]; // Extract browser name

            // Now run browser-specific operations
            await RunBrowserOperationWizard(browserName);
        }

        private async Task RunBrowserOperationWizard(string browserName)
        {
            var browserEmoji = GetBrowserEmoji(browserName);
            
            var operation = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title($"[green]What would you like to do with {browserEmoji} {browserName}?[/]")
                    .AddChoices(
                        "📤 Export Profile",
                        "📥 Import Profile", 
                        "🌍 Cross-Platform Migration",
                        "📋 List Profiles"));

            switch (operation)
            {
                case "📤 Export Profile":
                    await RunExportWizard(browserName);
                    break;
                case "📥 Import Profile":
                    await RunImportWizard(browserName);
                    break;
                case "🌍 Cross-Platform Migration":
                    await RunCrossPlatformWizard(browserName);
                    break;
                case "📋 List Profiles":
                    await ShowBrowserProfiles(browserName);
                    break;
            }
        }

        private async Task RunExportWizard(string browserName)
        {
            var browserEmoji = GetBrowserEmoji(browserName);
            
            AnsiConsole.Clear();
            
            var exportHeader = new Panel(new Markup(
                $"[bold green]📤 🦊 {browserName} Export Wizard[/]\n" +
                "[dim]Create a migration package for cross-platform transfer[/]\n\n" +
                "[yellow]Steps:[/] Profile Selection → Target Platform → Output Location → Confirmation"))
            {
                Header = new PanelHeader("🚀 Step 1: Export Setup"),
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Green),
                Padding = new Padding(1)
            };

            AnsiConsole.Write(exportHeader);
            AnsiConsole.WriteLine();

            // Get profiles
            var profiles = await _cliService.GetBrowserProfilesAsync(browserName);
            if (profiles.Count == 0)
            {
                ShowNoProfilesFoundMessage(browserName);
                AnsiConsole.MarkupLine("\n[dim]Press any key to return to main menu...[/]");
                Console.ReadKey();
                return;
            }

            // Step 1: Select profile with numbered menu
            AnsiConsole.MarkupLine("[bold blue]📋 Step 1: Select Firefox Profile[/]");
            AnsiConsole.WriteLine();

            var profileTable = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Blue)
                .AddColumn("[bold]#[/]")
                .AddColumn("[bold]Profile Name[/]")
                .AddColumn("[bold]Status[/]");

            for (int i = 0; i < profiles.Count; i++)
            {
                var status = await GetProfileStatus(profiles[i].Path);
                profileTable.AddRow($"[green]{i + 1}[/]", profiles[i].Name, status);
            }
            profileTable.AddRow($"[red]{profiles.Count + 1}[/]", "← Back to Main Menu", "[dim]Return[/]");

            AnsiConsole.Write(profileTable);
            AnsiConsole.WriteLine();

            var profileChoice = AnsiConsole.Ask<int>($"[green]Select profile (1-{profiles.Count + 1}):[/] ");
            
            if (profileChoice == profiles.Count + 1) return;
            if (profileChoice < 1 || profileChoice > profiles.Count)
            {
                AnsiConsole.MarkupLine("[red]Invalid selection![/]");
                AnsiConsole.MarkupLine("[dim]Press any key to continue...[/]");
                Console.ReadKey();
                return;
            }

            var selectedProfile = profiles[profileChoice - 1].Name;

            // Step 2: Select target platform
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[bold yellow]🌍 Step 2: Select Target Platform[/]");
            AnsiConsole.WriteLine();

            var platformTable = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Yellow)
                .AddColumn("[bold]#[/]")
                .AddColumn("[bold]Platform[/]")
                .AddColumn("[bold]Compatibility[/]");

            platformTable.AddRow("[green]1[/]", "🖥️  Windows", "Full Support");
            platformTable.AddRow("[green]2[/]", "🐧 Linux", "Full Support");
            platformTable.AddRow("[green]3[/]", "🍎 macOS", "Full Support");
            platformTable.AddRow("[red]4[/]", "← Back", "Return to profile selection");

            AnsiConsole.Write(platformTable);
            AnsiConsole.WriteLine();

            var platformChoice = AnsiConsole.Ask<int>("[yellow]Select target platform (1-4):[/] ");
            
            if (platformChoice == 4) return;
            if (platformChoice < 1 || platformChoice > 3)
            {
                AnsiConsole.MarkupLine("[red]Invalid selection![/]");
                AnsiConsole.MarkupLine("[dim]Press any key to continue...[/]");
                Console.ReadKey();
                return;
            }

            var platforms = new[] { "Windows", "Linux", "macOS" };
            var targetPlatform = platforms[platformChoice - 1];

            // Step 3: Output location
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[bold blue]📁 Step 3: Output Location[/]");
            AnsiConsole.WriteLine();

            var defaultPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            var outputPath = AnsiConsole.Ask<string>("[blue]Output directory:[/] ", defaultPath);

            // Step 4: Confirmation
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[bold green]✅ Step 4: Confirmation[/]");
            AnsiConsole.WriteLine();

            var confirmTable = new Table()
                .Border(TableBorder.Double)
                .BorderColor(Color.Green)
                .AddColumn("[bold]Setting[/]")
                .AddColumn("[bold]Value[/]");

            confirmTable.AddRow("Browser", $"{browserEmoji} {browserName}");
            confirmTable.AddRow("Profile", selectedProfile);
            confirmTable.AddRow("Target Platform", $"{GetPlatformEmoji(targetPlatform)} {targetPlatform}");
            confirmTable.AddRow("Output Directory", outputPath);
            confirmTable.AddRow("Migration Type", "Cross-Platform Export");

            var confirmPanel = new Panel(confirmTable)
            {
                Header = new PanelHeader("📋 Export Configuration"),
                Border = BoxBorder.Double,
                BorderStyle = new Style(Color.Green),
                Padding = new Padding(1)
            };

            AnsiConsole.Write(confirmPanel);
            AnsiConsole.WriteLine();

            if (AnsiConsole.Confirm("[green]Proceed with export?[/]"))
            {
                await ExecuteExport(browserName, selectedProfile, outputPath, targetPlatform);
            }
            else
            {
                AnsiConsole.MarkupLine("[yellow]Export cancelled.[/]");
                AnsiConsole.MarkupLine("[dim]Press any key to return to main menu...[/]");
                Console.ReadKey();
            }
        }

        private string GetPlatformEmoji(string platform)
        {
            return platform.ToLower() switch
            {
                "windows" => "🖥️",
                "linux" => "🐧",
                "macos" => "🍎",
                _ => "💻"
            };
        }

        private async Task RunImportWizard(string browserName)
        {
            var browserEmoji = GetBrowserEmoji(browserName);
            
            AnsiConsole.MarkupLine($"[bold blue]📥 {browserEmoji} {browserName} Import Wizard[/]");
            AnsiConsole.WriteLine();

            // Get package path
            var packagePath = AnsiConsole.Ask<string>("[green]Enter path to import package (or 'back' to return):[/]");
            
            if (packagePath.ToLower() == "back") return;

            // Validate package first
            AnsiConsole.MarkupLine("[yellow]🔍 Validating package...[/]");
            var validation = await _cliService.ValidatePackageAsync(packagePath);
            
            if (!validation.IsValid)
            {
                AnsiConsole.MarkupLine("[red]❌ Invalid package![/]");
                foreach (var issue in validation.Issues)
                {
                    AnsiConsole.MarkupLine($"[red]  • {issue}[/]");
                }
                return;
            }

            AnsiConsole.MarkupLine("[green]✅ Package is valid![/]");
            AnsiConsole.WriteLine();

            // Show existing profiles with detailed information
            var profiles = await _cliService.GetBrowserProfilesAsync(browserName);
            
            if (profiles.Count == 0)
            {
                ShowNoProfilesFoundMessage(browserName);
                
                if (!AnsiConsole.Confirm($"\n[yellow]Would you like to continue anyway? (You'll need to create a profile first)[/]"))
                {
                    return;
                }
                
                AnsiConsole.MarkupLine($"[blue]Please create a {browserName} profile first, then run this tool again.[/]");
                return;
            }

            // Show existing profiles with status
            await ShowBrowserProfiles(browserName);
            AnsiConsole.WriteLine();

            // Add option to create new profile
            var profileChoices = new List<string>();
            foreach (var profile in profiles)
            {
                var status = await GetProfileStatus(profile.Path);
                profileChoices.Add($"{profile.Name} ({status})");
            }
            profileChoices.Add("[yellow]📝 I need to create a new profile first[/]");
            profileChoices.Add("← Back");

            var selectedChoice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title($"[green]Select target {browserName} profile:[/]")
                    .AddChoices(profileChoices));

            if (selectedChoice == "← Back") return;

            if (selectedChoice.Contains("create a new profile"))
            {
                ShowProfileCreationGuidance(browserName);
                AnsiConsole.MarkupLine($"\n[blue]Please create and launch a new {browserName} profile, then run this tool again.[/]");
                return;
            }

            // Extract profile name from choice
            var selectedProfile = selectedChoice.Split(' ')[0];

            // Show import warning
            var warningPanel = new Panel(new Markup(
                $"[red]⚠️  IMPORTANT WARNINGS[/]\n\n" +
                $"[yellow]Before importing:[/]\n" +
                $"• Close {browserName} completely\n" +
                $"• This will [red]overwrite[/] existing data in the selected profile\n" +
                $"• Consider backing up the target profile first\n\n" +
                $"[green]Target Profile:[/] {selectedProfile}\n" +
                $"[green]Source Package:[/] {System.IO.Path.GetFileName(packagePath)}"))
            {
                Header = new PanelHeader("⚠️ Import Warning"),
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Red)
            };

            AnsiConsole.Write(warningPanel);

            // Confirm and execute
            var confirmTable = new Table()
                .AddColumn("[bold]Setting[/]")
                .AddColumn("[bold]Value[/]")
                .Border(TableBorder.Rounded);

            confirmTable.AddRow("Package", packagePath);
            confirmTable.AddRow("Target Browser", $"{browserEmoji} {browserName}");
            confirmTable.AddRow("Target Profile", selectedProfile);
            confirmTable.AddRow("Action", "[red]Overwrite existing data[/]");

            AnsiConsole.Write(new Panel(confirmTable)
            {
                Header = new PanelHeader("📋 Import Configuration"),
                Border = BoxBorder.Rounded
            });

            if (AnsiConsole.Confirm($"\n[red]Are you sure you want to overwrite the '{selectedProfile}' profile?[/]"))
            {
                await ExecuteImport(packagePath, browserName, selectedProfile);
            }
            else
            {
                AnsiConsole.MarkupLine("[yellow]Import cancelled.[/]");
            }
        }

        private async Task RunCrossPlatformWizard(string browserName)
        {
            var browserEmoji = GetBrowserEmoji(browserName);
            
            AnsiConsole.MarkupLine($"[bold yellow]🌍 {browserEmoji} {browserName} Cross-Platform Migration[/]");
            AnsiConsole.WriteLine();

            var currentPlatform = GetCurrentPlatform();
            var availablePlatforms = new[] { "Windows", "Linux", "macOS" }
                .Where(p => p != currentPlatform).ToArray();

            var targetPlatform = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title($"[yellow]Current platform: {currentPlatform}. Select target platform:[/]")
                    .AddChoices(availablePlatforms));

            var operation = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]What would you like to do?[/]")
                    .AddChoices(
                        $"📤 Export for {targetPlatform}",
                        $"📥 Import from another platform",
                        "🔍 Validate cross-platform package"));

            switch (operation)
            {
                case var s when s.StartsWith("📤"):
                    await RunCrossPlatformExport(browserName, targetPlatform);
                    break;
                case var s when s.StartsWith("📥"):
                    await RunCrossPlatformImport(browserName);
                    break;
                case var s when s.StartsWith("🔍"):
                    await RunPackageValidation();
                    break;
            }
        }

        private async Task RunCrossPlatformExport(string browserName, string targetPlatform)
        {
            // Get profiles
            var profiles = await _cliService.GetBrowserProfilesAsync(browserName);
            if (profiles.Count == 0)
            {
                AnsiConsole.MarkupLine($"[red]❌ No {browserName} profiles found![/]");
                return;
            }

            var selectedProfile = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title($"[green]Select {browserName} profile:[/]")
                    .AddChoices(profiles.Select(p => p.Name)));

            var outputPath = AnsiConsole.Ask<string>(
                "[blue]Output directory:[/]", 
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop));

            await ExecuteExport(browserName, selectedProfile, outputPath, targetPlatform);
        }

        private async Task RunCrossPlatformImport(string browserName)
        {
            var packagePath = AnsiConsole.Ask<string>("[green]Enter path to cross-platform package:[/]");
            
            var profiles = await _cliService.GetBrowserProfilesAsync(browserName);
            var selectedProfile = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title($"[green]Select target {browserName} profile:[/]")
                    .AddChoices(profiles.Select(p => p.Name)));

            await ExecuteImport(packagePath, browserName, selectedProfile);
        }

        private async Task ExecuteExport(string browserName, string profileName, string outputPath, string targetPlatform)
        {
            await AnsiConsole.Progress()
                .StartAsync(async ctx =>
                {
                    var task = ctx.AddTask($"[green]Exporting {browserName} profile...[/]");
                    
                    var options = new ExportOptions
                    {
                        Browser = browserName,
                        Profile = profileName,
                        OutputPath = outputPath,
                        TargetPlatform = targetPlatform,
                        DataTypes = new List<string> { "Cookies", "Passwords", "Bookmarks", "History", "Extensions", "Preferences" }
                    };

                    var result = await _cliService.ExportProfileAsync(options, progress => task.Value = progress);

                    if (result.Success)
                    {
                        task.Value = 100;
                        AnsiConsole.MarkupLine($"\n[green]✅ Export completed successfully![/]");
                        AnsiConsole.MarkupLine($"[blue]📦 Package: {result.FilePath}[/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine($"\n[red]❌ Export failed![/]");
                        foreach (var error in result.Errors)
                        {
                            AnsiConsole.MarkupLine($"[red]  • {error}[/]");
                        }
                    }
                });
        }

        private async Task ExecuteImport(string packagePath, string browserName, string profileName)
        {
            await AnsiConsole.Progress()
                .StartAsync(async ctx =>
                {
                    var task = ctx.AddTask($"[blue]Importing to {browserName}...[/]");
                    
                    var options = new ImportOptions
                    {
                        PackagePath = packagePath,
                        TargetBrowser = browserName,
                        TargetProfile = profileName
                    };

                    var result = await _cliService.ImportProfileAsync(options, progress => task.Value = progress);

                    if (result.Success)
                    {
                        task.Value = 100;
                        AnsiConsole.MarkupLine($"\n[green]✅ Import completed successfully![/]");
                        AnsiConsole.MarkupLine($"[blue]🎯 Target: {browserName} - {profileName}[/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine($"\n[red]❌ Import failed![/]");
                        foreach (var error in result.Errors)
                        {
                            AnsiConsole.MarkupLine($"[red]  • {error}[/]");
                        }
                    }
                });
        }

        private async Task ShowBrowserList()
        {
            AnsiConsole.MarkupLine("[bold blue]🔍 Scanning for browsers...[/]");
            
            var browsers = await _cliService.GetAvailableBrowsersAsync();
            
            var table = new Table()
                .AddColumn("[bold]Browser[/]")
                .AddColumn("[bold]Profiles[/]")
                .AddColumn("[bold]Cross-Platform[/]")
                .Border(TableBorder.Rounded);

            foreach (var browser in browsers)
            {
                var profiles = await _cliService.GetBrowserProfilesAsync(browser);
                var emoji = GetBrowserEmoji(browser);
                var crossPlatform = browser.ToLower() == "firefox" ? "✅" : "⚠️";
                
                table.AddRow($"{emoji} {browser}", profiles.Count.ToString(), crossPlatform);
            }

            AnsiConsole.Write(new Panel(table)
            {
                Header = new PanelHeader("🌐 Installed Browsers"),
                Border = BoxBorder.Rounded
            });

            AnsiConsole.MarkupLine("\n[dim]Legend: ✅ Full support, ⚠️ Limited support[/]");
        }

        private async Task ShowBrowserProfiles(string browserName)
        {
            var browserEmoji = GetBrowserEmoji(browserName);
            var profiles = await _cliService.GetBrowserProfilesAsync(browserName);

            if (profiles.Count == 0)
            {
                ShowNoProfilesFoundMessage(browserName);
                return;
            }

            var table = new Table()
                .AddColumn("[bold]Profile Name[/]")
                .AddColumn("[bold]Path[/]")
                .AddColumn("[bold]Email[/]")
                .AddColumn("[bold]Status[/]")
                .Border(TableBorder.Rounded);

            foreach (var profile in profiles)
            {
                var status = await GetProfileStatus(profile.Path);
                table.AddRow(
                    profile.Name,
                    profile.Path.Length > 40 ? "..." + profile.Path.Substring(profile.Path.Length - 37) : profile.Path,
                    profile.Email ?? "[dim]Not available[/]",
                    status);
            }

            AnsiConsole.Write(new Panel(table)
            {
                Header = new PanelHeader($"{browserEmoji} {browserName} Profiles ({profiles.Count} found)"),
                Border = BoxBorder.Rounded
            });

            // Show profile creation guidance
            ShowProfileCreationGuidance(browserName);
        }

        private void ShowNoProfilesFoundMessage(string browserName)
        {
            var browserEmoji = GetBrowserEmoji(browserName);
            
            var noProfilesPanel = new Panel(new Markup(
                $"[red]❌ No {browserName} profiles found![/]\n\n" +
                $"[yellow]📝 To create a new {browserName} profile:[/]\n" +
                $"1. Launch {browserName}\n" +
                $"2. Go to [blue]about:profiles[/] in address bar\n" +
                $"3. Click [green]'Create a New Profile'[/]\n" +
                $"4. Follow the setup wizard\n" +
                $"5. Launch the new profile at least once\n" +
                $"6. Close {browserName} and run this tool again\n\n" +
                $"[dim]Note: Profiles must be launched at least once to be detected[/]"))
            {
                Header = new PanelHeader($"{browserEmoji} {browserName} Profile Setup"),
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Yellow)
            };

            AnsiConsole.Write(noProfilesPanel);
        }

        private void ShowProfileCreationGuidance(string browserName)
        {
            var browserEmoji = GetBrowserEmoji(browserName);
            
            AnsiConsole.WriteLine();
            var guidancePanel = new Panel(new Markup(
                $"[yellow]💡 Need a new profile for migration?[/]\n\n" +
                $"[green]To create a new {browserName} profile:[/]\n" +
                $"1. Open {browserName}\n" +
                $"2. Type [blue]about:profiles[/] in address bar\n" +
                $"3. Click [green]'Create a New Profile'[/]\n" +
                $"4. Give it a meaningful name (e.g., 'Migrated-Profile')\n" +
                $"5. [red]Important:[/] Launch the new profile at least once\n" +
                $"6. Close {browserName} completely\n" +
                $"7. Run this migration tool again\n\n" +
                $"[dim]💡 Tip: Profiles must be used at least once to appear in this list[/]"))
            {
                Header = new PanelHeader($"{browserEmoji} Profile Creation Guide"),
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Blue)
            };

            AnsiConsole.Write(guidancePanel);
        }

        private async Task<string> GetProfileStatus(string profilePath)
        {
            try
            {
                if (!System.IO.Directory.Exists(profilePath))
                    return "[red]Missing[/]";

                // Check for key Firefox files
                var keyFiles = new[] { "prefs.js", "places.sqlite", "cookies.sqlite" };
                var existingFiles = keyFiles.Count(file => System.IO.File.Exists(System.IO.Path.Combine(profilePath, file)));

                return existingFiles switch
                {
                    3 => "[green]Active[/]",
                    2 => "[yellow]Partial[/]",
                    1 => "[orange1]New[/]",
                    _ => "[red]Empty[/]"
                };
            }
            catch
            {
                return "[red]Error[/]";
            }
        }

        private async Task RunConfigurationWizard()
        {
            AnsiConsole.MarkupLine("[bold blue]🔧 Tool Configuration[/]");
            AnsiConsole.WriteLine();

            var newMode = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]Select tool mode:[/]")
                    .AddChoices("Universal", "Firefox", "Chrome", "Edge"));

            _config.ToolMode = newMode;

            if (newMode != "Universal")
            {
                _config.PrimaryBrowser = newMode;
                _config.ToolName = $"{newMode} Migration Tool";
                _config.Branding.BrowserEmoji = GetBrowserEmoji(newMode);
                _config.Branding.WelcomeTitle = $"{newMode} Migration Tool";
            }

            _config.Save();
            AnsiConsole.MarkupLine($"[green]✅ Configuration saved! Tool is now in {newMode} mode.[/]");
        }

        private async Task RunDirectImportWizard()
        {
            AnsiConsole.MarkupLine("[bold blue]📦 Direct Package Import[/]");
            AnsiConsole.WriteLine();

            var packagePath = AnsiConsole.Ask<string>("[green]Enter path to import package:[/]");
            
            // Try to detect browser from package
            AnsiConsole.MarkupLine("[yellow]🔍 Analyzing package...[/]");
            
            var browsers = await _cliService.GetAvailableBrowsersAsync();
            var targetBrowser = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[green]Select target browser:[/]")
                    .AddChoices(browsers));

            await RunImportWizard(targetBrowser);
        }

        private async Task RunPackageValidation()
        {
            var packagePath = AnsiConsole.Ask<string>("[blue]Enter path to package:[/]");
            
            AnsiConsole.MarkupLine("[yellow]🔍 Validating package...[/]");
            
            var validation = await _cliService.ValidatePackageAsync(packagePath);
            
            if (validation.IsValid)
            {
                AnsiConsole.MarkupLine("[green]✅ Package is valid![/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[red]❌ Package validation failed![/]");
                foreach (var issue in validation.Issues)
                {
                    AnsiConsole.MarkupLine($"[red]  • {issue}[/]");
                }
            }
        }

        private void ShowHelpInformation()
        {
            var helpPanel = new Panel(new Markup(
                "[bold yellow]🚀 Browser Migration Tool Help[/]\n\n" +
                "[green]Available Operations:[/]\n" +
                "• [blue]Export:[/] Create migration packages from browser profiles\n" +
                "• [blue]Import:[/] Import migration packages to browser profiles\n" +
                "• [blue]Cross-Platform:[/] Migrate between Windows, Linux, and macOS\n\n" +
                "[green]Supported Browsers:[/]\n" +
                "• [orange1]🦊 Firefox:[/] Full cross-platform support\n" +
                "• [green]🟢 Chrome:[/] Basic migration support\n" +
                "• [blue]🔷 Edge:[/] Windows-focused migration\n\n" +
                "[green]Quick Start:[/]\n" +
                "1. Select your browser\n" +
                "2. Choose export or import\n" +
                "3. Select profile\n" +
                "4. Follow the wizard!"))
            {
                Header = new PanelHeader("❓ Help & Documentation"),
                Border = BoxBorder.Rounded
            };

            AnsiConsole.Write(helpPanel);
        }

        private void ShowBrowserSpecificHelp(string browserName)
        {
            var browserEmoji = GetBrowserEmoji(browserName);
            var helpContent = browserName.ToLower() switch
            {
                "firefox" => 
                    "[orange1]🦊 Firefox Migration Help[/]\n\n" +
                    "[green]Strengths:[/]\n" +
                    "• Full cross-platform compatibility\n" +
                    "• Native file migration (fastest)\n" +
                    "• Complete profile migration\n\n" +
                    "[green]Best Practices:[/]\n" +
                    "• Close Firefox before migration\n" +
                    "• Use cross-platform export for different OS\n" +
                    "• Backup important data first",
                _ => 
                    $"[blue]{browserEmoji} {browserName} Migration Help[/]\n\n" +
                    "[green]Features:[/]\n" +
                    "• Basic profile migration\n" +
                    "• Cross-platform support (limited)\n\n" +
                    "[yellow]Note:[/] Firefox offers the best cross-platform experience."
            };

            var helpPanel = new Panel(new Markup(helpContent))
            {
                Header = new PanelHeader($"{browserEmoji} {browserName} Help"),
                Border = BoxBorder.Rounded
            };

            AnsiConsole.Write(helpPanel);
        }

        private string GetBrowserEmoji(string browserName)
        {
            return browserName.ToLower() switch
            {
                "firefox" => "🦊",
                "chrome" => "🟢",
                "edge" => "🔷",
                "safari" => "🧭",
                "opera" => "🔴",
                _ => "🌐"
            };
        }



        private string GetCurrentPlatform()
        {
            if (System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Windows))
                return "Windows";
            if (System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.OSX))
                return "macOS";
            if (System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Linux))
                return "Linux";
            return "Unknown";
        }
    }
}