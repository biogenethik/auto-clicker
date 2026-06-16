using AutoClicker.Constants;
using AutoClicker.Enums;

namespace AutoClicker.Models;

public sealed record ResolvedKey
{
    public InputType Type { get; init; }
    public ushort VirtualKeyCode { get; init; }
    public MouseButton MouseButton { get; init; }
    public string DisplayName { get; init; } = "";

    private static readonly Dictionary<string, ushort> SpecialKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        ["f1"] = 0x70,
        ["f2"] = 0x71,
        ["f3"] = 0x72,
        ["f4"] = 0x73,
        ["f5"] = 0x74,
        ["f6"] = 0x75,
        ["f7"] = 0x76,
        ["f8"] = 0x77,
        ["f9"] = 0x78,
        ["f10"] = 0x79,
        ["f11"] = 0x7A,
        ["f12"] = 0x7B,

        ["space"] = 0x20,
        ["enter"] = 0x0D,
        ["tab"] = 0x09,
        ["esc"] = 0x1B,
        ["escape"] = 0x1B,
        ["shift"] = 0x10,
        ["ctrl"] = 0x11,
        ["alt"] = 0x12,
        ["up"] = 0x26,
        ["down"] = 0x28,
        ["left"] = 0x25,
        ["right"] = 0x27,
        ["backspace"] = 0x08,
        ["delete"] = 0x2E,
        ["home"] = 0x24,
        ["end"] = 0x23,
        ["page_up"] = 0x21,
        ["page_down"] = 0x22,
        ["insert"] = 0x2D,
    };

    private static readonly Dictionary<string, MouseButton> MouseButtons = new(StringComparer.OrdinalIgnoreCase)
    {
        ["mouse_left"] = MouseButton.Left,
        ["mouse_right"] = MouseButton.Right,
        ["mouse_middle"] = MouseButton.Middle,
    };

    public static ResolvedKey Parse(string keyName)
    {
        var normalized = keyName.Trim().ToLowerInvariant();

        if (MouseButtons.TryGetValue(normalized, out var mouseBtn))
        {
            return new ResolvedKey
            {
                Type = InputType.Mouse,
                MouseButton = mouseBtn,
                DisplayName = normalized,
            };
        }

        if (SpecialKeys.TryGetValue(normalized, out var vk))
        {
            return new ResolvedKey
            {
                Type = InputType.Keyboard,
                VirtualKeyCode = vk,
                DisplayName = normalized.ToUpperInvariant(),
            };
        }

        if (keyName.Trim().Length == 1)
        {
            var c = char.ToUpperInvariant(keyName.Trim()[0]);
            return new ResolvedKey
            {
                Type = InputType.Keyboard,
                VirtualKeyCode = (ushort)c,
                DisplayName = keyName.Trim(),
            };
        }

        throw new ArgumentException(string.Format(Messages.UnknownKey, keyName));
    }
}
