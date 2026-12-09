using System;
using System.CommandLine;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using BrowserMigrationTool.CLI.Commands;
using BrowserMigrationTool.CLI.Configuration;
using BrowserMigrationTool.CLI.Services;
using Spectre.Console;

namespace BrowserMigrationTool.CLI;

class Program
{
    static async Task<int> Main(string[] args)
    {
        // Auto-configure terminal for optimal experience
        var terminalSetup = new TerminalAutoSetupService();
        terminalSetup.AutoConfigureTerminal();

        // Determine configuration mode
        var configMode = DetermineConfigurationMode(args);
        var config = ToolConfiguration.Load(configMode);
        
        // Check for GUI mode first
        var useTerminalGui = Environment.GetEnvironmentVariable("BMTOOL_UI")?.ToLower() == "gui" ||
                           config.ToolMode?.ToLower() == "gui" ||
                           Array.Exists(args, arg => arg == "--gui");

        // Force Spectre.Console mode if emoji support is requested
        var forceSpectreMode = Environment.GetEnvironmentVariable("BMTOOL_UI")?.ToLower() == "spectre" ||
                              config.DefaultUI?.ToLower() == "spectre" ||
                              Array.Exists(args, arg => arg == "--spectre") ||
                              Array.Exists(args, arg => arg == "--emoji");

        if (useTerminalGui && !forceSpectreMode)
        {
            // Use Terminal.Gui for desktop-like experience
            var cliService = new CLIService();
            var terminalGuiService = new TerminalGuiService(cliService, config);
            terminalGuiService.Run();
            return 0;
        }

        // If no arguments provided, run interactive UI (prefer Spectre.Console)
        if (args.Length == 0 || forceSpectreMode)
        {
            var cliService = new CLIService();
            var spectreUIService = new SpectreUIService(cliService, config);
            await spectreUIService.ShowMainMenuAsync();
            return 0;
        }

        // Show welcome banner for command-line usage
        ShowWelcomeBanner(config);
        
        // Show terminal optimization tips if needed (non-intrusive)
        terminalSetup.ShowOptimalExperienceMessage();
        
        // Create root command with configuration-aware description
        var rootCommand = new RootCommand($"{config.ToolName} - {config.ToolDescription}")
        {
            new WelcomeCommand(),
            new ExportCommand(),
            new ImportCommand(),
            new ListCommand(),
            new ValidateCommand(),
            new CrossPlatformCommand()
        };

        // Add global options
        rootCommand.AddGlobalOption(new Option<bool>("--verbose", "Enable verbose output"));
        rootCommand.AddGlobalOption(new Option<bool>("--quiet", "Suppress non-essential output"));
        rootCommand.AddGlobalOption(new Option<bool>("--wizard", "Launch interactive wizard"));
        rootCommand.AddGlobalOption(new Option<bool>("--gui", "Use Terminal.Gui interface"));

        // Add configuration command
        var configCommand = new Command("config", "Configure tool settings");
        configCommand.SetHandler(async () =>
        {
            var cliService = new CLIService();
            var spectreUIService = new SpectreUIService(cliService, config);
            await spectreUIService.ShowMainMenuAsync();
        });
        rootCommand.Add(configCommand);

        // Add GUI command
        var guiCommand = new Command("gui", "Launch Terminal.Gui interface");
        guiCommand.SetHandler(() =>
        {
            var cliService = new CLIService();
            var terminalGuiService = new TerminalGuiService(cliService, config);
            terminalGuiService.Run();
        });
        rootCommand.Add(guiCommand);

        return await rootCommand.InvokeAsync(args);
    }

    private static void ShowWelcomeBanner(ToolConfiguration config)
    {
        var panel = new Panel(new Markup(
            $"[bold {config.Branding.PrimaryColor}]{config.ToolName}[/]\n" +
            $"[dim]{config.Branding.WelcomeSubtitle}[/]\n\n" +
            $"[green]Mode:[/] {config.ToolMode}\n" +
            $"[green]Platform:[/] {GetPlatformInfo()}\n" +
            $"[green]Runtime:[/] .NET {Environment.Version}\n" +
            $"[green]Version:[/] 3.0.0\n\n" +
            "[yellow]Usage:[/] bmtool [command] [options]\n" +
            "[yellow]Interactive:[/] bmtool (no arguments)\n" +
            "[yellow]GUI Mode:[/] bmtool --gui\n" +
            "[yellow]Help:[/] bmtool --help"))
        {
            Header = new PanelHeader($"{config.Branding.BrowserEmoji} Welcome"),
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Blue)
        };

        AnsiConsole.Write(panel);
        AnsiConsole.WriteLine();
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

    private static string? DetermineConfigurationMode(string[] args)
    {
        // Check for explicit mode arguments
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--mode" && i + 1 < args.Length)
            {
                return args[i + 1].ToLower();
            }
            if (args[i] == "--firefox")
            {
                return "firefox";
            }
            if (args[i] == "--universal")
            {
                return "universal";
            }
        }

        // Check if Firefox-specific executable name
        var executableName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
        if (executableName?.ToLower().Contains("firefox") == true)
        {
            return "firefox";
        }

        // Default to universal mode
        return null;
    }
}