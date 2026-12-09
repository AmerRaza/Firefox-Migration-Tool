using System;
using System.CommandLine;
using System.Linq;
using System.Threading.Tasks;
using BrowserMigrationTool.CLI.Services;
using Spectre.Console;

namespace BrowserMigrationTool.CLI.Commands;

public class CrossPlatformCommand : Command
{
    public CrossPlatformCommand() : base("cross-platform", "Cross-platform migration wizard")
    {
        // Options
        var sourceOption = new Option<string?>("--source", "Source platform (windows, macos, linux)");
        var targetOption = new Option<string?>("--target", "Target platform (windows, macos, linux)");
        var browserOption = new Option<string?>("--browser", "Browser to migrate (firefox recommended)");
        var wizardOption = new Option<bool>("--wizard", "Run interactive cross-platform wizard");

        AddOption(sourceOption);
        AddOption(targetOption);
        AddOption(browserOption);
        AddOption(wizardOption);

        this.SetHandler(ExecuteAsync, sourceOption, targetOption, browserOption, wizardOption);
    }

    private async Task ExecuteAsync(string? source, string? target, string? browser, bool wizard)
    {
        var cliService = new CLIService();

        if (wizard || string.IsNullOrEmpty(source) || string.IsNullOrEmpty(target))
        {
            await RunCrossPlatformWizard(cliService);
            return;
        }

        // Direct cross-platform migration
        await PerformCrossPlatformMigration(cliService, source, target, browser ?? "firefox");
    }

    private async Task RunCrossPlatformWizard(CLIService cliService)
    {
        AnsiConsole.Write(new FigletText("Cross-Platform")
            .LeftJustified()
            .Color(Color.Yellow));

        AnsiConsole.Write(new Panel(new Markup(
            "[bold yellow]Cross-Platform Browser Migration[/]\n\n" +
            "This wizard helps you migrate browser data between different operating systems.\n" +
            "[green]Supported:[/] Firefox profiles between Windows, macOS, and Linux\n" +
            "[yellow]Features:[/] Automatic path conversion, preference filtering, extension validation"))
        {
            Header = new PanelHeader("🌍 Welcome"),
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Yellow)
        });

