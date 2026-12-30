using Task6.Models;

namespace Task6.Services;

public class TrailerGenerator
{
    public TrailerScript Generate(LocaleData locale, Movie movie, List<VideoClip> clips, int trailerSeed)
    {
        Random random = new Random(trailerSeed);
        TrailerScript script = new TrailerScript();

        script.Scenes.Add(CreateTextScene("title", movie.Title, random, 1.3));

        int clipCount = random.Next(2, 4);
        for (int i = 0; i < clipCount; i++)
        {
            VideoClip clip = clips[random.Next(clips.Count)];
            script.Scenes.Add(CreateClipScene(clip, random));

            if (i == 0)
            {
                script.ThumbnailUrl = clip.ThumbnailUrl;
                string phrase = locale.TrailerPhrases[random.Next(locale.TrailerPhrases.Count)];
                script.Scenes.Add(CreateTextScene("phrase", phrase, random, 1.0));
            }

            if (i == 1 && movie.Actors.Count > 0)
            {
                string actorName = movie.Actors[random.Next(movie.Actors.Count)];
                script.Scenes.Add(CreateTextScene("actor", actorName, random, 1.0));
            }
        }

        script.Scenes.Add(CreateTextScene("title", movie.Title, random, 1.2));
        return script;
    }

    private TrailerScene CreateTextScene(string type, string text, Random random, double duration)
    {
        string[] animations = ["fade", "slide", "zoom", "rise"];
        string[] transitions = ["cut", "fade", "wipe"];
        string[] colors = ["#ffffff", "#f5d76e", "#f2f2f2", "#ffd27a"];

        TrailerScene scene = new TrailerScene();
        scene.Type = type;
        scene.Text = text;
        scene.Animation = animations[random.Next(animations.Length)];
        scene.Transition = transitions[random.Next(transitions.Length)];
        scene.Duration = duration;
        scene.FontSize = random.Next(28, 46);
        scene.TextColor = colors[random.Next(colors.Length)];
        return scene;
    }

    private TrailerScene CreateClipScene(VideoClip clip, Random random)
    {
        string[] transitions = ["cut", "fade", "wipe"];

        TrailerScene scene = new TrailerScene();
        scene.Type = "clip";
        scene.ClipNumber = clip.Id;
        scene.Text = clip.VideoUrl;
        scene.Transition = transitions[random.Next(transitions.Length)];
        scene.Duration = 1.4 + random.NextDouble() * 0.4;
        scene.Zoom = 1.0 + random.NextDouble() * 0.25;
        scene.Speed = 0.85 + random.NextDouble() * 0.4;
        scene.Hue = random.Next(-25, 26);
        scene.Saturation = 0.85 + random.NextDouble() * 0.4;
        scene.Brightness = 0.9 + random.NextDouble() * 0.25;
        return scene;
    }
}
