using System.Windows;
using DesktopDate.Interop;
using DesktopDate.Models;

namespace DesktopDate.Services;

public sealed class MonitorService
{
    public IReadOnlyList<MonitorInfo> GetMonitors()
    {
        return System.Windows.Forms.Screen.AllScreens
            .Select(CreateMonitorInfo)
            .OrderBy(monitor => monitor.DisplayName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public MonitorInfo GetPrimaryMonitor()
    {
        return CreateMonitorInfo(System.Windows.Forms.Screen.PrimaryScreen ?? System.Windows.Forms.Screen.AllScreens[0]);
    }

    public MonitorInfo GetBestMonitor(string? storedDeviceName)
    {
        return GetMonitors().FirstOrDefault(item => string.Equals(item.DeviceName, storedDeviceName, StringComparison.OrdinalIgnoreCase))
            ?? GetPrimaryMonitor();
    }

    public (double X, double Y, string MonitorDeviceName, double DpiScale) ClampPosition(AppSettings settings, System.Windows.Size widgetSize)
    {
        var monitor = GetBestMonitor(settings.MonitorDeviceName);
        var width = Math.Max(widgetSize.Width, 1);
        var height = Math.Max(widgetSize.Height, 1);
        var anchorX = ResolveAnchorCoordinate(settings.HorizontalAnchor, monitor.WorkingAreaLeft, monitor.WorkingAreaWidth, width);
        var anchorY = ResolveAnchorCoordinate(settings.VerticalAnchor, monitor.WorkingAreaTop, monitor.WorkingAreaHeight, height);
        var x = anchorX + settings.PositionX;
        var y = anchorY + settings.PositionY;
        var minX = monitor.WorkingAreaLeft;
        var minY = monitor.WorkingAreaTop;
        var maxX = monitor.WorkingAreaLeft + Math.Max(0, monitor.WorkingAreaWidth - width);
        var maxY = monitor.WorkingAreaTop + Math.Max(0, monitor.WorkingAreaHeight - height);
        x = Math.Min(maxX, Math.Max(minX, x));
        y = Math.Min(maxY, Math.Max(minY, y));
        return (x, y, monitor.DeviceName, monitor.DpiScale);
    }

    public AppSettings CapturePositionFromWindow(AppSettings settings, Window window)
    {
        var cloned = settings.Clone();
        var monitor = GetMonitorForWindow(window);
        cloned.MonitorDeviceName = monitor.DeviceName;
        cloned.DpiScale = monitor.DpiScale;
        cloned.PositionX = window.Left - ResolveAnchorCoordinate(cloned.HorizontalAnchor, monitor.WorkingAreaLeft, monitor.WorkingAreaWidth, window.ActualWidth);
        cloned.PositionY = window.Top - ResolveAnchorCoordinate(cloned.VerticalAnchor, monitor.WorkingAreaTop, monitor.WorkingAreaHeight, window.ActualHeight);
        return cloned;
    }

    public MonitorInfo GetMonitorForWindow(Window window)
    {
        var helper = new System.Windows.Interop.WindowInteropHelper(window);
        var monitorHandle = NativeMethods.MonitorFromWindow(helper.Handle, NativeConstants.MonitorDefaulttonearest);
        if (monitorHandle == 0)
        {
            return GetPrimaryMonitor();
        }

        var info = new MonitorInfoExNative
        {
            CbSize = System.Runtime.InteropServices.Marshal.SizeOf<MonitorInfoExNative>(),
            SzDevice = string.Empty,
        };

        if (!NativeMethods.GetMonitorInfo(monitorHandle, ref info))
        {
            return GetPrimaryMonitor();
        }

        var dpiScale = 1.0;
        if (NativeMethods.GetDpiForMonitor(monitorHandle, 0, out var dpiX, out _) == 0)
        {
            dpiScale = dpiX / 96d;
        }

        return new MonitorInfo
        {
            DeviceName = info.SzDevice,
            DisplayName = info.SzDevice,
            DpiScale = dpiScale,
            LogicalLeft = info.RcMonitor.Left / dpiScale,
            LogicalTop = info.RcMonitor.Top / dpiScale,
            LogicalWidth = (info.RcMonitor.Right - info.RcMonitor.Left) / dpiScale,
            LogicalHeight = (info.RcMonitor.Bottom - info.RcMonitor.Top) / dpiScale,
            WorkingAreaLeft = info.RcWork.Left / dpiScale,
            WorkingAreaTop = info.RcWork.Top / dpiScale,
            WorkingAreaWidth = (info.RcWork.Right - info.RcWork.Left) / dpiScale,
            WorkingAreaHeight = (info.RcWork.Bottom - info.RcWork.Top) / dpiScale,
        };
    }

    private static MonitorInfo CreateMonitorInfo(System.Windows.Forms.Screen screen)
    {
        return new MonitorInfo
        {
            DeviceName = screen.DeviceName,
            DisplayName = screen.DeviceName,
            DpiScale = 1.0,
            LogicalLeft = screen.Bounds.Left,
            LogicalTop = screen.Bounds.Top,
            LogicalWidth = screen.Bounds.Width,
            LogicalHeight = screen.Bounds.Height,
            WorkingAreaLeft = screen.WorkingArea.Left,
            WorkingAreaTop = screen.WorkingArea.Top,
            WorkingAreaWidth = screen.WorkingArea.Width,
            WorkingAreaHeight = screen.WorkingArea.Height,
        };
    }

    private static double ResolveAnchorCoordinate(string anchor, double start, double extent, double size)
    {
        return anchor switch
        {
            "Center" => start + ((extent - size) / 2d),
            "Right" or "Bottom" => start + extent - size,
            _ => start,
        };
    }
}