        // Step 1: Choose Migration Type
        var migrationType = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[yellow]What would you like to do?[/]")
                .AddChoices(
                    "Export for cross-platform (create package on this system)",
                    "Import cross-platform package (import to this system)",
                    "Validate cross-platform package"));

        if (migrationType.StartsWith("Export"))
        {
            await RunCrossPlatformExport(cliService);
        }
        else if (migrationType.StartsWith("Import"))
        {
            await RunCrossPlatformImport(cliService);
        }
        else
        {
            await RunCrossPlatformValidation(cliService);
        }
    }

    private async Task RunCrossPlatformExport(CLIService cliService)
    {
        AnsiConsole.MarkupLine("[yellow]🌍 Cross-Platform Export Wizard[/]");

        // Step 1: Choose target platform
        var currentPlatform = cliService.GetCurrentPlatform();
        var availablePlatforms = new[] { "windows", "macos", "linux" }
            .Where(p => p != currentPlatform.ToLower())
            .ToArray();

        var targetPlatform = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title($"[yellow]Current platform: {currentPlatform}. Select target platform:[/]")
                .AddChoices(availablePlatforms));

        // Step 2: Choose browser (Firefox recommended)
        var browsers = await cliService.GetAvailableBrowsersAsync();
        var firefoxAvailable = browsers.Any(b => b.ToLower().Contains("firefox"));

        string selectedBrowser;
        if (firefoxAvailable)
        {
            var useFirefox = AnsiConsole.Confirm("[green]Use Firefox (recommended for cross-platform)?[/]", true);
            selectedBrowser = useFirefox ? "firefox" : 
                AnsiConsole.Prompt(new SelectionPrompt<string>()
                    .Title("Select browser:")
                    .AddChoices(browsers));
        }
        else
        {
            AnsiConsole.MarkupLine("[yellow]⚠ Firefox not found. Cross-platform migration works best with Firefox.[/]");
            selectedBrowser = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("Select browser:")
                .AddChoices(browsers));
        }

        // Step 3: Choose profile
        var profiles = await cliService.GetBrowserProfilesAsync(selectedBrowser);
        var selectedProfile = profiles.Count == 1 ? profiles[0].Name :
            AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title($"Select {selectedBrowser} profile:")
                .AddChoices(profiles.Select(p => p.Name)));

        // Step 4: Cross-platform options
        var validateExtensions = AnsiConsole.Confirm("[blue]Validate extension compatibility?[/]", true);
        var filterPreferences = AnsiConsole.Confirm("[blue]Filter incompatible preferences?[/]", true);
        var convertPaths = AnsiConsole.Confirm("[blue]Convert file paths for target platform?[/]", true);

        // Step 5: Show configuration and confirm
        var configTable = new Table()
            .AddColumn("[bold]Setting[/]")
            .AddColumn("[bold]Value[/]")
            .Border(TableBorder.Rounded);

        configTable.AddRow("Source Platform", currentPlatform);
        configTable.AddRow("Target Platform", targetPlatform);
        configTable.AddRow("Browser", selectedBrowser);
        configTable.AddRow("Profile", selectedProfile);
        configTable.AddRow("Validate Extensions", validateExtensions ? "[green]Yes[/]" : "[dim]No[/]");
        configTable.AddRow("Filter Preferences", filterPreferences ? "[green]Yes[/]" : "[dim]No[/]");
        configTable.AddRow("Convert Paths", convertPaths ? "[green]Yes[/]" : "[dim]No[/]");

        AnsiConsole.Write(new Panel(configTable)
        {
            Header = new PanelHeader("🌍 Cross-Platform Export Configuration"),
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Yellow)
        });

        if (!AnsiConsole.Confirm("Proceed with cross-platform export?"))
        {
            AnsiConsole.MarkupLine("[yellow]Export cancelled.[/]");
            return;
        }

        // Perform cross-platform export
        await AnsiConsole.Progress()
            .StartAsync(async ctx =>
            {
                var task = ctx.AddTask("[yellow]Creating cross-platform export package...[/]");
                
                var exportOptions = new CrossPlatformExportOptions
                {
                    Browser = selectedBrowser,
                    Profile = selectedProfile,
                    SourcePlatform = currentPlatform,
                    TargetPlatform = targetPlatform,
                    ValidateExtensions = validateExtensions,
                    FilterPreferences = filterPreferences,
                    ConvertPaths = convertPaths,
                    OutputPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
                };

                var result = await cliService.ExportCrossPlatformAsync(exportOptions, 
                    progress => task.Value = progress);

                if (result.Success)
                {
                    task.Value = 100;
                    AnsiConsole.MarkupLine($"[green]✓ Cross-platform export completed![/]");
                    AnsiConsole.MarkupLine($"[blue]Package: {result.FilePath}[/]");
                    
                    if (result.CompatibilityReport != null)
                    {
                        AnsiConsole.MarkupLine($"[yellow]Compatible extensions: {result.CompatibilityReport.CompatibleExtensions}[/]");
                        AnsiConsole.MarkupLine($"[yellow]Filtered preferences: {result.CompatibilityReport.FilteredPreferences}[/]");
                    }
                }
                else
                {
                    AnsiConsole.MarkupLine("[red]✗ Cross-platform export failed![/]");
                    foreach (var error in result.Errors)
                    {
                        AnsiConsole.MarkupLine($"[red]  {error}[/]");
                    }
                }
            });
    }

    private async Task RunCrossPlatformImport(CLIService cliService)
    {
        AnsiConsole.MarkupLine("[green]🌍 Cross-Platform Import Wizard[/]");

        // Step 1: Select package
        var packagePath = AnsiConsole.Ask<string>("[green]Enter path to cross-platform package:[/]");

        // Step 2: Validate cross-platform package
        var validation = await cliService.ValidateCrossPlatformPackageAsync(packagePath);
        
        if (!validation.IsCompatible)
        {
            AnsiConsole.MarkupLine("[red]Package is not compatible for cross-platform import![/]");
            foreach (var issue in validation.CompatibilityIssues)
            {
                AnsiConsole.MarkupLine($"[red]  • {issue}[/]");
            }
            return;
        }

        // Show compatibility information
        var compatTable = new Table()
            .AddColumn("[bold]Property[/]")
            .AddColumn("[bold]Value[/]")
            .Border(TableBorder.Rounded);

        compatTable.AddRow("Source Platform", validation.SourcePlatform);
        compatTable.AddRow("Target Platform", validation.TargetPlatform);
        compatTable.AddRow("Compatible Extensions", validation.CompatibleExtensions.ToString());
        compatTable.AddRow("Incompatible Extensions", validation.IncompatibleExtensions.ToString());
        compatTable.AddRow("Filtered Preferences", validation.FilteredPreferences.Count.ToString());

        AnsiConsole.Write(new Panel(compatTable)
        {
            Header = new PanelHeader("🔍 Compatibility Analysis"),
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Blue)
        });

        if (validation.Warnings.Count > 0)
        {
            AnsiConsole.MarkupLine("[yellow]Warnings:[/]");
            foreach (var warning in validation.Warnings)
            {
                AnsiConsole.MarkupLine($"[yellow]  ⚠ {warning}[/]");
            }
        }

        // Continue with import
        if (AnsiConsole.Confirm("Proceed with cross-platform import?"))
        {
            // Use regular import command with cross-platform handling
            var importCommand = new ImportCommand();
            // This would call the import with cross-platform options
            AnsiConsole.MarkupLine("[blue]Proceeding with cross-platform import...[/]");
        }
    }

    private async Task RunCrossPlatformValidation(CLIService cliService)
    {
        var packagePath = AnsiConsole.Ask<string>("[blue]Enter path to package for validation:[/]");
        
        var validation = await cliService.ValidateCrossPlatformPackageAsync(packagePath);
        
        if (validation.IsCompatible)
        {
            AnsiConsole.MarkupLine("[green]✓ Package is compatible for cross-platform migration![/]");
        }
        else
        {
            AnsiConsole.MarkupLine("[red]✗ Package is not compatible for cross-platform migration.[/]");
        }

        // Show detailed validation results
        var validationTable = new Table()
            .AddColumn("[bold]Check[/]")
            .AddColumn("[bold]Result[/]")
            .AddColumn("[bold]Details[/]")
            .Border(TableBorder.Rounded);

        validationTable.AddRow("Package Format", validation.IsCompatible ? "[green]✓[/]" : "[red]✗[/]", "Cross-platform metadata");
        validationTable.AddRow("Platform Support", validation.SourcePlatform != "Unknown" ? "[green]✓[/]" : "[red]✗[/]", $"{validation.SourcePlatform} → {validation.TargetPlatform}");
        validationTable.AddRow("Extension Compatibility", validation.CompatibleExtensions > 0 ? "[green]✓[/]" : "[yellow]○[/]", $"{validation.CompatibleExtensions} compatible, {validation.IncompatibleExtensions} incompatible");

        AnsiConsole.Write(validationTable);
    }

    private async Task PerformCrossPlatformMigration(CLIService cliService, string source, string target, string browser)
    {
        AnsiConsole.MarkupLine($"[yellow]Cross-platform migration: {source} → {target} ({browser})[/]");
        
        // This would implement direct migration logic
        AnsiConsole.MarkupLine("[blue]Direct cross-platform migration not yet implemented.[/]");
        AnsiConsole.MarkupLine("[blue]Please use the wizard mode: bmtool cross-platform --wizard[/]");
    }
}