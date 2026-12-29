using FFMpegCore;
using FFMpegCore.Extensions.Downloader;
using SkiaSharp;

namespace Task6.Services;

public class ClipLibrary
{
    public const int ClipCount = 32;
    public const int FramesPerClip = 48;
    public const int FrameRate = 20;

    private readonly string clipsFolder;
    private readonly string ffmpegFolder;

    public ClipLibrary(string clipsFolder, string ffmpegFolder)
    {
        this.clipsFolder = clipsFolder;
        this.ffmpegFolder = ffmpegFolder;
    }

    public async Task EnsureCreatedAsync()
    {
        Directory.CreateDirectory(clipsFolder);

        string systemFfmpegPath = "/usr/bin/ffmpeg";
        if (File.Exists(systemFfmpegPath))
        {
            GlobalFFOptions.Configure(options => options.BinaryFolder = "/usr/bin");
        }
        else
        {
            Directory.CreateDirectory(ffmpegFolder);
            GlobalFFOptions.Configure(options => options.BinaryFolder = ffmpegFolder);
            await FFMpegDownloader.DownloadBinariesAsync();
        }

        for (int clipNumber = 1; clipNumber <= ClipCount; clipNumber++)
        {
            string clipPath = GetClipPath(clipNumber);
            if (File.Exists(clipPath))
            {
                continue;
            }

            await CreateClipAsync(clipNumber, clipPath);
        }
    }

    public string GetClipPath(int clipNumber)
    {
        return Path.Combine(clipsFolder, "clip-" + clipNumber.ToString("00") + ".mp4");
    }

    public string GetClipUrl(int clipNumber)
    {
        return "/clips/clip-" + clipNumber.ToString("00") + ".mp4";
    }

    private async Task CreateClipAsync(int clipNumber, string clipPath)
    {
        string framesFolder = Path.Combine(Path.GetTempPath(), "task6-clip-" + clipNumber);
        Directory.CreateDirectory(framesFolder);

        Random random = new Random(clipNumber * 97);
        int sceneType = (clipNumber - 1) % 8;
        int paletteShift = random.Next(0, 40);

        for (int frameIndex = 0; frameIndex < FramesPerClip; frameIndex++)
        {
            using SKBitmap bitmap = new SKBitmap(ScenePainter.Width, ScenePainter.Height);
            using SKCanvas canvas = new SKCanvas(bitmap);
            ScenePainter.DrawScene(canvas, sceneType, frameIndex, paletteShift);
            canvas.Flush();

            string framePath = Path.Combine(framesFolder, "frame-" + frameIndex.ToString("000") + ".png");
            using SKImage image = SKImage.FromBitmap(bitmap);
            using SKData data = image.Encode(SKEncodedImageFormat.Png, 90);
            using FileStream stream = File.OpenWrite(framePath);
            data.SaveTo(stream);
        }

        string inputPattern = Path.Combine(framesFolder, "frame-%03d.png");
        await FFMpegArguments
            .FromFileInput(inputPattern, false, options => options
                .ForceFormat("image2")
                .WithCustomArgument("-framerate " + FrameRate))
            .OutputToFile(clipPath, true, options => options
                .WithVideoCodec("libx264")
                .WithCustomArgument("-pix_fmt yuv420p"))
            .ProcessAsynchronously();

        Directory.Delete(framesFolder, true);
    }
}
