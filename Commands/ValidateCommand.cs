using System;
using System.CommandLine;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BrowserMigrationTool.CLI.Services;
using Spectre.Console;

namespace BrowserMigrationTool.CLI.Commands;

public class ValidateCommand : Command
{
    public ValidateCommand() : base("validate", "Validate export packages")
    {
        var packageOption = new Option<string>("--package", "Path to package file to validate") { IsRequired = true };
        var crossPlatformOption = new Option<bool>("--cross-platform", "Validate cross-platform compatibility");
        var detailsOption = new Option<bool>("--details", "Show detailed validation information");

        AddOption(packageOption);
        AddOption(crossPlatformOption);
        AddOption(detailsOption);

        this.SetHandler(ExecuteAsync, packageOption, crossPlatformOption, detailsOption);
    }

    private async Task ExecuteAsync(string package, bool crossPlatform, bool details)
    {
        if (!File.Exists(package))
        {
            AnsiConsole.MarkupLine($"[red]Error: Package file not found: {package}[/]");
            return;
        }

        var cliService = new CLIService();

        AnsiConsole.MarkupLine($"[blue]🔍 Validating package: {Path.GetFileName(package)}[/]");

        try
        {
            if (crossPlatform)
            {
                await ValidateCrossPlatformPackage(cliService, package, details);
            }
            else
            {
                await ValidateStandardPackage(cliService, package, details);
            }
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Validation error: {ex.Message}[/]");
        }
    }

    private async Task ValidateStandardPackage(CLIService cliService, string package, bool details)
    {
        var validation = await cliService.ValidatePackageAsync(package);
        
        // Basic validation results
        var basicTable = new Table()
            .AddColumn("[bold]Check[/]")
            .AddColumn("[bold]Result[/]")
            .AddColumn("[bold]Details[/]")
            .Border(TableBorder.Rounded);

        basicTable.AddRow("Package Format", validation.IsValid ? "[green]✓ Valid[/]" : "[red]✗ Invalid[/]", "ZIP archive structure");
        basicTable.AddRow("Browser Type", validation.BrowserType != "Unknown" ? "[green]✓[/]" : "[red]✗[/]", validation.BrowserType);
        basicTable.AddRow("Data Types", validation.SupportedDataTypes.Count > 0 ? "[green]✓[/]" : "[red]✗[/]", $"{validation.SupportedDataTypes.Count} types");
        basicTable.AddRow("File Size", "[blue]ℹ[/]", FormatFileSize(new FileInfo(package).Length));
        basicTable.AddRow("Encrypted", validation.IsEncrypted ? "[yellow]Yes[/]" : "[dim]No[/]", validation.IsEncrypted ? "Password required" : "Plain text");

        AnsiConsole.Write(new Panel(basicTable)
        {
            Header = new PanelHeader("📋 Package Validation"),
            Border = BoxBorder.Rounded,
            BorderStyle = validation.IsValid ? new Style(Color.Green) : new Style(Color.Red)
        });

        if (validation.Issues.Count > 0)
        {
            AnsiConsole.MarkupLine("\n[red]Issues found:[/]");
            foreach (var issue in validation.Issues)
            {
                AnsiConsole.MarkupLine($"[red]  • {issue}[/]");
            }
        }

        if (details && validation.IsValid)
        {
            // Show detailed information
            var detailsTable = new Table()
                .AddColumn("[bold]Data Type[/]")
                .AddColumn("[bold]Available[/]")
                .AddColumn("[bold]Estimated Items[/]")
                .Border(TableBorder.Rounded);

            foreach (var dataType in validation.SupportedDataTypes)
            {
                var itemCount = await cliService.EstimateDataTypeItemsAsync(package, dataType);
                detailsTable.AddRow(dataType, "[green]✓[/]", itemCount > 0 ? itemCount.ToString() : "[dim]Unknown[/]");
            }

            AnsiConsole.Write(new Panel(detailsTable)
            {
                Header = new PanelHeader("📊 Data Type Details"),
                Border = BoxBorder.Rounded
            });
        }

        // Final result
        if (validation.IsValid)
        {
            AnsiConsole.MarkupLine($"\n[green]✓ Package is valid and ready for import![/]");
        }
        else
        {
            AnsiConsole.MarkupLine($"\n[red]✗ Package validation failed. Cannot import this package.[/]");
        }
    }

