using System;
using System.CommandLine;
using System.Linq;
using System.Threading.Tasks;
using BrowserMigrationTool.CLI.Services;
using Spectre.Console;

namespace BrowserMigrationTool.CLI.Commands;

public class ListCommand : Command
{
    public ListCommand() : base("list", "List available browsers and profiles")
    {
        var browserOption = new Option<string?>("--browser", "Show profiles for specific browser");
        var detailsOption = new Option<bool>("--details", "Show detailed information");

        AddOption(browserOption);
        AddOption(detailsOption);

        this.SetHandler(ExecuteAsync, browserOption, detailsOption);
    }

    private async Task ExecuteAsync(string? browser, bool details)
    {
        var cliService = new CLIService();

        if (!string.IsNullOrEmpty(browser))
        {
            await ShowBrowserProfiles(cliService, browser, details);
        }
        else
        {
            await ShowAllBrowsers(cliService, details);
        }
    }

    private async Task ShowAllBrowsers(CLIService cliService, bool details)
    {
        AnsiConsole.MarkupLine("[blue]🔍 Scanning for installed browsers...[/]");

        var browsers = await cliService.GetAvailableBrowsersAsync();
        
        if (browsers.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]No browsers found on this system.[/]");
            return;
        }

        var table = new Table()
            .AddColumn("[bold]Browser[/]")
            .AddColumn("[bold]Profiles[/]")
            .AddColumn("[bold]Cross-Platform[/]");

        if (details)
        {
            table.AddColumn("[bold]Path[/]");
            table.AddColumn("[bold]Version[/]");
        }

        table.Border(TableBorder.Rounded)
             .BorderColor(Color.Blue);

        foreach (var browserName in browsers)
        {
            var profiles = await cliService.GetBrowserProfilesAsync(browserName);
            var crossPlatform = browserName.ToLower().Contains("firefox") ? "[green]✓[/]" : "[yellow]○[/]";
            
            if (details)
            {
                var browserInfo = await cliService.GetBrowserInfoAsync(browserName);
                table.AddRow(
                    $"🦊 {browserName}",
                    profiles.Count.ToString(),
                    crossPlatform,
                    browserInfo.Path ?? "[dim]Unknown[/]",
                    browserInfo.Version ?? "[dim]Unknown[/]"
                );
            }
            else
            {
                table.AddRow(
                    $"🦊 {browserName}",
                    profiles.Count.ToString(),
                    crossPlatform
                );
            }
        }

        AnsiConsole.Write(new Panel(table)
        {
            Header = new PanelHeader("🌐 Installed Browsers"),
            Border = BoxBorder.Rounded
        });

        // Show legend
        AnsiConsole.MarkupLine("\n[dim]Legend:[/]");
        AnsiConsole.MarkupLine("[green]✓[/] [dim]Full cross-platform support[/]");
        AnsiConsole.MarkupLine("[yellow]○[/] [dim]Limited cross-platform support[/]");
    }

    private async Task ShowBrowserProfiles(CLIService cliService, string browser, bool details)
    {
        AnsiConsole.MarkupLine($"[blue]📋 Profiles for {browser}...[/]");

        var profiles = await cliService.GetBrowserProfilesAsync(browser);
        
        if (profiles.Count == 0)
        {
            AnsiConsole.MarkupLine($"[red]No profiles found for {browser}.[/]");
            return;
        }

        var table = new Table()
            .AddColumn("[bold]Profile[/]")
            .AddColumn("[bold]Email[/]")
            .AddColumn("[bold]Size[/]");

        if (details)
        {
            table.AddColumn("[bold]Path[/]")
                 .AddColumn("[bold]Last Used[/]")
                 .AddColumn("[bold]Data Types[/]");
        }

        table.Border(TableBorder.Rounded)
             .BorderColor(Color.Green);

        foreach (var profile in profiles)
        {
            var size = await cliService.GetProfileSizeAsync(profile.Path);
            var sizeFormatted = FormatFileSize(size);
            
            if (details)
            {
                var lastUsed = await cliService.GetProfileLastUsedAsync(profile.Path);
                var dataTypes = await cliService.GetAvailableDataTypesAsync(profile.Path);
                
                table.AddRow(
                    profile.Name,
                    profile.Email ?? "[dim]None[/]",
                    sizeFormatted,
                    profile.Path,
                    lastUsed?.ToString("yyyy-MM-dd") ?? "[dim]Unknown[/]",
                    string.Join(", ", dataTypes.Take(3)) + (dataTypes.Count > 3 ? "..." : "")
                );
            }
            else
            {
                table.AddRow(
                    profile.Name,
                    profile.Email ?? "[dim]None[/]",
                    sizeFormatted
                );
            }
        }

        AnsiConsole.Write(new Panel(table)
        {
            Header = new PanelHeader($"📁 {browser} Profiles"),
            Border = BoxBorder.Rounded
        });

        AnsiConsole.MarkupLine($"\n[dim]Total profiles: {profiles.Count}[/]");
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