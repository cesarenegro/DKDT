using System.Diagnostics;

namespace DesktopDate.Services;

public sealed class RestartService
{
    public void Restart()
    {
        var executablePath = Environment.ProcessPath ?? throw new InvalidOperationException("Unable to resolve executable path.");
        Process.Start(new ProcessStartInfo(executablePath)
        {
            UseShellExecute = true,
        });
    }
}
