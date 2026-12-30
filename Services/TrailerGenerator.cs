using Bogus;
using Task6.Models;

namespace Task6.Services;

public class TrailerGenerator
{
    private static readonly string[] Animations = ["fade", "slide", "zoom", "rise"];
    private static readonly string[] Transitions = ["cut", "fade", "wipe"];
    private static readonly string[] TextColors = ["#ffffff", "#f5d76e", "#f2f2f2", "#ffd27a"];

    public TrailerScript Generate(LocaleData locale, Movie movie, List<VideoClip> clips, int trailerSeed)
    {
        Randomizer random = new Randomizer(trailerSeed);
        TrailerScript script = new TrailerScript();

        script.Scenes.Add(CreateTextScene("title", movie.Title, random, 1.3));

        int clipCount = random.Int(2, 3);
        for (int i = 0; i < clipCount; i++)
        {
            VideoClip clip = random.ListItem(clips);
            script.Scenes.Add(CreateClipScene(clip, random));

            if (i == 0)
            {
                script.ThumbnailUrl = clip.ThumbnailUrl;
                string phrase = random.ListItem(locale.TrailerPhrases);
                script.Scenes.Add(CreateTextScene("phrase", phrase, random, 1.0));
            }

            if (i == 1 && movie.Actors.Count > 0)
            {
                string actorName = random.ListItem(movie.Actors);
                script.Scenes.Add(CreateTextScene("actor", actorName, random, 1.0));
            }
        }

        script.Scenes.Add(CreateTextScene("title", movie.Title, random, 1.2));
        return script;
    }

    private TrailerScene CreateTextScene(string type, string text, Randomizer random, double duration)
    {
        return new TrailerScene
        {
            Type = type,
            Text = text,
            Animation = random.ArrayElement(Animations),
            Transition = random.ArrayElement(Transitions),
            Duration = duration,
            FontSize = random.Int(28, 45),
            TextColor = random.ArrayElement(TextColors)
        };
    }

    private TrailerScene CreateClipScene(VideoClip clip, Randomizer random)
    {
        return new TrailerScene
        {
            Type = "clip",
            ClipNumber = clip.Id,
            Text = clip.VideoUrl,
            Transition = random.ArrayElement(Transitions),
            Duration = random.Double(1.4, 1.8),
            Zoom = random.Double(1.0, 1.25),
            Speed = random.Double(0.85, 1.25),
            Hue = random.Int(-25, 25),
            Saturation = random.Double(0.85, 1.25),
            Brightness = random.Double(0.9, 1.15)
        };
    }
}
