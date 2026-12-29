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

app.MapGet("/api/movies", (string? locale, string? seed, int? page) =>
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

    List<Movie> movies = movieGenerator.GeneratePage(localeCode, seedText, pageNumber);
    return Results.Ok(movies);
});

app.Run();
