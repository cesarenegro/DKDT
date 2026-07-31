using System.IO;
using System.Text;

namespace DesktopDate.Services;

public sealed class LoggingService
{
    private readonly string _logsDirectory;
    private readonly object _sync = new();
    private readonly string _activeLogPath;

    public LoggingService(string? baseDirectory = null)
    {
        var root = baseDirectory ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DesktopDate");
        _logsDirectory = Path.Combine(root, "logs");
        EnsureWritableDirectory(ref root);
        _logsDirectory = Path.Combine(root, "logs");
        Directory.CreateDirectory(_logsDirectory);
        RotateIfNeeded();
        _activeLogPath = Path.Combine(_logsDirectory, $"{DateTime.Now:yyyyMMdd-HHmmss}.log");
    }

    public void Info(string message) => Write("INFO", message);

    public void Error(string message, Exception? exception = null)
    {
        var fullMessage = exception is null ? message : $"{message}{Environment.NewLine}{exception}";
        Write("ERROR", fullMessage);
    }

    private void Write(string level, string message)
    {
        lock (_sync)
        {
            Directory.CreateDirectory(_logsDirectory);
            File.AppendAllText(_activeLogPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {level} {message}{Environment.NewLine}", Encoding.UTF8);
        }
    }

    private void RotateIfNeeded()
    {
        var files = Directory.GetFiles(_logsDirectory, "*.log")
            .Select(path => new FileInfo(path))
            .OrderByDescending(file => file.CreationTimeUtc)
            .ToList();

        foreach (var extra in files.Skip(5))
        {
            extra.Delete();
        }

        foreach (var oversized in files.Where(file => file.Length > 1024 * 1024))
        {
            oversized.Delete();
        }
    }

    private void EnsureWritableDirectory(ref string root)
    {
        try
        {
            Directory.CreateDirectory(Path.Combine(root, "logs"));
        }
        catch (UnauthorizedAccessException)
        {
            root = Path.Combine(Path.GetTempPath(), "DesktopDate");
            Directory.CreateDirectory(Path.Combine(root, "logs"));
        }
    }
}
