using SkiaSharp;

namespace Task6.Services;

public class FreezeFrameGenerator
{
    public byte[] Create(string title, int movieSeed)
    {
        Random random = new Random(movieSeed);
        int sceneType = random.Next(0, 8);
        int frameIndex = random.Next(0, ClipLibrary.FramesPerClip);

        using SKBitmap bitmap = new SKBitmap(ScenePainter.Width, ScenePainter.Height);
        using SKCanvas canvas = new SKCanvas(bitmap);
        int paletteShift = random.Next(0, 40);
        ScenePainter.DrawScene(canvas, sceneType, frameIndex, paletteShift);
        ScenePainter.DrawTitle(canvas, title);
        canvas.Flush();

        using SKImage image = SKImage.FromBitmap(bitmap);
        using SKData data = image.Encode(SKEncodedImageFormat.Png, 90);
        return data.ToArray();
    }
}
