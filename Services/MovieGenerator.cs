using Bogus;
using Task6.Models;

namespace Task6.Services;

public class MovieGenerator
{
    public const int PageSize = 10;

    private readonly LocaleCatalog localeCatalog;
    private readonly TrailerGenerator trailerGenerator;

    public MovieGenerator(LocaleCatalog localeCatalog, TrailerGenerator trailerGenerator)
    {
        this.localeCatalog = localeCatalog;
        this.trailerGenerator = trailerGenerator;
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
        LocaleData locale = localeCatalog.GetLocale(localeCode);
        long userSeed = SeedHelper.HashSeedText(localeCode + "|" + seedText);
        long pageSeed = SeedHelper.CombineWithPage(userSeed, pageNumber);
        Random pageRandom = new Random(SeedHelper.ToRandomSeed(pageSeed));

        List<Movie> movies = new List<Movie>();
        for (int i = 0; i < PageSize; i++)
        {
            int movieSeed = pageRandom.Next();
            int index = (pageNumber - 1) * PageSize + i + 1;
            Movie movie = GenerateMovie(locale, localeCode, seedText, movieSeed, index, likesAverage, reviewsAverage, clipsByGenre);
            movies.Add(movie);
        }

        return movies;
    }

    private Movie GenerateMovie(LocaleData locale, string localeCode, string seedText, int movieSeed, int index, double likesAverage, double reviewsAverage, Dictionary<string, List<VideoClip>> clipsByGenre)
    {
        Random random = new Random(movieSeed);
        Faker faker = new Faker(locale.FakerLocale);
        faker.Random = new Randomizer(movieSeed);

        Movie movie = new Movie();
        movie.Index = index;
        movie.Title = GenerateTitle(locale, random);
        movie.Year = random.Next(1980, 2027);
        movie.Genre = locale.Genres[random.Next(locale.Genres.Count)];

        int actorCount = random.Next(2, 5);
        for (int i = 0; i < actorCount; i++)
        {
            movie.Actors.Add(faker.Name.FullName());
        }

        int likesSeed = random.Next();
        int reviewsSeed = random.Next();
        int trailerSeed = random.Next();
        Random likesRandom = new Random(likesSeed);
        Random reviewsRandom = new Random(reviewsSeed);

        movie.Likes = GenerateAverageCount(likesRandom, likesAverage);
        int reviewCount = GenerateAverageCount(reviewsRandom, reviewsAverage);
        for (int i = 0; i < reviewCount; i++)
        {
            movie.Reviews.Add(GenerateReview(locale, reviewsRandom));
        }

        movie.Trailer = trailerGenerator.Generate(locale, movie, clipsByGenre[movie.Genre], trailerSeed);
        movie.FreezeFrameUrl = "/api/freeze-frame?locale=" + Uri.EscapeDataString(localeCode)
            + "&seed=" + Uri.EscapeDataString(seedText)
            + "&index=" + index;

        return movie;
    }

    private int GenerateAverageCount(Random random, double average)
    {
        int wholeCount = (int)Math.Floor(average);
        double fraction = average - wholeCount;
        int count = wholeCount;

        if (random.NextDouble() < fraction)
        {
            count++;
        }

        return count;
    }

    private string GenerateReview(LocaleData locale, Random random)
    {
        string firstSentence = locale.ReviewSentences[random.Next(locale.ReviewSentences.Count)];
        if (random.Next(2) == 0)
        {
            return firstSentence;
        }

        string secondSentence = locale.ReviewSentences[random.Next(locale.ReviewSentences.Count)];
        return firstSentence + " " + secondSentence;
    }

    private string GenerateTitle(LocaleData locale, Random random)
    {
        string adjective = locale.TitleAdjectives[random.Next(locale.TitleAdjectives.Count)];
        string noun = locale.TitleNouns[random.Next(locale.TitleNouns.Count)];
        string ending = locale.TitleEndings[random.Next(locale.TitleEndings.Count)];
        int titleStyle = random.Next(3);

        if (titleStyle == 0)
        {
            return adjective + " " + noun;
        }

        if (titleStyle == 1)
        {
            return adjective + " " + noun + " " + ending;
        }

        return noun + " " + ending;
    }
}
