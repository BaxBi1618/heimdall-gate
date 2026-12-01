using System.Text.Json.Serialization;

namespace HeimdallGate.Models;

public sealed class HeimdallConfig
{
    [JsonPropertyName("timeoutSeconds")]
    public int TimeoutSeconds { get; set; } = 10;

    [JsonPropertyName("multiMonitorMode")]
    public string MultiMonitorMode { get; set; } = "dim_secondary";

    [JsonPropertyName("profiles")]
    public List<ProfileItem> Profiles { get; set; } = [];
}

public sealed class ProfileItem
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("apps")]
    public List<LaunchTarget> Apps { get; set; } = [];
}

public sealed class LaunchTarget
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("path")]
    public string Path { get; set; } = string.Empty;

    [JsonPropertyName("args")]
    public string? Args { get; set; }
}