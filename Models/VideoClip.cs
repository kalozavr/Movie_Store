namespace Task6.Models;

public class VideoClip
{
    public int Id { get; set; }
    public string VideoUrl { get; set; } = "";
    public string ThumbnailUrl { get; set; } = "";
    public int Duration { get; set; }
}
