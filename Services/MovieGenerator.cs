using Bogus;
using Microsoft.AspNetCore.WebUtilities;
using Task6.Models;

namespace Task6.Services;

public class MovieGenerator
{
    public const int PageSize = 10;

    private readonly LocaleCatalog _localeCatalog;
    private readonly TrailerGenerator _trailerGenerator;

    public MovieGenerator(LocaleCatalog localeCatalog, TrailerGenerator trailerGenerator)
    {
        _localeCatalog = localeCatalog;
        _trailerGenerator = trailerGenerator;
    }

    public Movie GenerateMovieAtIndex(string localeCode, string seedText, int index, double likesAverage, double reviewsAverage, Dictionary<string, List<VideoClip>> clipsByGenre)
    {
        int pageNumber = (index - 1) / PageSize + 1;
        int indexOnPage = (index - 1) % PageSize;
        List<Movie> movies = GeneratePage(localeCode, seedText, pageNumber, likesAverage, reviewsAverage, clipsByGenre);
        return movies[indexOnPage];
    }

    public List<Movie> GeneratePage(string localeCode, string seedText, int pageNumber, double likesAverage, double reviewsAverage, Dictionary<string, List<VideoClip>> clipsByGenre)
    {
        LocaleData locale = _localeCatalog.GetLocale(localeCode);
        long userSeed = SeedHelper.HashSeedText($"{localeCode}|{seedText}");
        long pageSeed = SeedHelper.CombineWithPage(userSeed, pageNumber);
        Randomizer pageRandom = new Randomizer(SeedHelper.ToRandomSeed(pageSeed));

        List<Movie> movies = new List<Movie>();
        for (int i = 1; i <= PageSize; i++)
        {
            Movie movie = GenerateMovie(locale, pageRandom.Int(), likesAverage, reviewsAverage, clipsByGenre);
            movie.Index = (pageNumber - 1) * PageSize + i;
            movie.FreezeFrameUrl = BuildFreezeFrameUrl(localeCode, seedText, movie.Index);
            movies.Add(movie);
        }

        return movies;
    }

    private Movie GenerateMovie(LocaleData locale, int movieSeed, double likesAverage, double reviewsAverage, Dictionary<string, List<VideoClip>> clipsByGenre)
    {
        Randomizer random = new Randomizer(movieSeed);
        Randomizer likesRandom = new Randomizer(random.Int());
        Randomizer reviewsRandom = new Randomizer(random.Int());
        int trailerSeed = random.Int();

        Movie movie = new Movie
        {
            Title = GenerateTitle(locale, random),
            Year = random.Int(1980, 2026),
            Genre = random.ListItem(locale.Genres),
            Actors = GenerateActors(locale, random),
            Likes = GenerateAverageCount(likesRandom, likesAverage),
            Reviews = GenerateReviews(locale, reviewsRandom, reviewsAverage)
        };

        movie.Trailer = _trailerGenerator.Generate(locale, movie, clipsByGenre[movie.Genre], trailerSeed);
        return movie;
    }

    private string GenerateTitle(LocaleData locale, Randomizer random)
    {
        string adjective = random.ListItem(locale.TitleAdjectives);
        string noun = random.ListItem(locale.TitleNouns);
        string ending = random.ListItem(locale.TitleEndings);

        string[] titles = [$"{adjective} {noun}", $"{adjective} {noun} {ending}", $"{noun} {ending}"];
        return random.ArrayElement(titles);
    }

    private List<string> GenerateActors(LocaleData locale, Randomizer random)
    {
        Faker faker = new Faker(locale.FakerLocale) { Random = random };
        int actorCount = random.Int(2, 4);

        List<string> actors = new List<string>();
        for (int i = 0; i < actorCount; i++)
        {
            actors.Add(faker.Name.FullName());
        }

        return actors;
    }

    private List<string> GenerateReviews(LocaleData locale, Randomizer random, double reviewsAverage)
    {
        int reviewCount = GenerateAverageCount(random, reviewsAverage);

        List<string> reviews = new List<string>();
        for (int i = 0; i < reviewCount; i++)
        {
            reviews.Add(GenerateReview(locale, random));
        }

        return reviews;
    }

    private string GenerateReview(LocaleData locale, Randomizer random)
    {
        string review = random.ListItem(locale.ReviewSentences);
        if (random.Bool())
        {
            review += " " + random.ListItem(locale.ReviewSentences);
        }

        return review;
    }

    private int GenerateAverageCount(Randomizer random, double average)
    {
        int count = (int)Math.Floor(average);
        double fraction = average - count;

        if (random.Double() < fraction)
        {
            count++;
        }

        return count;
    }

    private string BuildFreezeFrameUrl(string localeCode, string seedText, int index)
    {
        Dictionary<string, string?> parameters = new Dictionary<string, string?>
        {
            ["locale"] = localeCode,
            ["seed"] = seedText,
            ["index"] = index.ToString()
        };

        return QueryHelpers.AddQueryString("/api/freeze-frame", parameters);
    }
}
