using System.Runtime.InteropServices;
using AutoClicker.Enums;
using AutoClicker.Interfaces;

namespace AutoClicker.Infrastructure;

/// <summary>
/// Low-level Windows input simulation via SendInput and key-state polling via GetAsyncKeyState.
/// </summary>
internal sealed class NativeInput : IInputSender, IKeyStateReader
{
    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint nInputs, NativeStructs.INPUT[] pInputs, int cbSize);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    [DllImport("user32.dll")]
    private static extern uint MapVirtualKey(uint uCode, uint uMapType);

    /// <summary>Returns true if the given virtual key is currently held down.</summary>
    public bool IsKeyDown(ushort vk)
    {
        short keyState = GetAsyncKeyState(vk);
        bool isPressed = (keyState & NativeStructs.KeyDownBitmask) != 0;
        return isPressed;
    }

    /// <summary>Sends a key press (down + up) via SendInput, including the scan code for game compatibility.</summary>
    public void SendKeyPress(ushort vkCode)
    {
        var scanCode = (ushort)MapVirtualKey(vkCode, NativeStructs.MAPVK_VK_TO_VSC);

        var inputs = new NativeStructs.INPUT[2];

        inputs[0] = new NativeStructs.INPUT
        {
            type = NativeStructs.INPUT_KEYBOARD,
            U = new NativeStructs.INPUTUNION
            {
                ki = new NativeStructs.KEYBDINPUT { wVk = vkCode, wScan = scanCode, dwFlags = 0 }
            }
        };

        inputs[1] = new NativeStructs.INPUT
        {
            type = NativeStructs.INPUT_KEYBOARD,
            U = new NativeStructs.INPUTUNION
            {
                ki = new NativeStructs.KEYBDINPUT { wVk = vkCode, wScan = scanCode, dwFlags = NativeStructs.KEYEVENTF_KEYUP }
            }
        };

        SendInput(2, inputs, Marshal.SizeOf<NativeStructs.INPUT>());
    }

    /// <summary>Sends a mouse click (down + up) via SendInput.</summary>
    public void SendMouseClick(MouseButton button)
    {
        uint downFlag;
        uint upFlag;

        switch (button)
        {
            case MouseButton.Left:
                downFlag = NativeStructs.MOUSEEVENTF_LEFTDOWN;
                upFlag = NativeStructs.MOUSEEVENTF_LEFTUP;
                break;
            case MouseButton.Right:
                downFlag = NativeStructs.MOUSEEVENTF_RIGHTDOWN;
                upFlag = NativeStructs.MOUSEEVENTF_RIGHTUP;
                break;
            case MouseButton.Middle:
                downFlag = NativeStructs.MOUSEEVENTF_MIDDLEDOWN;
                upFlag = NativeStructs.MOUSEEVENTF_MIDDLEUP;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(button));
        }

        var inputs = new NativeStructs.INPUT[2];

        inputs[0] = new NativeStructs.INPUT
        {
            type = NativeStructs.INPUT_MOUSE,
            U = new NativeStructs.INPUTUNION { mi = new NativeStructs.MOUSEINPUT { dwFlags = downFlag } }
        };

        inputs[1] = new NativeStructs.INPUT
        {
            type = NativeStructs.INPUT_MOUSE,
            U = new NativeStructs.INPUTUNION { mi = new NativeStructs.MOUSEINPUT { dwFlags = upFlag } }
        };

        SendInput(2, inputs, Marshal.SizeOf<NativeStructs.INPUT>());
    }
}
