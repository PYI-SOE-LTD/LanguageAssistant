namespace LanguageAssistant.Models;

/// <param name="Locale">BCP-47 locale for speech recognition/TTS (empty = not supported)</param>
/// <param name="TranslationCode">Azure Speech Translation target code (empty = translation not supported)</param>
/// <param name="Name">Display name</param>
/// <param name="VoiceName">Azure TTS neural voice name (empty = TTS not supported)</param>
public record LanguageOption(
    string Locale,
    string TranslationCode,
    string Name,
    string VoiceName
)
{
    /// <summary>Full voice I/O: speech recognition + translation + TTS.</summary>
    public bool HasFullSupport => HasSpeechRecognition && HasTranslation && HasTts;

    /// <summary>Can be listened to / spoken from microphone.</summary>
    public bool HasSpeechRecognition => !string.IsNullOrEmpty(Locale);

    /// <summary>Supported as Azure Speech Translation target.</summary>
    public bool HasTranslation => !string.IsNullOrEmpty(TranslationCode);

    /// <summary>Supports Azure Neural TTS playback.</summary>
    public bool HasTts => !string.IsNullOrEmpty(VoiceName);
}
