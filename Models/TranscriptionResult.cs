namespace LanguageAssistant.Models;

public class TranscriptionResult
{
    public string OriginalText { get; set; } = "";
    public string TranslatedText { get; set; } = "";
    public string DetectedLanguage { get; set; } = "";
    public bool IsInterim { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
