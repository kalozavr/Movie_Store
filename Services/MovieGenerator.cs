using Bogus;
using Task6.Models;

namespace Task6.Services;

public class MovieGenerator
{
    public const int PageSize = 10;

    private readonly LocaleCatalog localeCatalog;

    public MovieGenerator(LocaleCatalog localeCatalog)
    {
        this.localeCatalog = localeCatalog;
    }

    public List<Movie> GeneratePage(string localeCode, string seedText, int pageNumber)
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
            Movie movie = GenerateMovie(locale, movieSeed, index);
            movies.Add(movie);
        }

        return movies;
    }

    private Movie GenerateMovie(LocaleData locale, int movieSeed, int index)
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

        return movie;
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
