using Microsoft.Win32;

namespace DesktopDate.Services;

public sealed class ClockService : IDisposable
{
    private readonly LoggingService _loggingService;
    private readonly Lock _sync = new();
    private System.Threading.Timer? _timer;
    private bool _showSeconds;

    public ClockService(LoggingService loggingService)
    {
        _loggingService = loggingService;
        SystemEvents.TimeChanged += HandleSystemTimeChanged;
        SystemEvents.PowerModeChanged += HandlePowerModeChanged;
        SystemEvents.UserPreferenceChanged += HandleUserPreferenceChanged;
    }

    public event EventHandler<DateTime>? Tick;

    public void Start(bool showSeconds)
    {
        lock (_sync)
        {
            _showSeconds = showSeconds;
            Reschedule();
        }
    }

    public void Refresh()
    {
        Tick?.Invoke(this, DateTime.Now);
        lock (_sync)
        {
            Reschedule();
        }
    }

    public void Dispose()
    {
        SystemEvents.TimeChanged -= HandleSystemTimeChanged;
        SystemEvents.PowerModeChanged -= HandlePowerModeChanged;
        SystemEvents.UserPreferenceChanged -= HandleUserPreferenceChanged;
        lock (_sync)
        {
            _timer?.Dispose();
            _timer = null;
        }
    }

    private void HandleSystemTimeChanged(object? sender, EventArgs e)
    {
        _loggingService.Info("System time or timezone changed. Refreshing clock.");
        Refresh();
    }

    private void HandlePowerModeChanged(object? sender, PowerModeChangedEventArgs e)
    {
        if (e.Mode == PowerModes.Resume)
        {
            _loggingService.Info("System resumed from sleep. Refreshing clock.");
            Refresh();
        }
    }

    private void HandleUserPreferenceChanged(object? sender, UserPreferenceChangedEventArgs e)
    {
        if (e.Category == UserPreferenceCategory.Locale)
        {
            _loggingService.Info("Locale changed. Refreshing clock.");
            Refresh();
        }
    }

    private void Reschedule()
    {
        _timer?.Dispose();
        var now = DateTime.Now;
        var next = _showSeconds
            ? now.AddSeconds(1).AddMilliseconds(-now.Millisecond)
            : now.AddMinutes(1).AddSeconds(-now.Second).AddMilliseconds(-now.Millisecond);
        var due = next - now;
        if (due < TimeSpan.FromMilliseconds(100))
        {
            due = TimeSpan.FromMilliseconds(100);
        }

        _timer = new System.Threading.Timer(_ =>
        {
            Tick?.Invoke(this, DateTime.Now);
            lock (_sync)
            {
                Reschedule();
            }
        }, null, due, Timeout.InfiniteTimeSpan);
    }
}
