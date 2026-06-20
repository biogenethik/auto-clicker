using AutoClicker.Constants;
using AutoClicker.Enums;
using AutoClicker.Interfaces;
using AutoClicker.Models;

namespace AutoClicker.Services;

sealed class ClickerService
{
    private const int PollingIntervalMs = 50;

    private readonly ResolvedKeyModel _actionKey;
    private readonly ResolvedKeyModel _toggleKey;
    private readonly ResolvedKeyModel _exitKey;
    private readonly double _minInterval;
    private readonly double _maxInterval;
    private readonly IInputSender _inputSender;
    private readonly IKeyStateReader _keyStateReader;
    private readonly Action<string> _log;

    private readonly CancellationTokenSource _cts = new();
    private volatile bool _active;
    private readonly Random _random = new();

    public ClickerService(
        AppConfigModel config,
        IInputSender inputSender,
        IKeyStateReader keyStateReader,
        Action<string> log)
    {
        _actionKey = KeyParserService.Parse(config.Key);
        _toggleKey = KeyParserService.Parse(config.ToggleHotkey);
        _exitKey = KeyParserService.Parse(config.ExitHotkey);
        _minInterval = config.MinInterval;
        _maxInterval = config.MaxInterval;
        _inputSender = inputSender;
        _keyStateReader = keyStateReader;
        _log = log;

        if (_toggleKey.Type != InputType.Keyboard)
            throw new InvalidOperationException(string.Format(Messages.HotkeyMustBeKeyboard, "toggle_hotkey"));
        if (_exitKey.Type != InputType.Keyboard)
            throw new InvalidOperationException(string.Format(Messages.HotkeyMustBeKeyboard, "exit_hotkey"));
    }

    public void Run()
    {
        PrintBanner();

        var hotkeys = new Dictionary<ushort, Action>
        {
            [_toggleKey.VirtualKeyCode] = Toggle,
            [_exitKey.VirtualKeyCode] = Stop,
        };
        var hotkeyListener = new HotkeyService(_keyStateReader, hotkeys, PollingIntervalMs);

        var hotkeyThread = new Thread(() => hotkeyListener.Run(_cts.Token)) { IsBackground = true, Name = "Hotkeys" };
        var clickThread = new Thread(ClickLoop) { IsBackground = true, Name = "Clicker" };

        hotkeyThread.Start();
        clickThread.Start();

        _cts.Token.WaitHandle.WaitOne();

        _active = false;
    }

    public void Stop() => _cts.Cancel();

    private void PrintBanner()
    {
        _log("");
        _log(Messages.BannerTitle);
        _log(Messages.BannerSeparator);
        _log(string.Format(Messages.BannerKeyLabel, _actionKey.DisplayName));
        _log(string.Format(Messages.BannerIntervalLabel, _minInterval, _maxInterval));
        _log(string.Format(Messages.BannerToggleLabel, _toggleKey.DisplayName));
        _log(string.Format(Messages.BannerExitLabel, _exitKey.DisplayName));
        _log(Messages.BannerSeparator);
        _log("");
    }

    private void ClickLoop()
    {
        while (!_cts.Token.IsCancellationRequested)
        {
            if (!_active)
            {
                Thread.Sleep(PollingIntervalMs);
                continue;
            }

            PerformAction();

            double randomInterval = _minInterval + _random.NextDouble() * (_maxInterval - _minInterval);
            int delayMs = (int)(randomInterval * 1000);
            SleepInterruptible(delayMs);
        }
    }

    private void SleepInterruptible(int totalMs)
    {
        int elapsed = 0;
        while (elapsed < totalMs && _active && !_cts.Token.IsCancellationRequested)
        {
            int chunk = Math.Min(PollingIntervalMs, totalMs - elapsed);
            Thread.Sleep(chunk);
            elapsed += chunk;
        }
    }

    private void PerformAction()
    {
        if (_actionKey.Type == InputType.Mouse)
            _inputSender.SendMouseClick(_actionKey.MouseButton);
        else
            _inputSender.SendKeyPress(_actionKey.VirtualKeyCode);
    }

    private void Toggle()
    {
        if (_active)
        {
            _active = false;
            _log(Messages.Stopped);
        }
        else
        {
            _active = true;
            _log(string.Format(Messages.Started, _actionKey.DisplayName, _minInterval, _maxInterval));
        }
    }
}
