using AutoClicker.Enums;

namespace AutoClicker.Models;

public sealed record ResolvedKeyModel
{
    public InputType Type { get; init; }
    public ushort VirtualKeyCode { get; init; }
    public MouseButton MouseButton { get; init; }
    public string DisplayName { get; init; } = "";
}
