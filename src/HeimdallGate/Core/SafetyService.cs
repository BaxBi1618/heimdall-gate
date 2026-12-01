using System.IO;

namespace HeimdallGate.Core;

public static class SafetyService
{
    public static string BaseDir => AppContext.BaseDirectory;

    public static bool ShouldBypassStartup()
    {
        string disableFlag = Path.Combine(BaseDir, "disable.flag");

        if (File.Exists(disableFlag)){
            return true;
        }
        
        short keyState = NativeMethods.GetAsyncKeyState(NativeMethods.VK_SHIFT);
        return (keyState & 0x8000) != 0;
    }

    public static void LogError(string context, Exception? ex = null)
    {
        try
        {
            string logsDir = Path.Combine(BaseDir, "logs");
            Directory.CreateDirectory(logsDir);
            string logPath = Path.Combine(logsDir, "error.log");
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string details = ex is null ? string.Empty : $"\n{ex}";
            File.AppendAllText(logPath, $"[{timestamp}] {context}{details}\n");
        }
        catch
        {
            
        }
    }
}