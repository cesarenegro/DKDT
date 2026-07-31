using System.Windows;
using System.Windows.Interop;
using DesktopDate.Interop;

namespace DesktopDate.Services;

public sealed class WindowInteractionService
{
    public nint GetHandle(Window window) => new WindowInteropHelper(window).EnsureHandle();

    public void EnableClickThrough(nint hwnd)
    {
        var exStyle = (long)NativeMethods.GetWindowLongPtr(hwnd, NativeConstants.GwlExStyle);
        exStyle |= NativeConstants.WsExTransparent | NativeConstants.WsExToolWindow | NativeConstants.WsExNoActivate;
        exStyle &= ~NativeConstants.WsExAppWindow;
        NativeMethods.SetWindowLongPtr(hwnd, NativeConstants.GwlExStyle, (nint)exStyle);
        RefreshFrame(hwnd);
    }

    public void DisableClickThrough(nint hwnd)
    {
        var exStyle = (long)NativeMethods.GetWindowLongPtr(hwnd, NativeConstants.GwlExStyle);
        exStyle &= ~NativeConstants.WsExTransparent;
        exStyle |= NativeConstants.WsExToolWindow;
        exStyle &= ~NativeConstants.WsExAppWindow;
        NativeMethods.SetWindowLongPtr(hwnd, NativeConstants.GwlExStyle, (nint)exStyle);
        RefreshFrame(hwnd);
    }

    public void SetNoActivate(nint hwnd, bool enabled)
    {
        var exStyle = (long)NativeMethods.GetWindowLongPtr(hwnd, NativeConstants.GwlExStyle);
        if (enabled)
        {
            exStyle |= NativeConstants.WsExNoActivate;
        }
        else
        {
            exStyle &= ~NativeConstants.WsExNoActivate;
        }

        NativeMethods.SetWindowLongPtr(hwnd, NativeConstants.GwlExStyle, (nint)exStyle);
        RefreshFrame(hwnd);
    }

    public void HideFromAltTab(nint hwnd)
    {
        var exStyle = (long)NativeMethods.GetWindowLongPtr(hwnd, NativeConstants.GwlExStyle);
        exStyle |= NativeConstants.WsExToolWindow;
        exStyle &= ~NativeConstants.WsExAppWindow;
        NativeMethods.SetWindowLongPtr(hwnd, NativeConstants.GwlExStyle, (nint)exStyle);
        RefreshFrame(hwnd);
    }

    private static void RefreshFrame(nint hwnd)
    {
        _ = NativeMethods.SetWindowPos(
            hwnd,
            0,
            0,
            0,
            0,
            0,
            NativeConstants.SwpNomove | NativeConstants.SwpNosize | NativeConstants.SwpNozorder | NativeConstants.SwpNoActivate | NativeConstants.SwpFrameChanged);
    }
}
