using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Spectre.Console;

namespace BrowserMigrationTool.CLI.Services;

/// <summary>
/// Automatically configures terminal environment for optimal experience
/// </summary>
public class TerminalAutoSetupService
{
    private bool _isConfigured = false;

    public void AutoConfigureTerminal()
    {
        if (_isConfigured) return;

        try
        {
            // Auto-configure UTF-8 encoding
            ConfigureEncoding();
            
            // Auto-detect and configure terminal capabilities
            ConfigureTerminalCapabilities();
            
            // Auto-configure console for emojis and colors
            ConfigureConsoleOutput();
            
            _isConfigured = true;
        }
        catch (Exception ex)
        {
            // Silently fall back to basic mode if auto-config fails
            AnsiConsole.MarkupLine($"[yellow]⚠️ Terminal auto-config warning: {ex.Message}[/]");
        }
    }

    private void ConfigureEncoding()
    {
        try
        {
            // Force UTF-8 encoding for cross-platform emoji support
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            
            // Windows-specific console improvements
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                ConfigureWindowsConsole();
            }
        }
        catch
        {
            // Fallback to default encoding if UTF-8 fails
        }
    }

    private void ConfigureWindowsConsole()
    {
        try
        {
            // Enable Windows Terminal features if available
            var stdout = GetStdHandle(-11);
            var mode = 0u;
            
            if (GetConsoleMode(stdout, out mode))
            {
                // Enable virtual terminal processing for ANSI support
                mode |= 0x0004; // ENABLE_VIRTUAL_TERMINAL_PROCESSING
                SetConsoleMode(stdout, mode);
            }
        }
        catch
        {
            // Ignore if Windows console API calls fail
        }
    }

    private void ConfigureTerminalCapabilities()
    {
        // Auto-detect terminal capabilities
        var terminalInfo = GetTerminalInfo();
        
        // Force modern terminal capabilities for better experience
        AnsiConsole.Profile.Capabilities.Ansi = true;
        AnsiConsole.Profile.Capabilities.Unicode = true; // Force emoji support
        
        // Set color system based on detection
        AnsiConsole.Profile.Capabilities.ColorSystem = terminalInfo.ColorDepth switch
        {
            >= 24 => ColorSystem.TrueColor,
            >= 8 => ColorSystem.EightBit,
            >= 4 => ColorSystem.Standard,
            _ => ColorSystem.EightBit // Force at least 8-bit colors
        };
        
        // Force interactive mode for better prompts
        AnsiConsole.Profile.Capabilities.Interactive = true;
    }

    private void ConfigureConsoleOutput()
    {
        // Set console title automatically
        try
        {
            Console.Title = "🦊 Browser Migration Tool v3.0";
        }
        catch
        {
            // Ignore if setting title fails (some terminals don't support it)
        }
    }

    private TerminalCapabilities GetTerminalInfo()
    {
        var capabilities = new TerminalCapabilities();
        
        // Detect terminal type
        var term = Environment.GetEnvironmentVariable("TERM");
        var termProgram = Environment.GetEnvironmentVariable("TERM_PROGRAM");
        var wtSession = Environment.GetEnvironmentVariable("WT_SESSION");
        
        // Windows Terminal detection
        if (!string.IsNullOrEmpty(wtSession) || termProgram == "Windows Terminal")
        {
            capabilities.IsWindowsTerminal = true;
            capabilities.SupportsAnsi = true;
            capabilities.SupportsColors = true;
            capabilities.SupportsEmojis = true;
            capabilities.ColorDepth = 24; // True color
        }
        // VS Code terminal
        else if (termProgram == "vscode")
        {
            capabilities.IsVSCodeTerminal = true;
            capabilities.SupportsAnsi = true;
            capabilities.SupportsColors = true;
            capabilities.SupportsEmojis = true;
            capabilities.ColorDepth = 24;
        }
        // Modern Linux terminals
        else if (term?.Contains("xterm") == true || term?.Contains("screen") == true)
        {
            capabilities.SupportsAnsi = true;
            capabilities.SupportsColors = true;
            capabilities.SupportsEmojis = true;
            capabilities.ColorDepth = 8;
        }
        // Basic fallback
        else
        {
            capabilities.SupportsAnsi = !Console.IsOutputRedirected;
            capabilities.SupportsColors = !Console.IsOutputRedirected;
            capabilities.SupportsEmojis = false; // Conservative fallback
            capabilities.ColorDepth = 4;
        }
        
        return capabilities;
    }

    public void ShowOptimalExperienceMessage()
    {
        var terminalInfo = GetTerminalInfo();
        
        if (!terminalInfo.IsOptimal)
        {
            var recommendations = new System.Collections.Generic.List<string>();
            
            if (!terminalInfo.IsWindowsTerminal && RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                recommendations.Add("💡 Install Windows Terminal for best experience");
            }
            
            if (!terminalInfo.SupportsEmojis)
            {
                recommendations.Add("💡 Use a font that supports emojis (Cascadia Code, Nerd Fonts)");
            }
            
            if (recommendations.Any())
            {
                AnsiConsole.MarkupLine("[dim]" + string.Join(" • ", recommendations) + "[/]");
            }
        }
    }

    // Windows API imports for console configuration
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GetStdHandle(int nStdHandle);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);

    private class TerminalCapabilities
    {
        public bool IsWindowsTerminal { get; set; }
        public bool IsVSCodeTerminal { get; set; }
        public bool SupportsAnsi { get; set; }
        public bool SupportsColors { get; set; }
        public bool SupportsEmojis { get; set; }
        public int ColorDepth { get; set; }
        
        public bool IsOptimal => (IsWindowsTerminal || IsVSCodeTerminal) && SupportsEmojis && ColorDepth >= 8;
    }
}