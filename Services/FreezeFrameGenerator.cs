using Microsoft.Extensions.Caching.Memory;
using SkiaSharp;

namespace Task6.Services;

public class FreezeFrameGenerator
{
    private const int Width = 640;
    private const int Height = 360;

    private readonly HttpClient httpClient = new HttpClient();
    private readonly MemoryCache thumbnailCache;

    public FreezeFrameGenerator()
    {
        httpClient.Timeout = TimeSpan.FromSeconds(10);

        MemoryCacheOptions cacheOptions = new MemoryCacheOptions();
        cacheOptions.SizeLimit = 300;
        thumbnailCache = new MemoryCache(cacheOptions);
    }

    public async Task<byte[]> CreateAsync(string title, string thumbnailUrl)
    {
        byte[]? thumbnailBytes = await GetThumbnailAsync(thumbnailUrl);

        using SKBitmap bitmap = new SKBitmap(Width, Height);
        using SKCanvas canvas = new SKCanvas(bitmap);
        canvas.Clear(new SKColor(20, 20, 20));

        if (thumbnailBytes != null)
        {
            using SKBitmap thumbnail = SKBitmap.Decode(thumbnailBytes);
            canvas.DrawBitmap(thumbnail, 0, 0, new SKSamplingOptions(SKFilterMode.Linear));
        }

        DrawTitle(canvas, title);
        canvas.Flush();

        return EncodeJpeg(bitmap);
    }

    private async Task<byte[]?> GetThumbnailAsync(string thumbnailUrl)
    {
        byte[]? cachedBytes = thumbnailCache.Get<byte[]>(thumbnailUrl);
        if (cachedBytes != null)
        {
            return cachedBytes;
        }

        byte[] downloadedBytes;
        try
        {
            downloadedBytes = await httpClient.GetByteArrayAsync(thumbnailUrl);
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (TaskCanceledException)
        {
            return null;
        }

        using SKImage? image = SKImage.FromEncodedData(downloadedBytes);
        if (image == null)
        {
            return null;
        }

        byte[] resizedBytes = ResizeToFill(image);

        MemoryCacheEntryOptions entryOptions = new MemoryCacheEntryOptions();
        entryOptions.Size = 1;
        entryOptions.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24);
        thumbnailCache.Set(thumbnailUrl, resizedBytes, entryOptions);

        return resizedBytes;
    }

    private byte[] ResizeToFill(SKImage image)
    {
        float scale = Math.Max((float)Width / image.Width, (float)Height / image.Height);
        float scaledWidth = image.Width * scale;
        float scaledHeight = image.Height * scale;
        float left = (Width - scaledWidth) / 2;
        float top = (Height - scaledHeight) / 2;
        SKRect destination = new SKRect(left, top, left + scaledWidth, top + scaledHeight);

        using SKBitmap bitmap = new SKBitmap(Width, Height);
        using SKCanvas canvas = new SKCanvas(bitmap);
        canvas.DrawImage(image, destination, new SKSamplingOptions(SKFilterMode.Linear));
        canvas.Flush();

        return EncodeJpeg(bitmap);
    }

    private void DrawTitle(SKCanvas canvas, string title)
    {
        string fontFamily = "DejaVu Sans";
        if (OperatingSystem.IsWindows())
        {
            fontFamily = "Segoe UI";
        }

        using SKTypeface typeface = SKTypeface.FromFamilyName(fontFamily, SKFontStyle.Bold);
        using SKFont font = new SKFont(typeface, 40);

        float maxTextWidth = Width - 60;
        float textWidth = font.MeasureText(title);
        if (textWidth > maxTextWidth)
        {
            font.Size = font.Size * maxTextWidth / textWidth;
        }

        using SKPaint shadePaint = new SKPaint();
        shadePaint.Color = new SKColor(0, 0, 0, 110);
        canvas.DrawRect(new SKRect(0, 0, Width, Height), shadePaint);

        using SKPaint shadowPaint = new SKPaint();
        shadowPaint.Color = new SKColor(0, 0, 0, 200);
        shadowPaint.IsAntialias = true;

        using SKPaint textPaint = new SKPaint();
        textPaint.Color = SKColors.White;
        textPaint.IsAntialias = true;

        float textY = Height / 2f + font.Size / 3;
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
