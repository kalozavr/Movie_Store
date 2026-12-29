using System.Globalization;
using Task6.Models;
using Task6.Services;

var builder = WebApplication.CreateBuilder(args);

string? port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port))
{
    builder.WebHost.UseUrls("http://0.0.0.0:" + port);
}

var app = builder.Build();

string localesFolder = Path.Combine(app.Environment.ContentRootPath, "Locales");
string clipsFolder = Path.Combine(app.Environment.WebRootPath, "clips");
string ffmpegFolder = Path.Combine(app.Environment.ContentRootPath, "ffmpeg");

LocaleCatalog localeCatalog = new LocaleCatalog(localesFolder);
ClipLibrary clipLibrary = new ClipLibrary(clipsFolder, ffmpegFolder);
await clipLibrary.EnsureCreatedAsync();

if (args.Contains("--prepare-clips"))
{
    return;
}

TrailerGenerator trailerGenerator = new TrailerGenerator(clipLibrary);
MovieGenerator movieGenerator = new MovieGenerator(localeCatalog, trailerGenerator);
FreezeFrameGenerator freezeFrameGenerator = new FreezeFrameGenerator();

app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = staticFileContext =>
    {
        staticFileContext.Context.Response.Headers.CacheControl = "no-cache, no-store, must-revalidate";
        staticFileContext.Context.Response.Headers.Pragma = "no-cache";
    }
});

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

app.MapGet("/api/freeze-frame", (string? locale, string? seed, int? index, int? movieSeed) =>
{
    string localeCode = locale ?? "en-US";
    string seedText = seed ?? "";
    int movieIndex = index ?? 1;

    if (!localeCatalog.HasLocale(localeCode))
    {
        return Results.BadRequest("Unknown locale");
    }

    if (movieIndex < 1)
    {
        return Results.BadRequest("Index must be 1 or greater");
    }

    Movie movie = movieGenerator.GenerateMovieAtIndex(localeCode, seedText, movieIndex, 5, 3);
    int seedValue = movieSeed ?? movie.Index;
    byte[] imageBytes = freezeFrameGenerator.Create(movie.Title, seedValue);
    return Results.File(imageBytes, "image/png");
});

app.Run();
