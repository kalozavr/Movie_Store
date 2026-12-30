namespace Task6.Models;

public class PixabayResponse
{
    public List<PixabayVideo> Hits { get; set; } = new List<PixabayVideo>();
}

public class PixabayVideo
{
    public int Id { get; set; }
    public int Duration { get; set; }
    public PixabayVideoSizes Videos { get; set; } = new PixabayVideoSizes();
}

public class PixabayVideoSizes
{
    public PixabayVideoFile Tiny { get; set; } = new PixabayVideoFile();
}

public class PixabayVideoFile
{
    public string Url { get; set; } = "";
    public string Thumbnail { get; set; } = "";
    public int Width { get; set; }
    public int Height { get; set; }
}
