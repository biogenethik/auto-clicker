using AutoClicker.Constants;
using AutoClicker.Models;
using System.Text.Json;

namespace AutoClicker.Services;

public sealed class ConfigService
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
    };

    public static AppConfigModel Load(string path)
    {
        var json = File.ReadAllText(path);
        var config = JsonSerializer.Deserialize<AppConfigModel>(json)
            ?? throw new InvalidOperationException(Messages.ConfigParseFailed);

        if (config.MinInterval < 0 || config.MaxInterval < 0)
            throw new InvalidOperationException(Messages.ConfigIntervalsNegative);

        if (config.MinInterval > config.MaxInterval)
        {
            var min = config.MaxInterval;
            var max = config.MinInterval;
            config = config with { MinInterval = min, MaxInterval = max };
        }

        return config;
    }

    public static void CreateDefault(string path)
    {
        var config = new AppConfigModel
        {
            Key = "f",
            MinInterval = 1.0,
            MaxInterval = 1.5,
            ToggleHotkey = "f6",
            ExitHotkey = "f8",
        };
        File.WriteAllText(path, JsonSerializer.Serialize(config, SerializerOptions));
    }
}
