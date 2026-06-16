namespace AutoClicker.Interfaces;

public interface IKeyStateReader
{
    bool IsKeyDown(ushort vk);
}
