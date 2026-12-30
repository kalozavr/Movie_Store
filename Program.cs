using Microsoft.Extensions.Caching.Memory;
using Task6.Services;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

var pixabayApiKey = builder.Configuration["Pixabay:ApiKey"] ?? "";
var localesFolder = Path.Combine(builder.Environment.ContentRootPath, "Locales");

builder.Services.AddControllers();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton(new LocaleCatalog(localesFolder));
builder.Services.AddSingleton(services => new PixabayService(services.GetRequiredService<IMemoryCache>(), pixabayApiKey));
builder.Services.AddSingleton<TrailerGenerator>();
builder.Services.AddSingleton<MovieGenerator>();
builder.Services.AddSingleton<FreezeFrameGenerator>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = staticFileContext =>
    {
        staticFileContext.Context.Response.Headers.CacheControl = "no-cache, no-store, must-revalidate";
        staticFileContext.Context.Response.Headers.Pragma = "no-cache";
    }
});

app.MapControllers();

app.Run();
