using System.Runtime.InteropServices;

namespace HeimdallGate.Core;

public sealed record DisplayMonitor(
    IntPtr Handle,
    int Left,
    int Top,
    int Width,
    int Height,
    bool IsPrimary);

public static class MonitorService
{
    public static List<DisplayMonitor> GetMonitors()
    {
        List<DisplayMonitor> monitors = [];
        NativeMethods.EnumDisplayMonitors(
            IntPtr.Zero,
            IntPtr.Zero,
            (IntPtr hMonitor, IntPtr _, ref NativeMethods.RECT _, IntPtr _) =>
            {
                var info = new NativeMethods.MONITORINFO { cbSize = Marshal.SizeOf<NativeMethods.MONITORINFO>() };

                if (NativeMethods.GetMonitorInfo(hMonitor, ref info))
                {
                    int width = info.rcMonitor.Right - info.rcMonitor.Left;
                    int height = info.rcMonitor.Bottom - info.rcMonitor.Top;
                    bool isPrimary = (info.dwFlags & NativeMethods.MONITORINFOF_PRIMARY) != 0;

                    monitors.Add(new DisplayMonitor(
                    hMonitor,
                    info.rcMonitor.Left,
                    info.rcMonitor.Top,
                    width,
                    height,
                    isPrimary));
                }

                return true;
            },
            IntPtr.Zero);

            return monitors;
    }

}