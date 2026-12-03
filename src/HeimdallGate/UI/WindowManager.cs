using System.Windows;
using System.Windows.Interop;
using HeimdallGate.Core;
using HeimdallGate.Models;

namespace HeimdallGate.UI;

public sealed class WindowManager
{
    private readonly HeimdallConfig _config;
    private readonly List<Window> _windows = [];
    private int _isClosed;
    private int _isSelectionHandled;


    public WindowManager(HeimdallConfig config)
    {
        _config = config;
    }

    private static void PositionWindow(Window window, DisplayMonitor monitor, bool activate)
    {
        window.WindowStartupLocation = WindowStartupLocation.Manual;
        window.SourceInitialized += (_, _) =>
        {
            IntPtr hwnd = new WindowInteropHelper(window).Handle;
            uint flags = NativeMethods.SWP_SHOWWINDOW | (activate ? 0 : NativeMethods.SWP_NOACTIVATE);

            NativeMethods.SetWindowPos(
                hwnd,
                NativeMethods.HWND_TOPMOST,
                monitor.Left,
                monitor.Top,
                monitor.Width,
                monitor.Height,
                flags);
        };
    }

    public void ShowAll()
    {
        var monitors = MonitorService.GetMonitors();
        if (monitors.Count == 0)
        {
            SafetyService.LogError("There was no monitors found.");
            Application.Current.Shutdown();
            return;
        }

        var primary = monitors.FirstOrDefault(m => m.IsPrimary) ?? monitors[0];

        foreach (var monitor in monitors)
        {
            if (monitor.Handle == primary.Handle) continue;

            var backdrop = new BackdropWindow();

            PositionWindow(backdrop, monitor, activate: false);

            _windows.Add(backdrop);

            backdrop.Show();
        }

        var mainWindow = new MainWindow(
            _config,
            onProfileSelected: HandleProfileSelected,
            onCancel: CloseAll);

        mainWindow.Title = $"Heimdall Gate — monitory: {monitors.Count}, profili: {_config.Profiles.Count}";

        mainWindow.Closed += (_, _) => CloseAll();

        PositionWindow(mainWindow, primary, activate: true);

        _windows.Add(mainWindow);

        mainWindow.Show();

    }

    public void CloseAll()
    {
        if (Interlocked.Exchange(ref _isClosed, 1) == 1)
        {
            return;
        }

        foreach (var window in _windows)
        {
            try
            {
                window.Close();
            }
            catch (InvalidOperationException)
            {
                
            }
            catch (Exception ex)
            {
                SafetyService.LogError($"Failed to close window '{window.GetType().Name}'", ex);
            }
        }

        Application.Current.Shutdown();
    }

    private async void HandleProfileSelected(ProfileItem profile)
    {
        if(Interlocked.Exchange(ref _isSelectionHandled, 1) == 1) return;

        foreach (var window in _windows)
        {
            window.Hide();
        }

        try
        {
            await Task.Run(() => LauncherService.LaunchProfile(profile));
        }
        catch (Exception ex)
        {
            SafetyService.LogError($"Unexpected error launching profile '{profile.Name}'", ex);
        }
        finally
        {
            CloseAll();
        }
    }
}