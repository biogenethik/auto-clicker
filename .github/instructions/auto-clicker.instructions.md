# Auto-Clicker Project

## Build & Run

```bash
dotnet build
dotnet run
```

No test suite or linter is configured.

## Architecture

Windows-only .NET 10.0 console app that simulates keyboard/mouse input via Win32 `SendInput` P/Invoke. Files organized by type, namespaces match folder paths:

- **Program.cs** (`AutoClicker`) — Entry point only. Wires dependencies and handles Ctrl+C.
- **Constants/** (`AutoClicker.Constants`) — `Messages`, centralizing all user-facing strings.
- **Enums/** (`AutoClicker.Enums`) — `InputType` and `MouseButton`, one per file.
- **Interfaces/** (`AutoClicker.Interfaces`) — `IInputSender` and `IKeyStateReader`, decoupling engine from platform.
- **Models/** (`AutoClicker.Models`) — `AppConfigModel` (immutable config record) and `ResolvedKeyModel` (key name → virtual key code mapping record).
- **Services/** (`AutoClicker.Services`) — `ClickerService` (orchestrator: lifecycle, click loop, toggle state), `HotkeyService` (reusable edge-detecting hotkey poller), `ConfigService` (JSON config loading/validation/creation), and `KeyParserService` (key name → VK code / mouse button resolution).
- **Infrastructure/** (`AutoClicker.Infrastructure`) — `NativeInput` (Win32 P/Invoke implementation of both interfaces) and `NativeStructs` (Win32 struct definitions and flag constants).

## Conventions

- JSON config uses **snake_case** field names; C# properties are PascalCase with `[JsonPropertyName]` attributes.
- Config and key models are **records** with `init`-only properties — immutable after creation.
- Keyboard input sends both virtual key code and scan code (via `MapVirtualKey`) for game compatibility.
- Virtual key codes use `ushort` consistently across all interfaces and models.
- Single-character keys only support letters (a–z) and digits (0–9), where char values match Windows VK codes. Punctuation and symbols are rejected.
- Hotkey detection uses **edge detection** (key-down transition, not held state) to avoid repeat triggers, encapsulated in `HotkeyService`.
- Engine lifecycle uses `CancellationTokenSource` — `Stop()` cancels the token, threads check `IsCancellationRequested`.
- Sleep loops use `PollingIntervalMs`-sized chunks (`SleepInterruptible`) so they can be interrupted promptly on toggle/exit.
- `config.json` in the working directory is the default config; it is auto-created if missing.
- `ConfigService.CreateDefault` serializes an `AppConfigModel` object (not a hardcoded JSON string) to prevent drift.
- Engine output is injected as `Action<string>` — never call `Console` directly from engine or config classes.
