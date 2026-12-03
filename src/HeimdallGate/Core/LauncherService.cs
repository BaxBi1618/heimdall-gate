using System.Diagnostics;
using HeimdallGate.Models;

namespace HeimdallGate.Core;

public static class LauncherService
{

    public static void LaunchProfile(ProfileItem profile)
    {
        foreach (var app in profile.Apps)
        {
            if (string.IsNullOrWhiteSpace(app.Path))
            {
                SafetyService.LogError($"{app.Name} - Path is not correct in profiles.json");
                continue;
            }

            try
            {
                var startInfo = new ProcessStartInfo();
                startInfo.FileName = app.Path;
                startInfo.Arguments = app.Args ?? string.Empty;
                startInfo.UseShellExecute = true;

                Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                SafetyService.LogError($"Failed to launch '{app.Name}' ({app.Path})", ex);
            }

        }
    }

}