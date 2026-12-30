using System.Text.Json;
using Task6.Models;

namespace Task6.Services;

public class LocaleCatalog
{
    private readonly Dictionary<string, LocaleData> _locales = new Dictionary<string, LocaleData>();

    public LocaleCatalog(string localesFolder)
    {
        JsonSerializerOptions options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        foreach (string file in Directory.GetFiles(localesFolder, "*.json"))
        {
            string json = File.ReadAllText(file);
            LocaleData? locale = JsonSerializer.Deserialize<LocaleData>(json, options);
            if (locale == null)
            {
                throw new InvalidOperationException($"Could not read locale file: {file}");
            }

            _locales[Path.GetFileNameWithoutExtension(file)] = locale;
        }
    }

    public bool HasLocale(string localeCode)
    {
        return _locales.ContainsKey(localeCode);
    }

    public LocaleData GetLocale(string localeCode)
    {
        return _locales[localeCode];
    }

    public Dictionary<string, string> GetLanguageNames()
    {
        return _locales.ToDictionary(pair => pair.Key, pair => pair.Value.LanguageName);
    }
}
