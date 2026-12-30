using Microsoft.Extensions.Caching.Memory;
using Task6.Models;

namespace Task6.Services;

public class PixabayService
{
    private readonly HttpClient httpClient = new HttpClient();
    private readonly IMemoryCache cache;
    private readonly string apiKey;

    public PixabayService(IMemoryCache cache, string apiKey)
    {
        this.cache = cache;
        this.apiKey = apiKey;
    }

    public async Task<Dictionary<string, List<VideoClip>>> GetClipsByGenreAsync(LocaleData locale)
    {
        Dictionary<string, Task<List<VideoClip>>> searches = new Dictionary<string, Task<List<VideoClip>>>();
        foreach (string genre in locale.Genres)
        {
            searches[genre] = SearchClipsAsync(locale.VideoSearches[genre]);
        }

        await Task.WhenAll(searches.Values);

        Dictionary<string, List<VideoClip>> clipsByGenre = new Dictionary<string, List<VideoClip>>();
        foreach (string genre in locale.Genres)
        {
            clipsByGenre[genre] = await searches[genre];
        }

        return clipsByGenre;
    }

    private async Task<List<VideoClip>> SearchClipsAsync(VideoSearch search)
    {
        string cacheKey = search.VideoType + "|" + search.Query;
        List<VideoClip>? cachedClips = cache.Get<List<VideoClip>>(cacheKey);
        if (cachedClips != null)
        {
            return cachedClips;
        }

        string url = "https://pixabay.com/api/videos/?key=" + Uri.EscapeDataString(apiKey)
            + "&q=" + Uri.EscapeDataString(search.Query)
            + "&video_type=" + Uri.EscapeDataString(search.VideoType)
            + "&safesearch=true&per_page=100";

        PixabayResponse? response = await httpClient.GetFromJsonAsync<PixabayResponse>(url);
        List<VideoClip> clips = new List<VideoClip>();

        if (response != null)
        {
            foreach (PixabayVideo video in response.Hits)
            {
                PixabayVideoFile file = video.Videos.Tiny;
                if (file.Width <= file.Height || video.Duration < 5)
                {
                    continue;
                }

                VideoClip clip = new VideoClip();
                clip.Id = video.Id;
                clip.VideoUrl = file.Url;
                clip.ThumbnailUrl = file.Thumbnail;
                clip.Duration = video.Duration;
                clips.Add(clip);
            }
        }

        if (clips.Count == 0)
        {
            throw new InvalidOperationException("Pixabay returned no videos for: " + search.Query);
        }

        clips.Sort((first, second) => first.Id.CompareTo(second.Id));
        cache.Set(cacheKey, clips, TimeSpan.FromHours(24));
        return clips;
    }
}
