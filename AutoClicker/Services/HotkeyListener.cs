using AutoClicker.Interfaces;

namespace AutoClicker.Services;

/// <summary>
/// Polls key states and fires registered callbacks on key-down transitions (edge detection).
/// </summary>
sealed class HotkeyListener
{
    private readonly IKeyStateReader _keyStateReader;
    private readonly Dictionary<ushort, Action> _hotkeys;
    private readonly int _pollingIntervalMs;

    public HotkeyListener(IKeyStateReader keyStateReader, Dictionary<ushort, Action> hotkeys, int pollingIntervalMs = 50)
    {
        _keyStateReader = keyStateReader;
        _hotkeys = hotkeys;
        _pollingIntervalMs = pollingIntervalMs;
    }

    /// <summary>
    /// Starts polling for hotkey presses. Blocks until cancelled.
    /// </summary>
    public void Run(CancellationToken ct)
    {
        var wasDown = new Dictionary<ushort, bool>();
        foreach (var vk in _hotkeys.Keys)
            wasDown[vk] = false;

        while (!ct.IsCancellationRequested)
        {
            foreach (var (vk, callback) in _hotkeys)
            {
                bool isDown = _keyStateReader.IsKeyDown(vk);
                if (isDown && !wasDown[vk])
                    callback();
                wasDown[vk] = isDown;
            }

            Thread.Sleep(_pollingIntervalMs);
        }
    }
}
