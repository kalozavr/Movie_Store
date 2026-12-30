using Microsoft.Extensions.Caching.Memory;
using SkiaSharp;

namespace Task6.Services;

public class FreezeFrameGenerator
{
    private const int Width = 640;
    private const int Height = 360;

    private static readonly SKSamplingOptions Sampling = new SKSamplingOptions(SKFilterMode.Linear);

    private readonly HttpClient _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
    private readonly MemoryCache _thumbnailCache = new MemoryCache(new MemoryCacheOptions { SizeLimit = 300 });

    public async Task<byte[]> CreateAsync(string title, string thumbnailUrl)
    {
        byte[]? thumbnailBytes = await GetThumbnailAsync(thumbnailUrl);

        using SKBitmap bitmap = new SKBitmap(Width, Height);
        using SKCanvas canvas = new SKCanvas(bitmap);
        canvas.Clear(new SKColor(20, 20, 20));

        if (thumbnailBytes != null)
        {
            using SKBitmap thumbnail = SKBitmap.Decode(thumbnailBytes);
            canvas.DrawBitmap(thumbnail, 0, 0, Sampling);
        }

        DrawTitle(canvas, title);
        canvas.Flush();

        return EncodeJpeg(bitmap);
    }

    private async Task<byte[]?> GetThumbnailAsync(string thumbnailUrl)
    {
        byte[]? cachedBytes = _thumbnailCache.Get<byte[]>(thumbnailUrl);
        if (cachedBytes != null)
        {
            return cachedBytes;
        }

        byte[]? downloadedBytes = await DownloadAsync(thumbnailUrl);
        if (downloadedBytes == null)
        {
            return null;
        }

        using SKImage image = SKImage.FromEncodedData(downloadedBytes);
        if (image == null)
        {
            return null;
        }

        byte[] resizedBytes = ResizeToFill(image);
        MemoryCacheEntryOptions entryOptions = new MemoryCacheEntryOptions
        {
            Size = 1,
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24)
        };
        _thumbnailCache.Set(thumbnailUrl, resizedBytes, entryOptions);

        return resizedBytes;
    }

    private async Task<byte[]?> DownloadAsync(string url)
    {
        try
        {
            return await _httpClient.GetByteArrayAsync(url);
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (TaskCanceledException)
        {
            return null;
        }
    }

    private byte[] ResizeToFill(SKImage image)
    {
        float scale = Math.Max((float)Width / image.Width, (float)Height / image.Height);
        float scaledWidth = image.Width * scale;
        float scaledHeight = image.Height * scale;
        SKRect destination = SKRect.Create((Width - scaledWidth) / 2, (Height - scaledHeight) / 2, scaledWidth, scaledHeight);

        using SKBitmap bitmap = new SKBitmap(Width, Height);
        using SKCanvas canvas = new SKCanvas(bitmap);
        canvas.DrawImage(image, destination, Sampling);
        canvas.Flush();

        return EncodeJpeg(bitmap);
    }

    private void DrawTitle(SKCanvas canvas, string title)
    {
        string fontFamily = OperatingSystem.IsWindows() ? "Segoe UI" : "DejaVu Sans";
        using SKTypeface typeface = SKTypeface.FromFamilyName(fontFamily, SKFontStyle.Bold);
        using SKFont font = new SKFont(typeface, 40);

        float maxTextWidth = Width - 60;
        float textWidth = font.MeasureText(title);
        if (textWidth > maxTextWidth)
        {
            font.Size = font.Size * maxTextWidth / textWidth;
        }

        using SKPaint shadePaint = new SKPaint { Color = new SKColor(0, 0, 0, 110) };
        using SKPaint shadowPaint = new SKPaint { Color = new SKColor(0, 0, 0, 200), IsAntialias = true };
        using SKPaint textPaint = new SKPaint { Color = SKColors.White, IsAntialias = true };

        float textY = Height / 2f + font.Size / 3;
        canvas.DrawRect(0, 0, Width, Height, shadePaint);
        canvas.DrawText(title, Width / 2f + 2, textY + 2, SKTextAlign.Center, font, shadowPaint);
        canvas.DrawText(title, Width / 2f, textY, SKTextAlign.Center, font, textPaint);
    }

    private byte[] EncodeJpeg(SKBitmap bitmap)
    {
        using SKImage image = SKImage.FromBitmap(bitmap);
        using SKData data = image.Encode(SKEncodedImageFormat.Jpeg, 85);
        return data.ToArray();
    }
}
