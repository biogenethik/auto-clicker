namespace AutoClicker.Constants;

public static class Messages
{
    // Banner
    public const string BannerTitle = "  Auto-Clicker Ready";
    public const string BannerSeparator = "  ──────────────────────────────────";
    public const string BannerKeyLabel = "  Key to press : {0}";
    public const string BannerIntervalLabel = "  Interval     : {0:F2}s - {1:F2}s";
    public const string BannerToggleLabel = "  Toggle       : {0}";
    public const string BannerExitLabel = "  Exit         : {0}";

    // Engine status
    public const string Stopped = "  >>> STOPPED";
    public const string Started = "  >>> STARTED - pressing '{0}' every {1:F2}-{2:F2}s";
    public const string Goodbye = "\n  Goodbye!\n";

    // Config
    public const string ConfigNotFound = "  Config file '{0}' not found.";
    public const string ConfigCreated = "  Default config created at '{0}'. Edit it and run again.";
    public const string ConfigError = "  Config error: {0}";
    public const string ConfigParseFailed = "Failed to parse config file.";
    public const string ConfigIntervalsNegative = "Intervals must be non-negative.";

    // Validation
    public const string HotkeyMustBeKeyboard = "{0} must be a keyboard key.";
    public const string UnknownKey =
        "Unknown key: '{0}'. Use a single character, a special key " +
        "(f1-f12, space, enter, tab, etc.), or mouse_left / mouse_right / mouse_middle.";

    // Fatal
    public const string FatalError = "  Fatal error: {0}";

    // CLI
    public const string UnknownArgument = "  Unknown argument: '{0}'. Usage: dotnet run -- --config <path>";
    public const string MissingConfigPath = "  --config requires a file path. Usage: dotnet run -- --config <path>";
}
