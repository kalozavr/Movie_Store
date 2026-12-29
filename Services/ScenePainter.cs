using SkiaSharp;

namespace Task6.Services;

public static class ScenePainter
{
    public const int Width = 640;
    public const int Height = 360;

    public static void DrawScene(SKCanvas canvas, int sceneType, int frameIndex, int paletteShift)
    {
        float motion = frameIndex * 2.4f;

        if (sceneType == 0)
        {
            DrawCity(canvas, motion, paletteShift);
        }
        else if (sceneType == 1)
        {
            DrawOcean(canvas, motion, paletteShift);
        }
        else if (sceneType == 2)
        {
            DrawForest(canvas, motion, paletteShift);
        }
        else if (sceneType == 3)
        {
            DrawDesert(canvas, motion, paletteShift);
        }
        else if (sceneType == 4)
        {
            DrawNightRoad(canvas, motion, paletteShift);
        }
        else if (sceneType == 5)
        {
            DrawMountains(canvas, motion, paletteShift);
        }
        else if (sceneType == 6)
        {
            DrawHarbor(canvas, motion, paletteShift);
        }
        else
        {
            DrawFields(canvas, motion, paletteShift);
        }
    }

    public static void DrawTitle(SKCanvas canvas, string title)
    {
        string fontFamily = "DejaVu Sans";
        if (OperatingSystem.IsWindows())
        {
            fontFamily = "Segoe UI";
        }

        using SKTypeface typeface = SKTypeface.FromFamilyName(fontFamily);
        using SKFont font = new SKFont(typeface, 34);
        using SKPaint textPaint = new SKPaint();
        textPaint.Color = SKColors.White;
        textPaint.IsAntialias = true;

        using SKPaint shadowPaint = new SKPaint();
        shadowPaint.Color = new SKColor(0, 0, 0, 180);
        shadowPaint.IsAntialias = true;

        using SKPaint barPaint = new SKPaint();
        barPaint.Color = new SKColor(0, 0, 0, 140);

        canvas.DrawRect(new SKRect(0, Height - 78, Width, Height), barPaint);
        canvas.DrawText(title, Width / 2f + 2, Height - 32, SKTextAlign.Center, font, shadowPaint);
        canvas.DrawText(title, Width / 2f, Height - 34, SKTextAlign.Center, font, textPaint);
    }

