using System;
using System.Runtime.InteropServices;

namespace SpotOverlay;

internal static class NativeMethods
{
    private const int GWL_EXSTYLE = -20;

    private const long WS_EX_TRANSPARENT = 0x00000020;
    private const long WS_EX_TOOLWINDOW  = 0x00000080;
    private const long WS_EX_NOACTIVATE  = 0x08000000;
    private const long WS_EX_LAYERED     = 0x00080000;

    private const int VK_CONTROL = 0x11;
    private const int VK_RBUTTON = 0x02;

    private const uint SWP_NOSIZE = 0x0001;
    private const uint SWP_NOMOVE = 0x0002;
    private const uint SWP_NOZORDER = 0x0004;
    private const uint SWP_NOACTIVATE = 0x0010;
    private const uint SWP_FRAMECHANGED = 0x0020;

    public const int WM_MOUSEACTIVATE = 0x0021;
    public const int MA_NOACTIVATE = 3;

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(
        int vKey
    );

    [DllImport(
        "user32.dll",
        EntryPoint = "GetWindowLongPtrW",
        SetLastError = true)]
    private static extern IntPtr GetWindowLongPtr(
        IntPtr hWnd,
        int nIndex
    );

    [DllImport(
        "user32.dll",
        EntryPoint = "SetWindowLongPtrW",
        SetLastError = true)]
    private static extern IntPtr SetWindowLongPtr(
        IntPtr hWnd,
        int nIndex,
        IntPtr dwNewLong
    );

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(
        IntPtr hWnd,
        IntPtr hWndInsertAfter,
        int X,
        int Y,
        int cx,
        int cy,
        uint uFlags
    );

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(
        out POINT point
    );

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }

    public static bool IsCtrlPressed()
    {
        return
            (GetAsyncKeyState(VK_CONTROL) & 0x8000) != 0;
    }

    public static bool IsRightMousePressed()
    {
        return
            (GetAsyncKeyState(VK_RBUTTON) & 0x8000) != 0;
    }

    public static (int X, int Y) CursorPosition()
    {
        GetCursorPos(out POINT point);

        return (point.X, point.Y);
    }

    public static void SetClickThrough(
        IntPtr hwnd,
        bool enabled
    )
    {
        long style = GetWindowLongPtr(
            hwnd,
            GWL_EXSTYLE
        ).ToInt64();

        style |= WS_EX_LAYERED
              | WS_EX_TOOLWINDOW
              | WS_EX_NOACTIVATE;

        if (enabled)
            style |= WS_EX_TRANSPARENT;
        else
            style &= ~WS_EX_TRANSPARENT;

        SetWindowLongPtr(
            hwnd,
            GWL_EXSTYLE,
            new IntPtr(style)
        );

        SetWindowPos(
            hwnd,
            IntPtr.Zero,
            0, 0, 0, 0,
            SWP_NOMOVE
            | SWP_NOSIZE
            | SWP_NOZORDER
            | SWP_NOACTIVATE
            | SWP_FRAMECHANGED
        );
    }
}
