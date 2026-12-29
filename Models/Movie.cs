namespace Task6.Models;

public class Movie
{
    public int Index { get; set; }
    public string Title { get; set; } = "";
    public List<string> Actors { get; set; } = new List<string>();
    public int Year { get; set; }
    public string Genre { get; set; } = "";
    public int Likes { get; set; }
    public List<string> Reviews { get; set; } = new List<string>();
    public TrailerScript Trailer { get; set; } = new TrailerScript();
    public string FreezeFrameUrl { get; set; } = "";
}
