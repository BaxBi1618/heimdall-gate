using System.IO;
using System.Text.Json;
using HeimdallGate.Models;

namespace HeimdallGate.Core;

public static class ConfigService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    private static readonly HashSet<string> AllowedMonitorModes =
    new(StringComparer.OrdinalIgnoreCase)
    {
        "dim_secondary",
        "multi_window_sync"
    };

    public static HeimdallConfig? Load()
    {
        string configPath = Path.Combine(SafetyService.BaseDir, "profiles.json");

        if (!File.Exists(configPath))
        {
            SafetyService.LogError("There is no profiles.json file");
            return null;
        }

        try
        {
            string json = File.ReadAllText(configPath);
            HeimdallConfig? config = JsonSerializer.Deserialize<HeimdallConfig>(json, JsonOptions);

            if (config is null || config.Profiles.Count == 0)
            {
                SafetyService.LogError("There is no configuration in profiles.json");
                return null;
            }

            if(config.TimeoutSeconds < 0)
            {
                config.TimeoutSeconds = 0;
            }

            if (!AllowedMonitorModes.Contains(config.MultiMonitorMode))
            {
                SafetyService.LogError($"Unknown multiMonitorMode '{config.MultiMonitorMode}', falling back to dim_secondary");
                config.MultiMonitorMode = "dim_secondary";
            }

            return config;
        }
        catch (Exception ex)
        {
            SafetyService.LogError("Failed to load profiles.json", ex);
            return null;
        }
    }
}