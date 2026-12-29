namespace Task6.Models;

public class TrailerScene
{
    public string Type { get; set; } = "";
    public string Text { get; set; } = "";
    public string Animation { get; set; } = "";
    public string Transition { get; set; } = "";
    public int ClipNumber { get; set; }
    public double Duration { get; set; }
    public double Zoom { get; set; }
    public double Speed { get; set; }
    public int Hue { get; set; }
    public double Saturation { get; set; }
    public double Brightness { get; set; }
    public int FontSize { get; set; }
    public string TextColor { get; set; } = "";
}
