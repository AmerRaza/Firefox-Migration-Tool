using System;
using System.CommandLine;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Spectre.Console;

namespace BrowserMigrationTool.CLI.Commands;

public class WelcomeCommand : Command
{
    public WelcomeCommand() : base("welcome", "Show welcome information and available features")
    {
        this.SetHandler(ExecuteAsync);
    }

    private async Task ExecuteAsync()
    {
        // Platform Information
        var platformTable = new Table()
            .AddColumn("[bold]Property[/]")
            .AddColumn("[bold]Value[/]")
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Blue);

        platformTable.AddRow("Operating System", GetPlatformInfo());
        platformTable.AddRow("Runtime", $".NET {Environment.Version}");
        platformTable.AddRow("Architecture", RuntimeInformation.ProcessArchitecture.ToString());
        platformTable.AddRow("Cross-Platform", "[green]✓ Windows, macOS, Linux[/]");

        AnsiConsole.Write(new Panel(platformTable)
        {
            Header = new PanelHeader("🖥️ Platform Information"),
            Border = BoxBorder.Rounded
        });

        AnsiConsole.WriteLine();

        // Features
        var featuresTable = new Table()
            .AddColumn("[bold]Browser[/]")
            .AddColumn("[bold]Export[/]")
            .AddColumn("[bold]Import[/]")
            .AddColumn("[bold]Cross-Platform[/]")
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Green);

        featuresTable.AddRow("🦊 Firefox", "[green]✓[/]", "[green]✓[/]", "[green]✓[/]");
        featuresTable.AddRow("🌐 Chrome", "[green]✓[/]", "[green]✓[/]", "[yellow]○[/]");
        featuresTable.AddRow("🔷 Edge", "[green]✓[/]", "[green]✓[/]", "[yellow]○[/]");
        featuresTable.AddRow("🦁 Brave", "[green]✓[/]", "[green]✓[/]", "[yellow]○[/]");

        AnsiConsole.Write(new Panel(featuresTable)
        {
            Header = new PanelHeader("🚀 Supported Browsers"),
            Border = BoxBorder.Rounded
        });

        AnsiConsole.WriteLine();

        // Quick Start
        var quickStart = new Panel(new Markup(
            "[bold yellow]Quick Start Commands:[/]\n\n" +
            "[cyan]bmtool export[/] - Start export wizard\n" +
            "[cyan]bmtool import[/] - Start import wizard\n" +
            "[cyan]bmtool list[/] - List available browsers and profiles\n" +
            "[cyan]bmtool cross-platform[/] - Cross-platform migration wizard\n\n" +
            "[bold]Examples:[/]\n" +
            "[dim]bmtool export --browser firefox --profile default[/]\n" +
            "[dim]bmtool import --package firefox-export.zip[/]\n" +
            "[dim]bmtool cross-platform --source linux --target windows[/]"))
        {
            Header = new PanelHeader("⚡ Quick Start"),
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Yellow)
        };

        AnsiConsole.Write(quickStart);
    }

    private static string GetPlatformInfo()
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