    private async Task ValidateCrossPlatformPackage(CLIService cliService, string package, bool details)
    {
        var validation = await cliService.ValidateCrossPlatformPackageAsync(package);
        
        // Cross-platform validation results
        var crossPlatformTable = new Table()
            .AddColumn("[bold]Check[/]")
            .AddColumn("[bold]Result[/]")
            .AddColumn("[bold]Details[/]")
            .Border(TableBorder.Rounded);

        crossPlatformTable.AddRow("Cross-Platform Package", validation.IsCompatible ? "[green]✓ Compatible[/]" : "[red]✗ Incompatible[/]", "Metadata validation");
        crossPlatformTable.AddRow("Source Platform", validation.SourcePlatform != "Unknown" ? "[green]✓[/]" : "[red]✗[/]", validation.SourcePlatform);
        crossPlatformTable.AddRow("Target Platform", validation.TargetPlatform != "Unknown" ? "[green]✓[/]" : "[red]✗[/]", validation.TargetPlatform);
        crossPlatformTable.AddRow("Extension Compatibility", validation.CompatibleExtensions > 0 ? "[green]✓[/]" : "[yellow]○[/]", $"{validation.CompatibleExtensions} compatible");
        crossPlatformTable.AddRow("Preference Filtering", validation.FilteredPreferences.Count > 0 ? "[green]✓[/]" : "[dim]None[/]", $"{validation.FilteredPreferences.Count} filtered");

        AnsiConsole.Write(new Panel(crossPlatformTable)
        {
            Header = new PanelHeader("🌍 Cross-Platform Validation"),
            Border = BoxBorder.Rounded,
            BorderStyle = validation.IsCompatible ? new Style(Color.Green) : new Style(Color.Red)
        });

        if (validation.Warnings.Count > 0)
        {
            AnsiConsole.MarkupLine("\n[yellow]Warnings:[/]");
            foreach (var warning in validation.Warnings)
            {
                AnsiConsole.MarkupLine($"[yellow]  ⚠ {warning}[/]");
            }
        }

        if (validation.CompatibilityIssues.Count > 0)
        {
            AnsiConsole.MarkupLine("\n[red]Compatibility Issues:[/]");
            foreach (var issue in validation.CompatibilityIssues)
            {
                AnsiConsole.MarkupLine($"[red]  • {issue}[/]");
            }
        }

        if (details && validation.IsCompatible)
        {
            // Show extension compatibility details
            if (validation.ExtensionCompatibility.Count > 0)
            {
                var extensionTable = new Table()
                    .AddColumn("[bold]Extension[/]")
                    .AddColumn("[bold]Compatible[/]")
                    .AddColumn("[bold]Reason[/]")
                    .Border(TableBorder.Rounded);

                foreach (var ext in validation.ExtensionCompatibility.Take(10)) // Show first 10
                {
                    extensionTable.AddRow(
                        ext.Name,
                        ext.IsCrossPlatform ? "[green]✓[/]" : "[red]✗[/]",
                        ext.CompatibilityReason
                    );
                }

                AnsiConsole.Write(new Panel(extensionTable)
                {
                    Header = new PanelHeader("🧩 Extension Compatibility"),
                    Border = BoxBorder.Rounded
                });
            }

            // Show filtered preferences
            if (validation.FilteredPreferences.Count > 0)
            {
                AnsiConsole.MarkupLine("\n[blue]Filtered Preferences (sample):[/]");
                foreach (var pref in validation.FilteredPreferences.Take(5))
                {
                    AnsiConsole.MarkupLine($"[dim]  • {pref}[/]");
                }
                if (validation.FilteredPreferences.Count > 5)
                {
                    AnsiConsole.MarkupLine($"[dim]  ... and {validation.FilteredPreferences.Count - 5} more[/]");
                }
            }
        }

        // Final result
        if (validation.IsCompatible)
        {
            AnsiConsole.MarkupLine($"\n[green]✓ Package is compatible for cross-platform migration![/]");
            AnsiConsole.MarkupLine($"[green]Migration: {validation.SourcePlatform} → {validation.TargetPlatform}[/]");
        }
        else
        {
            AnsiConsole.MarkupLine($"\n[red]✗ Package is not compatible for cross-platform migration.[/]");
        }
    }

    private static string FormatFileSize(long bytes)
    {
        if (bytes == 0) return "0 B";
        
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