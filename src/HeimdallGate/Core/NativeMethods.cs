using System.Runtime.InteropServices;

namespace HeimdallGate.Core;

internal static class NativeMethods
{
    internal const int VK_SHIFT = 0x10;

    [DllImport("user32.dll")]
    internal static extern short GetAsyncKeyState(int vKey);
}