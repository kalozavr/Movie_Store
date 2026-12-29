using System.Globalization;
using Task6.Models;
using Task6.Services;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

string localesFolder = Path.Combine(app.Environment.ContentRootPath, "Locales");
LocaleCatalog localeCatalog = new LocaleCatalog(localesFolder);
MovieGenerator movieGenerator = new MovieGenerator(localeCatalog);

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/languages", () =>
{
    return Results.Ok(localeCatalog.GetLanguageNames());
});

app.MapGet("/api/locale", (string? locale) =>
{
    string localeCode = locale ?? "en-US";
    if (!localeCatalog.HasLocale(localeCode))
    {
        return Results.BadRequest("Unknown locale");
    }

    LocaleData localeData = localeCatalog.GetLocale(localeCode);
    return Results.Ok(localeData);
});

app.MapGet("/api/movies", (string? locale, string? seed, int? page, string? likes, string? reviews) =>
{
    string localeCode = locale ?? "en-US";
    string seedText = seed ?? "";
    int pageNumber = page ?? 1;

    if (!localeCatalog.HasLocale(localeCode))
    {
        return Results.BadRequest("Unknown locale");
    }

    if (pageNumber < 1)
    {
        return Results.BadRequest("Page must be 1 or greater");
    }

    double likesAverage = 5;
    if (!string.IsNullOrWhiteSpace(likes))
    {
        bool likesParsed = double.TryParse(likes, NumberStyles.Float, CultureInfo.InvariantCulture, out likesAverage);
        if (!likesParsed)
        {
            return Results.BadRequest("Likes must be a number");
        }
    }

    double reviewsAverage = 3;
    if (!string.IsNullOrWhiteSpace(reviews))
    {
        bool reviewsParsed = double.TryParse(reviews, NumberStyles.Float, CultureInfo.InvariantCulture, out reviewsAverage);
        if (!reviewsParsed)
        {
            return Results.BadRequest("Reviews must be a number");
        }
    }

    if (likesAverage < 0 || likesAverage > 10 || reviewsAverage < 0 || reviewsAverage > 10)
    {
        return Results.BadRequest("Likes and reviews must be between 0 and 10");
    }

    List<Movie> movies = movieGenerator.GeneratePage(localeCode, seedText, pageNumber, likesAverage, reviewsAverage);
    return Results.Ok(movies);
});

app.Run();
