using AutoClicker.Constants;
using AutoClicker.Models;
using System.Text.Json;

namespace AutoClicker.Services;

public sealed class ConfigLoader
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
    };

    public static AppConfig Load(string path)
    {
        var json = File.ReadAllText(path);
        var config = JsonSerializer.Deserialize<AppConfig>(json)
            ?? throw new InvalidOperationException(Messages.ConfigParseFailed);

        if (config.MinInterval < 0 || config.MaxInterval < 0)
            throw new InvalidOperationException(Messages.ConfigIntervalsNegative);

        if (config.MinInterval > config.MaxInterval)
            config = config with { MinInterval = config.MaxInterval, MaxInterval = config.MinInterval };

        return config;
    }

    public static void CreateDefault(string path)
    {
        var config = new AppConfig
        {
            Key = "e",
            MinInterval = 1.0,
            MaxInterval = 3.0,
            ToggleHotkey = "f6",
            ExitHotkey = "f8",
        };
        File.WriteAllText(path, JsonSerializer.Serialize(config, SerializerOptions));
    }
}
