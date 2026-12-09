using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Spectre.Console;

namespace BrowserMigrationTool.CLI.Services;

/// <summary>
/// Fully automated CLI service with no user prompts
/// </summary>
public class AutomatedCLIService
{
    private readonly CLIService _cliService;
    private readonly TerminalAutoSetupService _terminalSetup;

    public AutomatedCLIService()
    {
        _cliService = new CLIService();
        _terminalSetup = new TerminalAutoSetupService();
    }

    public async Task<int> RunAutomatedExportAsync(string[] args)
    {
        _terminalSetup.AutoConfigureTerminal();
        
        try
        {
            // Parse arguments automatically
            var options = ParseExportArguments(args);
            
            // Show progress without prompts
            return await AnsiConsole.Progress()
                .StartAsync(async ctx =>
                {
                    var task = ctx.AddTask("[green]Exporting Firefox profile...[/]");
                    
                    var result = await _cliService.ExportProfileAsync(options, progress =>
                    {
                        task.Value = progress;
                    });
                    
                    if (result.Success)
                    {
                        AnsiConsole.MarkupLine($"[green]✅ Export completed: {result.FilePath}[/]");
                        return 0;
                    }
                    else
                    {
                        AnsiConsole.MarkupLine($"[red]❌ Export failed: {string.Join(", ", result.Errors)}[/]");
                        return 1;
                    }
                });
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]❌ Error: {ex.Message}[/]");
            return 1;
        }
    }

    public async Task<int> RunAutomatedImportAsync(string[] args)
    {
        _terminalSetup.AutoConfigureTerminal();
        
        try
        {
            var packagePath = ParseImportArguments(args);
            
            return await AnsiConsole.Progress()
                .StartAsync(async ctx =>
                {
                    var task = ctx.AddTask("[blue]Importing Firefox profile...[/]");
                    
                    var importOptions = new ImportOptions
                    {
                        PackagePath = packagePath,
                        TargetBrowser = "Firefox",
                        TargetProfile = "default"
                    };
                    
                    var result = await _cliService.ImportProfileAsync(importOptions, progress =>
                    {
                        task.Value = progress;
                    });
                    
                    if (result.Success)
                    {
                        AnsiConsole.MarkupLine($"[green]✅ Import completed successfully[/]");
                        return 0;
                    }
                    else
                    {
                        AnsiConsole.MarkupLine($"[red]❌ Import failed: {string.Join(", ", result.Errors)}[/]");
                        return 1;
                    }
                });
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]❌ Error: {ex.Message}[/]");
            return 1;
        }
    }

    public async Task<int> RunAutomatedValidationAsync(string[] args)
    {
        _terminalSetup.AutoConfigureTerminal();
        
        try
        {
            var packagePath = ParseValidationArguments(args);
            
            AnsiConsole.Status()
                .Start("Validating package...", ctx =>
                {
                    var result = _cliService.ValidatePackageAsync(packagePath).Result;
                    
                    if (result.IsValid)
                    {
                        AnsiConsole.MarkupLine($"[green]✅ Package is valid[/]");
                        AnsiConsole.MarkupLine($"[dim]Browser: {result.BrowserType}[/]");
                        AnsiConsole.MarkupLine($"[dim]Encrypted: {(result.IsEncrypted ? "Yes" : "No")}[/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine($"[red]❌ Package validation failed[/]");
                        foreach (var issue in result.Issues)
                        {
                            AnsiConsole.MarkupLine($"[red]  • {issue}[/]");
                        }
                    }
                });
            
            return 0;
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]❌ Error: {ex.Message}[/]");
            return 1;
        }
    }

    public async Task<int> RunAutomatedListAsync()
    {
        _terminalSetup.AutoConfigureTerminal();
        
        try
        {
            var profiles = await _cliService.GetBrowserProfilesAsync("Firefox");
            
            if (!profiles.Any())
            {
                AnsiConsole.MarkupLine("[yellow]⚠️ No Firefox profiles found[/]");
                return 1;
            }
            
            var table = new Table();
            table.AddColumn("Profile Name");
            table.AddColumn("Path");
            table.AddColumn("Size");
            
            foreach (var profile in profiles)
            {
                var size = GetProfileSize(profile.Path);
                table.AddRow(profile.Name, profile.Path, FormatFileSize(size));
            }
            
            AnsiConsole.Write(table);
            return 0;
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]❌ Error: {ex.Message}[/]");
            return 1;
        }
    }

    private ExportOptions ParseExportArguments(string[] args)
    {
        var options = new ExportOptions
        {
            Browser = "Firefox",
            OutputPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            DataTypes = new List<string> { "Bookmarks", "Passwords", "Cookies", "History", "Extensions" },
            TargetPlatform = "Linux"
        };
        
        // Parse command line arguments
        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i].ToLower())
            {
                case "--profile":
                case "-p":
                    if (i + 1 < args.Length) options.Profile = args[++i];
                    break;
                case "--output":
                case "-o":
                    if (i + 1 < args.Length) options.OutputPath = args[++i];
                    break;
                case "--target":
                case "-t":
                    if (i + 1 < args.Length) options.TargetPlatform = args[++i];
                    break;
            }
        }
        
        return options;
    }

    private string ParseImportArguments(string[] args)
    {
        for (int i = 0; i < args.Length; i++)
        {
            if ((args[i] == "--package" || args[i] == "-p") && i + 1 < args.Length)
            {
                return args[i + 1];
            }
        }
        
        throw new ArgumentException("Package path is required. Use --package <path>");
    }

    private string ParseValidationArguments(string[] args)
    {
        for (int i = 0; i < args.Length; i++)
        {
            if ((args[i] == "--package" || args[i] == "-p") && i + 1 < args.Length)
            {
                return args[i + 1];
            }
        }
        
        throw new ArgumentException("Package path is required. Use --package <path>");
    }

    private long GetProfileSize(string profilePath)
    {
        try
        {
            if (!Directory.Exists(profilePath)) return 0;
            return new DirectoryInfo(profilePath).EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length);
        }
        catch
        {
            return 0;
        }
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
}