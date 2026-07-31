using System.Windows;
using DesktopDate.Interop;
using DesktopDate.Models;

namespace DesktopDate.Services;

public sealed class DesktopHostService
{
    private readonly LoggingService _loggingService;

    public DesktopHostService(LoggingService loggingService)
    {
        _loggingService = loggingService;
    }

    public DesktopHostMode ApplyHost(Window window, DesktopHostMode preferredMode)
    {
        if (preferredMode == DesktopHostMode.WorkerW && TryAttachToWorkerW(window))
        {
            _loggingService.Info("WorkerW host mode activated.");
            return DesktopHostMode.WorkerW;
        }

        if (preferredMode == DesktopHostMode.WorkerW)
        {
            _loggingService.Info("WorkerW host mode failed. Falling back to StandardOverlay.");
        }

        return DesktopHostMode.StandardOverlay;
    }

    private bool TryAttachToWorkerW(Window window)
    {
        try
        {
            var progman = NativeMethods.FindWindow("Progman", null);
            if (progman == 0)
            {
                return false;
            }

            _ = NativeMethods.SendMessageTimeout(progman, 0x052C, 0, 0, NativeConstants.SmtoNormal, 1000, out _);
            nint workerw = 0;
            NativeMethods.EnumWindows((topHandle, _) =>
            {
                var shellView = NativeMethods.FindWindowEx(topHandle, 0, "SHELLDLL_DefView", null);
                if (shellView != 0)
                {
                    workerw = NativeMethods.FindWindowEx(0, topHandle, "WorkerW", null);
                }

                return workerw == 0;
            }, 0);

            if (workerw == 0)
            {
                return false;
            }

            var hwnd = new System.Windows.Interop.WindowInteropHelper(window).Handle;
            return NativeMethods.SetParent(hwnd, workerw) != 0;
        }
        catch (Exception exception)
        {
            _loggingService.Error("WorkerW attachment failed.", exception);
            return false;
        }
    }
}
