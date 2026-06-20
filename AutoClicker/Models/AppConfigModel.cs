using System.Text.Json.Serialization;

namespace AutoClicker.Models;

public sealed record AppConfigModel
{
    [JsonPropertyName("key")]
    public required string Key { get; init; }

    [JsonPropertyName("min_interval")]
    public required double MinInterval { get; init; }

    [JsonPropertyName("max_interval")]
    public required double MaxInterval { get; init; }

    [JsonPropertyName("toggle_hotkey")]
    public required string ToggleHotkey { get; init; }

    [JsonPropertyName("exit_hotkey")]
    public required string ExitHotkey { get; init; }
}