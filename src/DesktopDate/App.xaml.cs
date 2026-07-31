using System.Windows;
using DesktopDate.Models;
using DesktopDate.Services;
using DesktopDate.ViewModels;
using DesktopDate.Views;

namespace DesktopDate;

public partial class App : System.Windows.Application
{
    private LoggingService? _loggingService;
    private SettingsService? _settingsService;
    private StartupService? _startupService;
    private MonitorService? _monitorService;
    private WindowInteractionService? _windowInteractionService;
    private DesktopHostService? _desktopHostService;
    private RestartService? _restartService;
    private SingleInstanceService? _singleInstanceService;
    private ClockService? _clockService;
    private WidgetViewModel? _widgetViewModel;
    private WidgetWindow? _widgetWindow;
    private TrayIconService? _trayIconService;
    private SettingsWindow? _settingsWindow;
    private AppSettings? _settings;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;
        ConfigureExceptionHandling();

        _loggingService = new LoggingService();
        _settingsService = new SettingsService(_loggingService);
        _startupService = new StartupService();
        _monitorService = new MonitorService();
        _windowInteractionService = new WindowInteractionService();
        _desktopHostService = new DesktopHostService(_loggingService);
        _restartService = new RestartService();
        _singleInstanceService = new SingleInstanceService(_loggingService);
        _clockService = new ClockService(_loggingService);

        if (!_singleInstanceService.TryAcquirePrimaryInstance())
        {
            _singleInstanceService.SignalPrimaryInstance();
            Shutdown(0);
            return;
        }

        _singleInstanceService.ActivationRequested += (_, _) => Dispatcher.Invoke(OpenSettingsWindow);
        _settings = _settingsService.Load();
        SyncStartupSetting();
        _widgetViewModel = new WidgetViewModel(_settings);
        _widgetWindow = new WidgetWindow(_widgetViewModel, _windowInteractionService, _monitorService, _settingsService, _loggingService, _settings);
        _widgetWindow.PositionCommitted += OnWidgetPositionCommitted;
        _widgetWindow.Show();
        _settings.HostMode = _desktopHostService.ApplyHost(_widgetWindow, _settings.HostMode);

        if (!_settings.IsVisible || (e.Args.Contains("--autostart", StringComparer.OrdinalIgnoreCase) && _settings.LaunchHidden))
        {
            _widgetWindow.Hide();
        }

