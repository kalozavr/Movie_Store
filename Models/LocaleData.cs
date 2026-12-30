namespace Task6.Models;

public class LocaleData
{
    public string FakerLocale { get; set; } = "";
    public string LanguageName { get; set; } = "";
    public Dictionary<string, string> Ui { get; set; } = new Dictionary<string, string>();
    public List<string> TitleAdjectives { get; set; } = new List<string>();
    public List<string> TitleNouns { get; set; } = new List<string>();
    public List<string> TitleEndings { get; set; } = new List<string>();
    public List<string> Genres { get; set; } = new List<string>();
    public List<string> ReviewSentences { get; set; } = new List<string>();
    public List<string> TrailerPhrases { get; set; } = new List<string>();
    public Dictionary<string, VideoSearch> VideoSearches { get; set; } = new Dictionary<string, VideoSearch>();
}
