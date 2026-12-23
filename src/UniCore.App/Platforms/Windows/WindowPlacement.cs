using Microsoft.UI.Windowing;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Windows.Graphics;
using WinRT.Interop;
using System.Runtime.InteropServices;

namespace UniCore.App.Platforms.Windows;

internal static class WindowPlacement
{
    private const double LoginWidth = 1000;
    private const double WorkspaceWidth = 1200;
    private const double LoginHeight = 650;
    private const double WorkspaceHeight = 760;
    private const double ScreenMargin = 24;

    [DllImport("user32.dll")]
    private static extern uint GetDpiForWindow(IntPtr hwnd);

    public static void CenterOnDisplay(
        Window window,
        bool isWorkspace = false)
    {
        if (window.Handler?.PlatformView
            is not Microsoft.UI.Xaml.Window nativeWindow)
        {
            return;
        }

        var handle =
            WindowNative.GetWindowHandle(nativeWindow);

        if (handle == IntPtr.Zero)
        {
            return;
        }

        var windowId =
            Microsoft.UI.Win32Interop.GetWindowIdFromWindow(handle);

        var appWindow =
            AppWindow.GetFromWindowId(windowId);

        var displayArea = DisplayArea.GetFromWindowId(
            windowId,
            DisplayAreaFallback.Nearest);

        if (displayArea is null)
        {
            return;
        }

        var workArea = displayArea.WorkArea;

        var dpi = GetDpiForWindow(handle);

        var scale = dpi == 0
            ? 1.0
            : dpi / 96.0;

        var margin =
            (int)Math.Round(ScreenMargin * scale);

        var availableWidth =
            Math.Max(1, workArea.Width - margin * 2);

        var availableHeight =
            Math.Max(1, workArea.Height - margin * 2);

        var width = Math.Min(
            (int)Math.Round((isWorkspace ? WorkspaceWidth : LoginWidth) * scale),
            availableWidth);

        var height = Math.Min(
            (int)Math.Round((isWorkspace ? WorkspaceHeight : LoginHeight) * scale),
            availableHeight);

        var x = workArea.X +
            (workArea.Width - width) / 2;

        var y = workArea.Y +
            (workArea.Height - height) / 2;

        appWindow.MoveAndResize(
            new RectInt32(x, y, width, height));
    }
}
