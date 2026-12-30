namespace Task6.Models;

public class TrailerScript
{
    public string ThumbnailUrl { get; set; } = "";
    public List<TrailerScene> Scenes { get; set; } = new List<TrailerScene>();
}
