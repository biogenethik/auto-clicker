using AutoClicker.Enums;

namespace AutoClicker.Interfaces;

public interface IInputSender
{
    void SendKeyPress(ushort vkCode);
    void SendMouseClick(MouseButton button);
}
