using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

using Avalonia.Controls;

namespace Clipster.App.Services;

// Глобальная Ctrl+Shift+B на Windows; на Linux то же делает ярлык GNOME (scripts/install.sh)
[SupportedOSPlatform("windows")]
public static class WindowsHotkey
{
    private const int HotkeyId = 1;
    private const uint HotkeyMessage = 0x0312; // WM_HOTKEY
    private const uint ControlShiftNoRepeat = 0x0002 | 0x0004 | 0x4000; // MOD_CONTROL | MOD_SHIFT | MOD_NOREPEAT

    public static void Register(Window window, Action onPressed)
    {
        // Windows присылает нажатие сообщением в окно, даже если оно скрыто
        Win32Properties.AddWndProcHookCallback(window, OnWindowMessage);

        IntPtr handle = window.TryGetPlatformHandle()?.Handle ?? IntPtr.Zero;
        bool isRegistered = handle != IntPtr.Zero && RegisterHotKey(handle, HotkeyId, ControlShiftNoRepeat, 'B');
        if (!isRegistered)
        {
            // Сочетание занято другой программой: окно всё равно открывается из трея
            Trace.TraceWarning($"Ctrl+Shift+B is not registered, Win32 error {Marshal.GetLastPInvokeError()}");
        }

        IntPtr OnWindowMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == HotkeyMessage && wParam == HotkeyId)
            {
                handled = true;
                onPressed();
            }

            return IntPtr.Zero;
        }
    }

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint modifiers, uint virtualKey);
}
