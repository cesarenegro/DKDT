using DesktopDate.Models;
using Microsoft.Win32;

namespace DesktopDate.Services;

public sealed class StartupService
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "DesktopDate";

    public bool IsEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, false);
        var currentValue = key?.GetValue(ValueName) as string;
        return string.Equals(currentValue, BuildCommandLine(), StringComparison.OrdinalIgnoreCase);
    }

    public OperationResult Enable()
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunKeyPath, true);
            key.SetValue(ValueName, BuildCommandLine());
            return IsEnabled() ? OperationResult.Success() : OperationResult.Failure("Startup registration could not be verified.");
        }
        catch (Exception exception)
        {
            return OperationResult.Failure(exception.Message);
        }
    }

    public OperationResult Disable()
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunKeyPath, true);
            if (key.GetValue(ValueName) is not null)
            {
                key.DeleteValue(ValueName, false);
            }

            return IsEnabled() ? OperationResult.Failure("Startup entry is still present after removal.") : OperationResult.Success();
        }
        catch (Exception exception)
        {
            return OperationResult.Failure(exception.Message);
        }
    }

    private static string BuildCommandLine()
    {
        var executablePath = Environment.ProcessPath ?? throw new InvalidOperationException("Unable to resolve executable path.");
        return $"\"{executablePath}\" --autostart";
    }
}
