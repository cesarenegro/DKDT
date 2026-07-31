using System.Windows;
using System.Windows.Input;
using DesktopDate.Models;
using DesktopDate.Services;
using DesktopDate.ViewModels;

namespace DesktopDate.Views;

public partial class WidgetWindow : Window
{
    private readonly WindowInteractionService _windowInteractionService;
    private readonly MonitorService _monitorService;
    private readonly SettingsService _settingsService;
    private readonly LoggingService _loggingService;
    private readonly WidgetViewModel _viewModel;
    private nint _handle;
    private bool _dragEnabled;
    private AppSettings _settings;

    public WidgetWindow(
        WidgetViewModel viewModel,
        WindowInteractionService windowInteractionService,
        MonitorService monitorService,
        SettingsService settingsService,
        LoggingService loggingService,
        AppSettings settings)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _windowInteractionService = windowInteractionService;
        _monitorService = monitorService;
        _settingsService = settingsService;
        _loggingService = loggingService;
        _settings = settings.Clone();
        DataContext = _viewModel;
        SourceInitialized += OnSourceInitialized;
        Loaded += OnLoaded;
        MouseLeftButtonDown += OnMouseLeftButtonDown;
        MouseLeftButtonUp += OnMouseLeftButtonUp;
    }

    public event EventHandler<AppSettings>? PositionCommitted;

    public void ApplySettings(AppSettings settings)
    {
        _settings = settings.Clone();
        _viewModel.ApplySettings(_settings);
        ApplyInteractionMode();
        ApplyPosition();
    }

    public void SetEditMode(bool enabled)
    {
        _settings.IsLocked = !enabled;
        _dragEnabled = enabled;
        _viewModel.SetEditMode(enabled);
        ApplyInteractionMode();
    }

    public void ApplyPosition()
    {
        var currentSize = new System.Windows.Size(
            Math.Max(ActualWidth, Width > 0 ? Width : 1),
            Math.Max(ActualHeight, Height > 0 ? Height : 1));
        var (x, y, monitorDeviceName, dpiScale) = _monitorService.ClampPosition(_settings, currentSize);
        Left = x;
        Top = y;
        _settings.MonitorDeviceName = monitorDeviceName;
        _settings.DpiScale = dpiScale;
    }

    private void OnSourceInitialized(object? sender, EventArgs e)
    {
        _handle = _windowInteractionService.GetHandle(this);
        _windowInteractionService.HideFromAltTab(_handle);
        ApplyInteractionMode();
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        ApplyPosition();
    }

    private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (!_dragEnabled || e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        try
        {
            DragMove();
        }
        catch (InvalidOperationException exception)
        {
            _loggingService.Error("DragMove failed.", exception);
        }
    }

    private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (!_dragEnabled)
        {
            return;
        }

        _settings = _monitorService.CapturePositionFromWindow(_settings, this);
        _settingsService.Save(_settings);
        PositionCommitted?.Invoke(this, _settings.Clone());
    }

    private void ApplyInteractionMode()
    {
        if (_handle == 0)
        {
            return;
        }

        if (_settings.IsLocked)
        {
            _windowInteractionService.EnableClickThrough(_handle);
            _windowInteractionService.SetNoActivate(_handle, true);
            _viewModel.SetEditMode(false);
        }
        else
        {
            _windowInteractionService.DisableClickThrough(_handle);
            _windowInteractionService.SetNoActivate(_handle, false);
            _viewModel.SetEditMode(true);
        }
    }
}
