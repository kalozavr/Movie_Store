using System.Text.Json;
using Task6.Models;

namespace Task6.Services;

public class LocaleCatalog
{
    private readonly Dictionary<string, LocaleData> locales = new Dictionary<string, LocaleData>();

    public LocaleCatalog(string localesFolder)
    {
        JsonSerializerOptions options = new JsonSerializerOptions();
        options.PropertyNameCaseInsensitive = true;

        string[] files = Directory.GetFiles(localesFolder, "*.json");
        foreach (string file in files)
        {
            string json = File.ReadAllText(file);
            LocaleData? locale = JsonSerializer.Deserialize<LocaleData>(json, options);
            if (locale == null)
            {
                throw new InvalidOperationException("Could not read locale file: " + file);
            }

            string localeCode = Path.GetFileNameWithoutExtension(file);
            locales[localeCode] = locale;
        }
    }

    public bool HasLocale(string localeCode)
    {
        return locales.ContainsKey(localeCode);
    }

    public LocaleData GetLocale(string localeCode)
    {
        return locales[localeCode];
    }

    public Dictionary<string, string> GetLanguageNames()
    {
        Dictionary<string, string> names = new Dictionary<string, string>();
        foreach (KeyValuePair<string, LocaleData> pair in locales)
        {
            names[pair.Key] = pair.Value.LanguageName;
        }

        return names;
    }
}
