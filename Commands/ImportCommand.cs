using System;
using System.CommandLine;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BrowserMigrationTool.CLI.Services;
using Spectre.Console;

namespace BrowserMigrationTool.CLI.Commands;

public class ImportCommand : Command
{
    public ImportCommand() : base("import", "Import browser profile data")
    {
        // Options
        var packageOption = new Option<string?>("--package", "Path to export package file");
        var browserOption = new Option<string?>("--browser", "Target browser (firefox, chrome, edge)");
        var profileOption = new Option<string?>("--profile", "Target profile name");
        var passwordOption = new Option<string?>("--password", "Password for encrypted packages");
        var overwriteOption = new Option<bool>("--overwrite", "Overwrite existing data");
        var wizardOption = new Option<bool>("--wizard", "Run interactive import wizard");
        var validateOnlyOption = new Option<bool>("--validate-only", "Only validate package without importing");

        AddOption(packageOption);
        AddOption(browserOption);
        AddOption(profileOption);
        AddOption(passwordOption);
        AddOption(overwriteOption);
        AddOption(wizardOption);
        AddOption(validateOnlyOption);

        this.SetHandler(ExecuteAsync, packageOption, browserOption, profileOption, 
                       passwordOption, overwriteOption, wizardOption, validateOnlyOption);
    }

    private async Task ExecuteAsync(string? package, string? browser, string? profile, 
                                   string? password, bool overwrite, bool wizard, bool validateOnly)
    {
        var cliService = new CLIService();

        if (wizard)
        {
            await RunImportWizard(cliService);
            return;
        }

        // Validate required parameters
        if (string.IsNullOrEmpty(package))
        {
            AnsiConsole.MarkupLine("[red]Error: Package path is required. Use --package option or --wizard for interactive mode.[/]");
            return;
        }

        if (!File.Exists(package))
        {
            AnsiConsole.MarkupLine($"[red]Error: Package file not found: {package}[/]");
            return;
        }

        try
        {
            AnsiConsole.MarkupLine($"[green]Analyzing package: {Path.GetFileName(package)}[/]");

            // Validate package
            var validation = await cliService.ValidatePackageAsync(package);
            
            // Show package information
            var packageTable = new Table()
                .AddColumn("[bold]Property[/]")
                .AddColumn("[bold]Value[/]")
                .Border(TableBorder.Rounded);

            packageTable.AddRow("Package", Path.GetFileName(package));
            packageTable.AddRow("Size", FormatFileSize(new FileInfo(package).Length));
            packageTable.AddRow("Valid", validation.IsValid ? "[green]✓[/]" : "[red]✗[/]");
            packageTable.AddRow("Browser Type", validation.BrowserType);
            packageTable.AddRow("Data Types", string.Join(", ", validation.SupportedDataTypes));
            packageTable.AddRow("Cross-Platform", validation.IsCrossPlatform ? "[yellow]✓[/]" : "[dim]No[/]");

            AnsiConsole.Write(new Panel(packageTable)
            {
                Header = new PanelHeader("📦 Package Information"),
                Border = BoxBorder.Rounded
            });

            if (!validation.IsValid)
            {
                AnsiConsole.MarkupLine("[red]Package validation failed:[/]");
                foreach (var issue in validation.Issues)
                {
                    AnsiConsole.MarkupLine($"[red]  • {issue}[/]");
                }
                return;
            }

            if (validation.IsCrossPlatform)
            {
                // Perform cross-platform validation
                var crossPlatformValidation = await cliService.ValidateCrossPlatformPackageAsync(package);
                AnsiConsole.MarkupLine($"[yellow]Cross-platform package detected: {crossPlatformValidation.SourcePlatform} → {crossPlatformValidation.TargetPlatform}[/]");
                
                if (crossPlatformValidation.Warnings.Count > 0)
                {
                    AnsiConsole.MarkupLine("[yellow]Warnings:[/]");
                    foreach (var warning in crossPlatformValidation.Warnings)
                    {
                        AnsiConsole.MarkupLine($"[yellow]  ⚠ {warning}[/]");
                    }
                }
            }

            if (validateOnly)
            {
                AnsiConsole.MarkupLine("[green]✓ Package validation completed.[/]");
                return;
            }

            // Get target browser if not specified
            if (string.IsNullOrEmpty(browser))
            {
                browser = validation.BrowserType.ToLower();
            }

            // Get target profile if not specified
            if (string.IsNullOrEmpty(profile))
            {
                var profiles = await cliService.GetBrowserProfilesAsync(browser);
                if (profiles.Count == 0)
                {
                    AnsiConsole.MarkupLine($"[red]No profiles found for {browser}[/]");
                    return;
                }

                profile = profiles.Count == 1 ? profiles[0].Name :
                         AnsiConsole.Prompt(new SelectionPrompt<string>()
                             .Title($"Select target {browser} profile:")
                             .AddChoices(profiles.Select(p => p.Name)));
            }

            // Show import configuration
            var configTable = new Table()
                .AddColumn("[bold]Setting[/]")
                .AddColumn("[bold]Value[/]")
                .Border(TableBorder.Rounded);

            configTable.AddRow("Package", Path.GetFileName(package));
            configTable.AddRow("Target Browser", browser);
            configTable.AddRow("Target Profile", profile);
            configTable.AddRow("Overwrite Data", overwrite ? "[yellow]Yes[/]" : "[green]No[/]");
            configTable.AddRow("Encrypted", !string.IsNullOrEmpty(password) ? "[blue]Yes[/]" : "[dim]No[/]");

            AnsiConsole.Write(new Panel(configTable)
            {
                Header = new PanelHeader("📥 Import Configuration"),
                Border = BoxBorder.Rounded
            });

            // Confirm import
            if (!AnsiConsole.Confirm("Proceed with import?"))
            {
                AnsiConsole.MarkupLine("[yellow]Import cancelled.[/]");
                return;
            }

            // Perform import with progress
            await AnsiConsole.Progress()
                .StartAsync(async ctx =>
                {
                    var task = ctx.AddTask("[green]Importing browser data...[/]");
                    
                    var importOptions = new ImportOptions
                    {
                        PackagePath = package,
                        TargetBrowser = browser,
                        TargetProfile = profile,
                        DecryptionPassword = password,
                        OverwriteExisting = overwrite
                    };

                    var result = await cliService.ImportProfileAsync(importOptions, 
                        progress => task.Value = progress);

                    if (result.Success)
                    {
                        task.Value = 100;
                        AnsiConsole.MarkupLine($"[green]✓ Import completed successfully![/]");
                        
                        if (result.Summary != null)
                        {
                            AnsiConsole.MarkupLine($"[dim]Imported to {result.Summary.TargetBrowser} profile: {profile}[/]");
                            AnsiConsole.MarkupLine($"[dim]Duration: {result.Summary.Duration.TotalSeconds:F1} seconds[/]");
                        }
                    }
                    else
                    {
                        AnsiConsole.MarkupLine("[red]✗ Import failed![/]");
                        foreach (var error in result.Errors)
                        {
                            AnsiConsole.MarkupLine($"[red]  {error}[/]");
                        }
                    }
                });
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
        }
    }

