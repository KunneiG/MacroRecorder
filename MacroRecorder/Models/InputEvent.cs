namespace MacroRecorder.Models;

public class InputEvent
{
    public string Type { get; set; } = "";
    public int X { get; set; }
    public int Y { get; set; }
    public string KeyOrButton { get; set; } = "";
    public long DelayMs { get; set; }
}