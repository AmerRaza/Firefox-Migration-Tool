using System;
using System.Collections.Generic;
using System.CommandLine;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BrowserMigrationTool.CLI.Services;
using Spectre.Console;

namespace BrowserMigrationTool.CLI.Commands;

public class ExportCommand : Command
{
    public ExportCommand() : base("export", "Export browser profile data")
    {
        // Options
        var browserOption = new Option<string?>("--browser", "Browser to export from (firefox, chrome, edge)");
        var profileOption = new Option<string?>("--profile", "Profile name to export");
        var outputOption = new Option<string?>("--output", "Output directory for export package");
        var dataTypesOption = new Option<string[]>("--data-types", "Data types to export (bookmarks, passwords, cookies, history, extensions)");
        var encryptOption = new Option<bool>("--encrypt", "Encrypt the export package");
        var passwordOption = new Option<string?>("--password", "Password for encryption");
        var crossPlatformOption = new Option<string?>("--target-platform", "Target platform for cross-platform export (windows, macos, linux)");
        var wizardOption = new Option<bool>("--wizard", "Run interactive export wizard");

        AddOption(browserOption);
        AddOption(profileOption);
        AddOption(outputOption);
        AddOption(dataTypesOption);
        AddOption(encryptOption);
        AddOption(passwordOption);
        AddOption(crossPlatformOption);
        AddOption(wizardOption);

        this.SetHandler(ExecuteAsync, browserOption, profileOption, outputOption, dataTypesOption, 
                       encryptOption, passwordOption, crossPlatformOption, wizardOption);
    }

    private async Task ExecuteAsync(string? browser, string? profile, string? output, 
                                   string[] dataTypes, bool encrypt, string? password, 
                                   string? targetPlatform, bool wizard)
    {
        var cliService = new CLIService();

        if (wizard)
        {
            await RunExportWizard(cliService);
            return;
        }

        // Validate required parameters
        if (string.IsNullOrEmpty(browser))
        {
            AnsiConsole.MarkupLine("[red]Error: Browser is required. Use --browser option or --wizard for interactive mode.[/]");
            return;
        }

        try
        {
            AnsiConsole.MarkupLine($"[green]Starting export for {browser}...[/]");

            // Get available profiles if not specified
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
                             .Title($"Select {browser} profile:")
                             .AddChoices(profiles.Select(p => p.Name)));
            }

            // Set default output if not specified
            output ??= Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            // Set default data types if not specified
            if (dataTypes.Length == 0)
            {
                dataTypes = new[] { "bookmarks", "passwords", "cookies", "history" };
            }

            // Show export configuration
            var configTable = new Table()
                .AddColumn("[bold]Setting[/]")
                .AddColumn("[bold]Value[/]")
                .Border(TableBorder.Rounded);

            configTable.AddRow("Browser", browser);
            configTable.AddRow("Profile", profile);
            configTable.AddRow("Output", output);
            configTable.AddRow("Data Types", string.Join(", ", dataTypes));
            configTable.AddRow("Encryption", encrypt ? "[green]Enabled[/]" : "[red]Disabled[/]");
            configTable.AddRow("Cross-Platform", !string.IsNullOrEmpty(targetPlatform) ? $"[yellow]{targetPlatform}[/]" : "[dim]No[/]");

            AnsiConsole.Write(new Panel(configTable)
            {
                Header = new PanelHeader("📋 Export Configuration"),
                Border = BoxBorder.Rounded
            });

            // Confirm export
            if (!AnsiConsole.Confirm("Proceed with export?"))
            {
                AnsiConsole.MarkupLine("[yellow]Export cancelled.[/]");
                return;
            }

            // Perform export with progress
            await AnsiConsole.Progress()
                .StartAsync(async ctx =>
                {
                    var task = ctx.AddTask("[green]Exporting browser data...[/]");
                    
                    var exportOptions = new ExportOptions
                    {
                        Browser = browser,
                        Profile = profile,
                        OutputPath = output,
                        DataTypes = dataTypes.ToList(),
                        EnableEncryption = encrypt,
                        EncryptionPassword = password,
                        TargetPlatform = targetPlatform
                    };

                    var result = await cliService.ExportProfileAsync(exportOptions, 
                        progress => task.Value = progress);

                    if (result.Success)
                    {
                        task.Value = 100;
                        AnsiConsole.MarkupLine($"[green]✓ Export completed successfully![/]");
                        AnsiConsole.MarkupLine($"[blue]Package saved to: {result.FilePath}[/]");
                        
                        if (result.Summary != null)
                        {
                            AnsiConsole.MarkupLine($"[dim]Exported {result.Summary.TotalItemsExported} items[/]");
                        }
                    }
                    else
                    {
                        AnsiConsole.MarkupLine("[red]✗ Export failed![/]");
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

    private async Task RunExportWizard(CLIService cliService)
    {
        AnsiConsole.Write(new FigletText("Export Wizard")
            .LeftJustified()
            .Color(Color.Blue));

        // Step 1: Choose Browser
        var browsers = await cliService.GetAvailableBrowsersAsync();
        if (browsers.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]No browsers found on this system.[/]");
            return;
        }

        var selectedBrowser = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[green]Select browser to export from:[/]")
                .AddChoices(browsers));

        // Step 2: Choose Profile
        var profiles = await cliService.GetBrowserProfilesAsync(selectedBrowser);
        if (profiles.Count == 0)
        {
            AnsiConsole.MarkupLine($"[red]No profiles found for {selectedBrowser}[/]");
            return;
        }

        var selectedProfile = profiles.Count == 1 ? profiles[0].Name :
            AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title($"[green]Select {selectedBrowser} profile:[/]")
                    .AddChoices(profiles.Select(p => p.Name)));

        // Step 3: Choose Data Types
        var availableDataTypes = new[] { "bookmarks", "passwords", "cookies", "history", "extensions", "preferences" };
        var selectedDataTypes = AnsiConsole.Prompt(
            new MultiSelectionPrompt<string>()
                .Title("[green]Select data types to export:[/]")
                .Required()
                .AddChoices(availableDataTypes)
                .Select("bookmarks")
                .Select("passwords")
                .Select("cookies")
                .Select("history"));

        // Step 4: Output Location
        var outputPath = AnsiConsole.Ask<string>("[green]Output directory:[/]", 
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop));

        // Step 5: Cross-Platform Options
        var enableCrossPlatform = AnsiConsole.Confirm("[yellow]Enable cross-platform migration?[/]");
        string? targetPlatform = null;
        
        if (enableCrossPlatform)
        {
            targetPlatform = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow]Select target platform:[/]")
                    .AddChoices("windows", "macos", "linux"));
        }

        // Step 6: Encryption
        var enableEncryption = AnsiConsole.Confirm("[blue]Encrypt export package?[/]");
        string? password = null;
        
        if (enableEncryption)
        {
            password = AnsiConsole.Prompt(
                new TextPrompt<string>("[blue]Enter encryption password:[/]")
                    .Secret());
        }

        // Execute export
        await ExecuteAsync(selectedBrowser, selectedProfile, outputPath, 
                          selectedDataTypes.ToArray(), enableEncryption, password, 
                          targetPlatform, false);
    }
}