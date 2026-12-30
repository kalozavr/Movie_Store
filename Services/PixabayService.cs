using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Caching.Memory;
using Task6.Models;

namespace Task6.Services;

public class PixabayService
{
    private readonly HttpClient _httpClient = new HttpClient();
    private readonly IMemoryCache _cache;
    private readonly string _apiKey;

    public PixabayService(IMemoryCache cache, string apiKey)
    {
        _cache = cache;
        _apiKey = apiKey;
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
        string cacheKey = $"{search.VideoType}|{search.Query}";
        List<VideoClip>? cachedClips = _cache.Get<List<VideoClip>>(cacheKey);
        if (cachedClips != null)
        {
            return cachedClips;
        }

        PixabayResponse response = await _httpClient.GetFromJsonAsync<PixabayResponse>(BuildSearchUrl(search)) ?? new PixabayResponse();
        List<VideoClip> clips = new List<VideoClip>();

        foreach (PixabayVideo video in response.Hits)
        {
            if (IsUsable(video))
            {
                clips.Add(ToVideoClip(video));
            }
        }

        if (clips.Count == 0)
        {
            throw new InvalidOperationException($"Pixabay returned no videos for: {search.Query}");
        }

        clips = clips.OrderBy(clip => clip.Id).ToList();
        _cache.Set(cacheKey, clips, TimeSpan.FromHours(24));
        return clips;
    }

    private string BuildSearchUrl(VideoSearch search)
    {
        Dictionary<string, string?> parameters = new Dictionary<string, string?>
        {
            ["key"] = _apiKey,
            ["q"] = search.Query,
            ["video_type"] = search.VideoType,
            ["safesearch"] = "true",
            ["per_page"] = "100"
        };

        return QueryHelpers.AddQueryString("https://pixabay.com/api/videos/", parameters);
    }

    private bool IsUsable(PixabayVideo video)
    {
        PixabayVideoFile file = video.Videos.Tiny;
        return file.Width > file.Height && video.Duration >= 5;
    }

    private VideoClip ToVideoClip(PixabayVideo video)
    {
        return new VideoClip
        {
            Id = video.Id,
            VideoUrl = video.Videos.Tiny.Url,
            ThumbnailUrl = video.Videos.Tiny.Thumbnail,
            Duration = video.Duration
        };
    }
}