    private static void DrawCity(SKCanvas canvas, float motion, int paletteShift)
    {
        canvas.Clear(new SKColor((byte)(70 + paletteShift), 140, 210));
        DrawSun(canvas, 520 - motion * 0.3f, 70, 34);
        DrawCloud(canvas, 80 + motion, 60);
        DrawCloud(canvas, 260 + motion * 0.6f, 90);

        using SKPaint buildingPaint = new SKPaint();
        buildingPaint.Color = new SKColor(45, 52, 70);
        using SKPaint windowPaint = new SKPaint();
        windowPaint.Color = new SKColor(240, 220, 120);

        int[] heights = [140, 190, 120, 210, 160, 180, 130, 200];
        for (int i = 0; i < heights.Length; i++)
        {
            float x = i * 80 - (motion % 80);
            float top = Height - heights[i];
            canvas.DrawRect(new SKRect(x, top, x + 62, Height), buildingPaint);

            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 2; col++)
                {
                    float windowX = x + 12 + col * 24;
                    float windowY = top + 16 + row * 28;
                    canvas.DrawRect(new SKRect(windowX, windowY, windowX + 12, windowY + 16), windowPaint);
                }
            }
        }
    }

    private static void DrawOcean(SKCanvas canvas, float motion, int paletteShift)
    {
        canvas.Clear(new SKColor((byte)(90 + paletteShift), 170, 230));
        DrawSun(canvas, 120, 70, 30);

        using SKPaint waterPaint = new SKPaint();
        waterPaint.Color = new SKColor(20, 90, 150);
        canvas.DrawRect(new SKRect(0, 210, Width, Height), waterPaint);

        using SKPaint wavePaint = new SKPaint();
        wavePaint.Color = new SKColor(180, 220, 240);
        wavePaint.StrokeWidth = 3;
        wavePaint.IsStroke = true;
        wavePaint.IsAntialias = true;

        for (int i = 0; i < 6; i++)
        {
            float y = 230 + i * 18;
            using SKPathBuilder waveBuilder = new SKPathBuilder();
            waveBuilder.MoveTo(-40 + (motion % 40), y);
            for (int x = 0; x <= Width + 40; x += 40)
            {
                waveBuilder.QuadTo(x + 20, y - 8, x + 40, y);
            }
            using SKPath wave = waveBuilder.Snapshot();
            canvas.DrawPath(wave, wavePaint);
        }

        using SKPaint boatPaint = new SKPaint();
        boatPaint.Color = new SKColor(120, 50, 40);
        float boatX = 180 + motion;
        canvas.DrawRect(new SKRect(boatX, 188, boatX + 70, 208), boatPaint);
        canvas.DrawRect(new SKRect(boatX + 28, 158, boatX + 36, 188), boatPaint);
    }

    private static void DrawForest(SKCanvas canvas, float motion, int paletteShift)
    {
        canvas.Clear(new SKColor((byte)(120 + paletteShift), 190, 230));
        using SKPaint groundPaint = new SKPaint();
        groundPaint.Color = new SKColor(46, 110, 52);
        canvas.DrawRect(new SKRect(0, 250, Width, Height), groundPaint);

        using SKPaint trunkPaint = new SKPaint();
        trunkPaint.Color = new SKColor(90, 55, 30);
        using SKPaint leafPaint = new SKPaint();
        leafPaint.Color = new SKColor(30, 120, 50);

        for (int i = 0; i < 9; i++)
        {
            float x = i * 78 - (motion % 78);
            canvas.DrawRect(new SKRect(x + 28, 190, x + 42, 270), trunkPaint);
            canvas.DrawCircle(x + 35, 175, 38, leafPaint);
            canvas.DrawCircle(x + 18, 195, 26, leafPaint);
            canvas.DrawCircle(x + 52, 195, 26, leafPaint);
        }
    }

    private static void DrawDesert(SKCanvas canvas, float motion, int paletteShift)
    {
        canvas.Clear(new SKColor(240, (byte)(190 + paletteShift / 2), 110));
        DrawSun(canvas, 500, 64, 36);

        using SKPaint dunePaint = new SKPaint();
        dunePaint.Color = new SKColor(214, 164, 84);
        using SKPathBuilder duneBuilder = new SKPathBuilder();
        duneBuilder.MoveTo(0, 250);
        duneBuilder.QuadTo(160, 190, 320, 250);
        duneBuilder.QuadTo(480, 300, 640, 230);
        duneBuilder.LineTo(640, Height);
        duneBuilder.LineTo(0, Height);
        duneBuilder.Close();
        using SKPath dune = duneBuilder.Snapshot();
        canvas.DrawPath(dune, dunePaint);

        using SKPaint cactusPaint = new SKPaint();
        cactusPaint.Color = new SKColor(40, 120, 60);
        float cactusX = 140 - (motion % 40);
        canvas.DrawRect(new SKRect(cactusX, 200, cactusX + 16, 270), cactusPaint);
        canvas.DrawRect(new SKRect(cactusX - 18, 220, cactusX, 232), cactusPaint);
        canvas.DrawRect(new SKRect(cactusX + 16, 214, cactusX + 34, 226), cactusPaint);
    }

    private static void DrawNightRoad(SKCanvas canvas, float motion, int paletteShift)
    {
        canvas.Clear(new SKColor(12, 16, (byte)(40 + paletteShift / 2)));
        using SKPaint moonPaint = new SKPaint();
        moonPaint.Color = new SKColor(230, 230, 210);
        canvas.DrawCircle(540, 60, 24, moonPaint);

        using SKPaint roadPaint = new SKPaint();
        roadPaint.Color = new SKColor(40, 40, 46);
        canvas.DrawRect(new SKRect(0, 230, Width, Height), roadPaint);

        using SKPaint linePaint = new SKPaint();
        linePaint.Color = new SKColor(230, 210, 80);
        for (int i = 0; i < 8; i++)
        {
            float x = i * 90 - (motion * 2 % 90);
            canvas.DrawRect(new SKRect(x, 288, x + 40, 300), linePaint);
        }

        using SKPaint carPaint = new SKPaint();
        carPaint.Color = new SKColor(180, 40, 40);
        float carX = 80 + motion * 1.5f;
        canvas.DrawRect(new SKRect(carX, 246, carX + 70, 276), carPaint);
        canvas.DrawCircle(carX + 16, 276, 8, linePaint);
        canvas.DrawCircle(carX + 54, 276, 8, linePaint);
    }

    private static void DrawMountains(SKCanvas canvas, float motion, int paletteShift)
    {
        canvas.Clear(new SKColor((byte)(100 + paletteShift), 170, 220));
        DrawCloud(canvas, 100 + motion * 0.5f, 70);
        DrawSun(canvas, 80, 58, 26);

        using SKPaint backPaint = new SKPaint();
        backPaint.Color = new SKColor(90, 110, 140);
        using SKPathBuilder backBuilder = new SKPathBuilder();
        backBuilder.MoveTo(0, 250);
        backBuilder.LineTo(140, 120);
        backBuilder.LineTo(280, 250);
        backBuilder.LineTo(430, 100);
        backBuilder.LineTo(640, 250);
        backBuilder.LineTo(640, Height);
        backBuilder.LineTo(0, Height);
        backBuilder.Close();
        using SKPath back = backBuilder.Snapshot();
        canvas.DrawPath(back, backPaint);

        using SKPaint frontPaint = new SKPaint();
        frontPaint.Color = new SKColor(60, 80, 70);
        using SKPathBuilder frontBuilder = new SKPathBuilder();
        frontBuilder.MoveTo(0, 290);
        frontBuilder.LineTo(180, 170);
        frontBuilder.LineTo(360, 290);
        frontBuilder.LineTo(520, 160);
        frontBuilder.LineTo(640, 290);
        frontBuilder.LineTo(640, Height);
        frontBuilder.LineTo(0, Height);
        frontBuilder.Close();
        using SKPath front = frontBuilder.Snapshot();
        canvas.DrawPath(front, frontPaint);
    }

    private static void DrawHarbor(SKCanvas canvas, float motion, int paletteShift)
    {
        canvas.Clear(new SKColor((byte)(80 + paletteShift), 150, 200));
        DrawSun(canvas, 90, 64, 28);

        using SKPaint waterPaint = new SKPaint();
        waterPaint.Color = new SKColor(30, 80, 120);
        canvas.DrawRect(new SKRect(0, 230, Width, Height), waterPaint);

        using SKPaint dockPaint = new SKPaint();
        dockPaint.Color = new SKColor(110, 80, 50);
        canvas.DrawRect(new SKRect(0, 210, Width, 236), dockPaint);

        using SKPaint shipPaint = new SKPaint();
        shipPaint.Color = new SKColor(50, 50, 60);
        float shipX = 220 + motion * 0.8f;
        canvas.DrawRect(new SKRect(shipX, 176, shipX + 120, 214), shipPaint);
        canvas.DrawRect(new SKRect(shipX + 40, 140, shipX + 78, 176), shipPaint);

        using SKPaint cratePaint = new SKPaint();
        cratePaint.Color = new SKColor(170, 120, 60);
        canvas.DrawRect(new SKRect(40, 176, 78, 210), cratePaint);
        canvas.DrawRect(new SKRect(86, 184, 120, 210), cratePaint);
    }

    private static void DrawFields(SKCanvas canvas, float motion, int paletteShift)
    {
        canvas.Clear(new SKColor((byte)(110 + paletteShift), 180, 230));
        DrawCloud(canvas, 300 + motion * 0.4f, 58);
        DrawSun(canvas, 540, 62, 30);

        using SKPaint fieldPaint = new SKPaint();
        fieldPaint.Color = new SKColor(90, 150, 50);
        canvas.DrawRect(new SKRect(0, 200, Width, Height), fieldPaint);

        using SKPaint rowPaint = new SKPaint();
        rowPaint.Color = new SKColor(70, 120, 40);
        rowPaint.StrokeWidth = 4;
        rowPaint.IsStroke = true;
        for (int i = 0; i < 10; i++)
        {
            float y = 214 + i * 14;
            canvas.DrawLine(0, y, Width, y + 8, rowPaint);
        }

        using SKPaint barnPaint = new SKPaint();
        barnPaint.Color = new SKColor(150, 40, 40);
        canvas.DrawRect(new SKRect(70, 150, 170, 220), barnPaint);
        using SKPathBuilder roofBuilder = new SKPathBuilder();
        roofBuilder.MoveTo(60, 150);
        roofBuilder.LineTo(120, 112);
        roofBuilder.LineTo(180, 150);
        roofBuilder.Close();
        using SKPath roof = roofBuilder.Snapshot();
        canvas.DrawPath(roof, barnPaint);
    }

    private static void DrawSun(SKCanvas canvas, float x, float y, float radius)
    {
        using SKPaint sunPaint = new SKPaint();
        sunPaint.Color = new SKColor(255, 214, 90);
        sunPaint.IsAntialias = true;
        canvas.DrawCircle(x, y, radius, sunPaint);
    }

    private static void DrawCloud(SKCanvas canvas, float x, float y)
    {
        using SKPaint cloudPaint = new SKPaint();
        cloudPaint.Color = new SKColor(255, 255, 255, 220);
        cloudPaint.IsAntialias = true;
        canvas.DrawCircle(x, y, 18, cloudPaint);
        canvas.DrawCircle(x + 20, y - 6, 22, cloudPaint);
        canvas.DrawCircle(x + 42, y, 16, cloudPaint);
    }
}
