# Auto-Clicker

Configurable auto key-presser / mouse-clicker with **random intervals** to simulate human-like input in games. Uses Windows `SendInput` API with scan codes for broad game compatibility.

## Quick Start

```bash
dotnet build
dotnet run
```

## Controls

| Hotkey | Action               |
|--------|----------------------|
| **F6** | Start / Stop toggle  |
| **F8** | Exit the application |

Both hotkeys are configurable in `config.json`.

## Configuration

Edit `config.json` (created automatically on first run):

```json
{
    "key": "e",
    "min_interval": 1.0,
    "max_interval": 3.0,
    "toggle_hotkey": "f6",
    "exit_hotkey": "f8"
}
```

| Field            | Description                                          |
|------------------|------------------------------------------------------|
| `key`            | Key to press or mouse button to click (see below)    |
| `min_interval`   | Minimum delay between actions (seconds)              |
| `max_interval`   | Maximum delay between actions (seconds)              |
| `toggle_hotkey`  | Hotkey to start/stop the auto-clicker                |
| `exit_hotkey`    | Hotkey to quit the application                       |

The actual delay between each action is a **random value** between `min_interval` and `max_interval`.

### Supported Keys

- **Single characters**: `a`, `b`, `1`, `2`, etc.
- **Special keys**: `f1`–`f12`, `space`, `enter`, `tab`, `esc`, `shift`, `ctrl`, `alt`, `up`, `down`, `left`, `right`, `backspace`, `delete`, `home`, `end`, `page_up`, `page_down`, `insert`
- **Mouse buttons**: `mouse_left`, `mouse_right`, `mouse_middle`

### Example Configs

**Fast left-click (100–300 ms):**
```json
{
    "key": "mouse_left",
    "min_interval": 0.1,
    "max_interval": 0.3,
    "toggle_hotkey": "f6",
    "exit_hotkey": "f8"
}
```

**Slow spacebar press (2–5 s):**
```json
{
    "key": "space",
    "min_interval": 2.0,
    "max_interval": 5.0,
    "toggle_hotkey": "f6",
    "exit_hotkey": "f8"
}
```

## Custom Config File

```bash
dotnet run -- --config my_profile.json
```

## Requirements

- .NET 10.0+
- Windows (uses Win32 SendInput API)