    private async Task RunImportWizard(CLIService cliService)
    {
        AnsiConsole.Write(new FigletText("Import Wizard")
            .LeftJustified()
            .Color(Color.Green));

        // Step 1: Select Package
        var packagePath = AnsiConsole.Ask<string>("[green]Enter path to export package:[/]");
        
        if (!File.Exists(packagePath))
        {
            AnsiConsole.MarkupLine($"[red]Package file not found: {packagePath}[/]");
            return;
        }

        // Step 2: Validate Package
        AnsiConsole.MarkupLine("[blue]Validating package...[/]");
        var validation = await cliService.ValidatePackageAsync(packagePath);
        
        if (!validation.IsValid)
        {
            AnsiConsole.MarkupLine("[red]Package validation failed![/]");
            foreach (var issue in validation.Issues)
            {
                AnsiConsole.MarkupLine($"[red]  • {issue}[/]");
            }
            return;
        }

        AnsiConsole.MarkupLine($"[green]✓ Valid {validation.BrowserType} package[/]");

        // Step 3: Choose Target Browser
        var browsers = await cliService.GetAvailableBrowsersAsync();
        var targetBrowser = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[green]Select target browser:[/]")
                .AddChoices(browsers));

        // Step 4: Choose Target Profile
        var profiles = await cliService.GetBrowserProfilesAsync(targetBrowser);
        if (profiles.Count == 0)
        {
            AnsiConsole.MarkupLine($"[red]No profiles found for {targetBrowser}[/]");
            return;
        }

        var targetProfile = profiles.Count == 1 ? profiles[0].Name :
            AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title($"[green]Select target {targetBrowser} profile:[/]")
                    .AddChoices(profiles.Select(p => p.Name)));

        // Step 5: Import Options
        var overwrite = AnsiConsole.Confirm("[yellow]Overwrite existing data?[/]");
        
        string? password = null;
        if (validation.IsEncrypted)
        {
            password = AnsiConsole.Prompt(
                new TextPrompt<string>("[blue]Enter decryption password:[/]")
                    .Secret());
        }

        // Execute import
        await ExecuteAsync(packagePath, targetBrowser, targetProfile, password, overwrite, false, false);
    }

    private static string FormatFileSize(long bytes)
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