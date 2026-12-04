using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using System.Threading.Tasks;

namespace SpotOverlay;

public partial class MainWindow : Window
{
    private readonly Settings _settings;
    private readonly SpotifyController _spotify;

    private readonly DispatcherTimer _keyboardTimer;
    private readonly DispatcherTimer _playbackTimer;

    private IntPtr _hwnd;
    private HwndSource? _source;

    private bool _ctrlPressed;
    private bool _dragging;
    private bool _busy;
    private bool _mediaReady;

    private double _dragStartLeft;
    private double _dragStartTop;

    private int _dragStartX;
    private int _dragStartY;

    private static readonly Geometry PlayGeometry =
        Geometry.Parse(
            "M0,0 L14,8 L0,16 Z"
        );

    private static readonly Geometry PauseGeometry =
        Geometry.Parse(
            "M0,0 H5 V16 H0 Z M9,0 H14 V16 H9 Z"
        );

    public MainWindow()
    {
        InitializeComponent();

        _settings = Settings.Load();
        _spotify = new SpotifyController();

        _keyboardTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(20)
        };

        _playbackTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(500)
        };

        _keyboardTimer.Tick += KeyboardTimer_Tick;
        _playbackTimer.Tick += PlaybackTimer_Tick;

        SourceInitialized += Window_SourceInitialized;
        Loaded += Window_Loaded;

        PreviewMouseRightButtonDown += StartDrag;
        PreviewMouseRightButtonUp += StopDrag;

        Closed += Window_Closed;
    }

    private double IdleOpacity =>
        Math.Clamp(_settings.IdleOpacity, 0.01, 1.0);

    private double ActiveOpacity =>
        Math.Clamp(_settings.ActiveOpacity, 0.01, 1.0);

    private void Window_SourceInitialized(
        object? sender,
        EventArgs e
    )
    {
        _hwnd = new WindowInteropHelper(this).Handle;

        _source = HwndSource.FromHwnd(_hwnd);

        _source?.AddHook(WindowProc);

        NativeMethods.SetClickThrough(
            _hwnd,
            true
        );
    }

    private IntPtr WindowProc(
        IntPtr hwnd,
        int msg,
        IntPtr wParam,
        IntPtr lParam,
        ref bool handled
    )
    {
        if (msg == NativeMethods.WM_MOUSEACTIVATE)
        {
            handled = true;

            return new IntPtr(
                NativeMethods.MA_NOACTIVATE
            );
        }

        return IntPtr.Zero;
    }

    private async void Window_Loaded(
        object sender,
        RoutedEventArgs e
    )
    {
        RestorePosition();

        Opacity = IdleOpacity;

        _settings.ApplyAutoStart();
        _settings.Save();

        _keyboardTimer.Start();

        try
        {
            await _spotify.InitializeAsync();

            _mediaReady = true;

            UpdatePlaybackIcon();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
        }

        _playbackTimer.Start();
    }

    private void RestorePosition()
    {
        Rect area = SystemParameters.WorkArea;

        Left = _settings.Left ??
            (area.Right - Width - 20);

        Top = _settings.Top ??
            (area.Bottom - Height - 20);

        double virtualLeft =
            SystemParameters.VirtualScreenLeft;

        double virtualTop =
            SystemParameters.VirtualScreenTop;

        double virtualRight =
            virtualLeft + SystemParameters.VirtualScreenWidth;

        double virtualBottom =
            virtualTop + SystemParameters.VirtualScreenHeight;

        if (!double.IsFinite(Left) ||
            !double.IsFinite(Top) ||
            Left < virtualLeft ||
            Top < virtualTop ||
            Left + Width > virtualRight ||
            Top + Height > virtualBottom)
        {
            Left = area.Right - Width - 20;
            Top = area.Bottom - Height - 20;
        }
    }

    private void KeyboardTimer_Tick(
        object? sender,
        EventArgs e
    )
    {
        bool ctrl = NativeMethods.IsCtrlPressed();

        if (ctrl != _ctrlPressed)
        {
            _ctrlPressed = ctrl;

            if (!ctrl && _dragging)
                EndDrag();

            Opacity = ctrl
                ? ActiveOpacity
                : IdleOpacity;

            NativeMethods.SetClickThrough(
                _hwnd,
                !ctrl
            );
        }

        if (_dragging)
        {
            if (!ctrl ||
                !NativeMethods.IsRightMousePressed())
            {
                EndDrag();
            }
            else
            {
                UpdateDragPosition();
            }
        }
    }

    private async void PlaybackTimer_Tick(
        object? sender,
        EventArgs e
    )
    {
        if (!_mediaReady)
        {
            if (_busy)
                return;

            _busy = true;

            try
            {
                await _spotify.InitializeAsync();
                _mediaReady = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
            finally
            {
                _busy = false;
            }
        }

        UpdatePlaybackIcon();
    }

    private void UpdatePlaybackIcon()
    {
        if (!_mediaReady)
            return;

        PlayPauseIcon.Data = _spotify.IsPlaying()
            ? PauseGeometry
            : PlayGeometry;
    }

    private async Task ExecuteAsync(
        Func<Task<bool>> action
    )
    {
        if (!NativeMethods.IsCtrlPressed() ||
            !_mediaReady ||
            _dragging ||
            _busy)
        {
            return;
        }

        _busy = true;

        try
        {
            bool success = await action();

            if (!success)
            {
                Debug.WriteLine(
                    "Spotify command was not accepted."
                );
            }

            UpdatePlaybackIcon();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
        }
        finally
        {
            _busy = false;
        }
    }

    private async void Previous_Click(
        object sender,
        RoutedEventArgs e
    )
    {
        await ExecuteAsync(
            _spotify.PreviousAsync
        );
    }

    private async void PlayPause_Click(
        object sender,
        RoutedEventArgs e
    )
    {
        await ExecuteAsync(
            _spotify.PlayPauseAsync
        );
    }

    private async void Next_Click(
        object sender,
        RoutedEventArgs e
    )
    {
        await ExecuteAsync(
            _spotify.NextAsync
        );
    }

    private void StartDrag(
        object sender,
        MouseButtonEventArgs e
    )
    {
        if (!NativeMethods.IsCtrlPressed())
            return;

        _dragging = true;

        var cursor = NativeMethods.CursorPosition();

        _dragStartX = cursor.X;
        _dragStartY = cursor.Y;

        _dragStartLeft = Left;
        _dragStartTop = Top;

        e.Handled = true;
    }

    private void UpdateDragPosition()
    {
        var cursor = NativeMethods.CursorPosition();

        var dpi = VisualTreeHelper.GetDpi(this);

        double deltaX =
            (cursor.X - _dragStartX) / dpi.DpiScaleX;

        double deltaY =
            (cursor.Y - _dragStartY) / dpi.DpiScaleY;

        Left = _dragStartLeft + deltaX;
        Top = _dragStartTop + deltaY;
    }

    private void StopDrag(
        object sender,
        MouseButtonEventArgs e
    )
    {
        if (!_dragging)
            return;

        EndDrag();

        e.Handled = true;
    }

    private void EndDrag()
    {
        if (!_dragging)
            return;

        _dragging = false;

        SavePosition();
    }

    private void SavePosition()
    {
        _settings.Left = Left;
        _settings.Top = Top;

        _settings.Save();
    }

    private void Window_Closed(
        object? sender,
        EventArgs e
    )
    {
        _keyboardTimer.Stop();
        _playbackTimer.Stop();

        _source?.RemoveHook(WindowProc);

        SavePosition();
    }
}