        _clockService.Tick += (_, now) => Dispatcher.Invoke(() => _widgetViewModel.UpdateTime(now));
        _clockService.Start(_settings.ShowSeconds);
        CreateTrayIcon();
        ApplySettings(_settings, saveSettings: false, updateStartup: false);
        _loggingService.Info("Application startup completed.");
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _loggingService?.Info("Application shutdown.");
        _trayIconService?.Dispose();
        _clockService?.Dispose();
        _singleInstanceService?.Dispose();
        base.OnExit(e);
    }

    private void ConfigureExceptionHandling()
    {
        DispatcherUnhandledException += (_, args) =>
        {
            _loggingService?.Error("Dispatcher unhandled exception.", args.Exception);
            System.Windows.MessageBox.Show("DesktopDate encountered an unexpected error and will close.", "DesktopDate", MessageBoxButton.OK, MessageBoxImage.Error);
            args.Handled = true;
            Shutdown(1);
        };

        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception exception)
            {
                _loggingService?.Error("Unhandled exception.", exception);
            }
        };
    }

    private void CreateTrayIcon()
    {
        _trayIconService = new TrayIconService(
            onEditPosition: () => Dispatcher.Invoke(() => SetEditMode(true)),
            onLockPosition: () => Dispatcher.Invoke(LockPosition),
            onSettings: () => Dispatcher.Invoke(OpenSettingsWindow),
            onShowHide: () => Dispatcher.Invoke(ToggleVisibility),
            onToggleStartup: isEnabled => Dispatcher.Invoke(() => ToggleStartup(isEnabled)),
            onRestart: () => Dispatcher.Invoke(RestartApplication),
            onAbout: () => Dispatcher.Invoke(ShowAbout),
            onExit: () => Dispatcher.Invoke(() => Shutdown(0)));
        _trayIconService.SetStartupChecked(_startupService!.IsEnabled());
        _trayIconService.Update(_settings!);
    }

    private void SetEditMode(bool enabled)
    {
        if (_widgetWindow is null || _settings is null)
        {
            return;
        }

        _settings.IsVisible = true;
        if (!_widgetWindow.IsVisible)
        {
            _widgetWindow.Show();
        }

        _settings.IsLocked = !enabled;
        _widgetWindow.SetEditMode(enabled);
        _widgetWindow.Activate();
        _trayIconService?.Update(_settings);
        _settingsService?.Save(_settings);
    }

    private void LockPosition()
    {
        if (_widgetWindow is null || _settings is null)
        {
            return;
        }

        _settings.IsLocked = true;
        _widgetWindow.SetEditMode(false);
        _settings = _monitorService!.CapturePositionFromWindow(_settings, _widgetWindow);
        _settingsService!.Save(_settings);
        _widgetViewModel!.ApplySettings(_settings);
        _trayIconService?.Update(_settings);
    }

    private void ToggleVisibility()
    {
        if (_widgetWindow is null || _settings is null)
        {
            return;
        }

        if (_widgetWindow.IsVisible)
        {
            _widgetWindow.Hide();
            _settings.IsVisible = false;
        }
        else
        {
            _widgetWindow.Show();
            _settings.IsVisible = true;
            _widgetWindow.ApplyPosition();
        }

        _settingsService!.Save(_settings);
        _trayIconService?.Update(_settings);
    }

    private void ToggleStartup(bool enable)
    {
        if (_settings is null || _startupService is null)
        {
            return;
        }

        var result = enable ? _startupService.Enable() : _startupService.Disable();
        if (!result.Succeeded)
        {
            _trayIconService?.ShowNotification("DesktopDate", result.Message);
        }

        _settings.StartWithWindows = _startupService.IsEnabled();
        _settingsService!.Save(_settings);
        _trayIconService?.SetStartupChecked(_settings.StartWithWindows);
    }

    private void OpenSettingsWindow()
    {
        if (_settings is null || _widgetWindow is null)
        {
            return;
        }

        if (_settingsWindow is not null)
        {
            _settingsWindow.Show();
            _settingsWindow.Activate();
            return;
        }

        var settingsViewModel = new SettingsViewModel(_settings, _monitorService!.GetMonitors().Select(monitor => monitor.DeviceName));
        settingsViewModel.SettingsChanged += (_, draftSettings) => ApplySettings(draftSettings, saveSettings: false, updateStartup: true);
        _settingsWindow = new SettingsWindow(settingsViewModel, _settings);
        _settingsWindow.Owner = _widgetWindow;
        _settingsWindow.SaveRequested += (_, savedSettings) =>
        {
            ApplySettings(savedSettings, saveSettings: true, updateStartup: true);
            _settingsWindow = null;
        };
        _settingsWindow.CancelRestoreRequested += (_, originalSettings) =>
        {
            ApplySettings(originalSettings, saveSettings: false, updateStartup: true);
            _settingsWindow = null;
        };
        _settingsWindow.ResetRequested += (_, _) =>
        {
            var defaults = _settingsService!.Normalize(new AppSettings());
            settingsViewModel.Replace(defaults);
            ApplySettings(defaults, saveSettings: false, updateStartup: true);
        };
        _settingsWindow.EditPositionRequested += (_, _) => SetEditMode(true);
        _settingsWindow.Closed += (_, _) => _settingsWindow = null;
        _settingsWindow.Show();
        _settingsWindow.Activate();
    }

    private void ApplySettings(AppSettings settings, bool saveSettings, bool updateStartup)
    {
        if (_widgetWindow is null || _widgetViewModel is null || _settingsService is null || _startupService is null || _clockService is null)
        {
            return;
        }

        _settings = _settingsService.Normalize(settings.Clone());
        _widgetViewModel.ApplySettings(_settings);
        _widgetWindow.ApplySettings(_settings);
        if (_settings.IsVisible && !_widgetWindow.IsVisible)
        {
            _widgetWindow.Show();
        }
        else if (!_settings.IsVisible && _widgetWindow.IsVisible)
        {
            _widgetWindow.Hide();
        }

        _clockService.Start(_settings.ShowSeconds);
        if (updateStartup)
        {
            SyncStartupSetting();
        }

        if (saveSettings)
        {
            _settingsService.Save(_settings);
        }

        _trayIconService?.SetStartupChecked(_startupService.IsEnabled());
        _trayIconService?.Update(_settings);
    }

    private void SyncStartupSetting()
    {
        if (_settings is null || _startupService is null)
        {
            return;
        }

        if (_settings.StartWithWindows != _startupService.IsEnabled())
        {
            var result = _settings.StartWithWindows ? _startupService.Enable() : _startupService.Disable();
            if (!result.Succeeded)
            {
                _loggingService?.Error($"Startup registration synchronization failed: {result.Message}");
            }

            _settings.StartWithWindows = _startupService.IsEnabled();
        }
    }

    private void RestartApplication()
    {
        _restartService?.Restart();
        Shutdown(0);
    }

    private void ShowAbout()
    {
        var about = new AboutWindow
        {
            Owner = _settingsWindow is not null ? _settingsWindow : _widgetWindow,
        };
        about.ShowDialog();
    }

    private void OnWidgetPositionCommitted(object? sender, AppSettings updatedSettings)
    {
        _settings = updatedSettings.Clone();
        _widgetViewModel?.ApplySettings(_settings);
        _trayIconService?.Update(_settings);
    }
}
