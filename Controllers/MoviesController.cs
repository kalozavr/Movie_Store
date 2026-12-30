using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Task6.Models;
using Task6.Services;

namespace Task6.Controllers;

[ApiController]
[Route("api")]
public class MoviesController : ControllerBase
{
    private readonly LocaleCatalog _localeCatalog;
    private readonly PixabayService _pixabayService;
    private readonly MovieGenerator _movieGenerator;
    private readonly FreezeFrameGenerator _freezeFrameGenerator;
    private readonly string _defaultLocale;

    public MoviesController(LocaleCatalog localeCatalog, PixabayService pixabayService, MovieGenerator movieGenerator,
        FreezeFrameGenerator freezeFrameGenerator, IConfiguration configuration)
    {
        _localeCatalog = localeCatalog;
        _pixabayService = pixabayService;
        _movieGenerator = movieGenerator;
        _freezeFrameGenerator = freezeFrameGenerator;
        _defaultLocale = configuration["DefaultLocale"] ?? "";
    }

    [HttpGet("languages")]
    public IActionResult GetLanguages()
    {
        return Ok(_localeCatalog.GetLanguageNames());
    }

    [HttpGet("locale")]
    public IActionResult GetLocale([KnownLocale] string? locale)
    {
        var localeCode = locale ?? _defaultLocale;
        return Ok(_localeCatalog.GetLocale(localeCode));
    }

    [HttpGet("movies")]
    public async Task<IActionResult> GetMovies([KnownLocale] string? locale, string? seed,
        [Range(1, int.MaxValue)] int page = 1,
        [Range(0.0, 10.0)] double likes = 5,
        [Range(0.0, 10.0)] double reviews = 3)
    {
        var localeCode = locale ?? _defaultLocale;
        var clipsByGenre = await GetClipsAsync(localeCode);
        var movies = _movieGenerator.GeneratePage(localeCode, seed ?? "", page, likes, reviews, clipsByGenre);
        return Ok(movies);
    }

    [HttpGet("freeze-frame")]
    public async Task<IActionResult> GetFreezeFrame([KnownLocale] string? locale, string? seed, [Range(1, int.MaxValue)] int index = 1)
    {
        var localeCode = locale ?? _defaultLocale;
        var clipsByGenre = await GetClipsAsync(localeCode);
        var movie = _movieGenerator.GenerateMovieAtIndex(localeCode, seed ?? "", index, 0, 0, clipsByGenre);
        var imageBytes = await _freezeFrameGenerator.CreateAsync(movie.Title, movie.Trailer.ThumbnailUrl);
        return File(imageBytes, "image/jpeg");
    }

    private async Task<Dictionary<string, List<VideoClip>>> GetClipsAsync(string localeCode)
    {
        var locale = _localeCatalog.GetLocale(localeCode);
        return await _pixabayService.GetClipsByGenreAsync(locale);
    }
}
