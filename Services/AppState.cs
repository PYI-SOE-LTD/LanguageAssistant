using LanguageAssistant.Models;

namespace LanguageAssistant.Services;

/// <summary>
/// Language data sourced from official Azure Speech Service documentation:
/// https://learn.microsoft.com/en-us/azure/ai-services/speech-service/language-support
///
/// Three tiers:
///   Full support      — Locale + TranslationCode + VoiceName  (speech recognition, translation, TTS)
///   Recognition+TTS   — Locale + VoiceName only               (no Azure Speech Translation target)
///   Translation-only  — TranslationCode only                  (text translation target, no voice I/O)
///
/// The first 10 entries with HasSpeechRecognition=true are used for auto language detection
/// (Azure SDK limit: 10 locales max with Continuous LID mode).
/// </summary>
public class AppState
{
    public static readonly List<LanguageOption> Languages = new()
    {
        // ── Top 10 — used for automatic language detection (most common worldwide) ──────
        new("en-US",       "en",      "English (US)",              "en-US-JennyNeural"),
        new("zh-CN",       "zh-Hans", "Chinese (Simplified)",      "zh-CN-XiaoxiaoNeural"),
        new("es-ES",       "es",      "Spanish (Spain)",           "es-ES-ElviraNeural"),
        new("ar-SA",       "ar",      "Arabic (Saudi Arabia)",     "ar-SA-ZariyahNeural"),
        new("fr-FR",       "fr",      "French",                    "fr-FR-DeniseNeural"),
        new("de-DE",       "de",      "German",                    "de-DE-KatjaNeural"),
        new("pt-BR",       "pt",      "Portuguese (Brazil)",       "pt-BR-FranciscaNeural"),
        new("ru-RU",       "ru",      "Russian",                   "ru-RU-SvetlanaNeural"),
        new("ja-JP",       "ja",      "Japanese",                  "ja-JP-NanamiNeural"),
        new("hi-IN",       "hi",      "Hindi",                     "hi-IN-AnanyaNeural"),

        // ── Full support — alphabetical ───────────────────────────────────────────────
        new("af-ZA",       "af",      "Afrikaans",                 "af-ZA-AdriNeural"),
        new("sq-AL",       "sq",      "Albanian",                  "sq-AL-AnilaNeural"),
        new("am-ET",       "am",      "Amharic",                   "am-ET-MekdesNeural"),
        new("ar-AE",       "ar",      "Arabic (UAE)",              "ar-AE-FatimaNeural"),
        new("ar-EG",       "ar",      "Arabic (Egypt)",            "ar-EG-SalmaNeural"),
        new("ar-IQ",       "ar",      "Arabic (Iraq)",             "ar-IQ-RanaNeural"),
        new("ar-MA",       "ar",      "Arabic (Morocco)",          "ar-MA-MounaNeural"),
        new("ar-YE",       "ar",      "Arabic (Yemen)",            "ar-YE-MaryamNeural"),
        new("hy-AM",       "hy",      "Armenian",                  "hy-AM-AnahitNeural"),
        new("as-IN",       "as",      "Assamese",                  "as-IN-YashicaNeural"),
        new("az-AZ",       "az",      "Azerbaijani",               "az-AZ-BanuNeural"),
        new("bn-BD",       "bn",      "Bangla (Bangladesh)",       "bn-BD-NabanitaNeural"),
        new("bn-IN",       "bn",      "Bengali (India)",           "bn-IN-TanishaaNeural"),
        new("bs-BA",       "bs",      "Bosnian",                   "bs-BA-VesnaNeural"),
        new("bg-BG",       "bg",      "Bulgarian",                 "bg-BG-KalinaNeural"),
        new("yue-CN",      "yue",     "Cantonese (Simplified)",    "yue-CN-XiaoMinNeural"),
        new("zh-HK",       "yue",     "Cantonese (Traditional)",   "zh-HK-HiuMaanNeural"),
        new("ca-ES",       "ca",      "Catalan",                   "ca-ES-JoanaNeural"),
        new("zh-TW",       "zh-Hant", "Chinese (Traditional)",     "zh-TW-HsiaoChenNeural"),
        new("hr-HR",       "hr",      "Croatian",                  "hr-HR-GabrijelaNeural"),
        new("cs-CZ",       "cs",      "Czech",                     "cs-CZ-VlastaNeural"),
        new("da-DK",       "da",      "Danish",                    "da-DK-ChristelNeural"),
        new("nl-BE",       "nl",      "Dutch (Belgium)",           "nl-BE-DenaNeural"),
        new("nl-NL",       "nl",      "Dutch (Netherlands)",       "nl-NL-FennaNeural"),
        new("en-AU",       "en",      "English (Australia)",       "en-AU-NatashaNeural"),
        new("en-CA",       "en",      "English (Canada)",          "en-CA-ClaraNeural"),
        new("en-GB",       "en",      "English (UK)",              "en-GB-SoniaNeural"),
        new("en-IN",       "en",      "English (India)",           "en-IN-NeerjaNeural"),
        new("et-EE",       "et",      "Estonian",                  "et-EE-AnuNeural"),
        new("fil-PH",      "fil",     "Filipino",                  "fil-PH-BlessicaNeural"),
        new("fi-FI",       "fi",      "Finnish",                   "fi-FI-SelmaNeural"),
        new("fr-BE",       "fr",      "French (Belgium)",          "fr-BE-CharlineNeural"),
        new("fr-CA",       "fr-ca",   "French (Canada)",           "fr-CA-SylvieNeural"),
        new("fr-CH",       "fr",      "French (Switzerland)",      "fr-CH-ArianeNeural"),
        new("de-AT",       "de",      "German (Austria)",          "de-AT-IngridNeural"),
        new("de-CH",       "de",      "German (Switzerland)",      "de-CH-LeniNeural"),
        new("el-GR",       "el",      "Greek",                     "el-GR-AthinaNeural"),
        new("gu-IN",       "gu",      "Gujarati",                  "gu-IN-DhwaniNeural"),
        new("he-IL",       "he",      "Hebrew",                    "he-IL-HilaNeural"),
        new("hu-HU",       "hu",      "Hungarian",                 "hu-HU-NoemiNeural"),
        new("is-IS",       "is",      "Icelandic",                 "is-IS-GudrunNeural"),
        new("id-ID",       "id",      "Indonesian",                "id-ID-GadisNeural"),
        new("iu-Cans-CA",  "iu",      "Inuktitut (Syllabics)",     "iu-Cans-CA-SiqiniqNeural"),
        new("iu-Latn-CA",  "iu",      "Inuktitut (Latin)",         "iu-Latn-CA-SiqiniqNeural"),
        new("ga-IE",       "ga",      "Irish",                     "ga-IE-OrlaNeural"),
        new("it-IT",       "it",      "Italian",                   "it-IT-ElsaNeural"),
        new("kn-IN",       "kn",      "Kannada",                   "kn-IN-SapnaNeural"),
        new("kk-KZ",       "kk",      "Kazakh",                    "kk-KZ-AigulNeural"),
        new("km-KH",       "km",      "Khmer",                     "km-KH-SreymomNeural"),
        new("ko-KR",       "ko",      "Korean",                    "ko-KR-SunHiNeural"),
        new("lo-LA",       "lo",      "Lao",                       "lo-LA-KeomanyNeural"),
        new("lv-LV",       "lv",      "Latvian",                   "lv-LV-EveritaNeural"),
        new("lt-LT",       "lt",      "Lithuanian",                "lt-LT-OnaNeural"),
        new("ms-MY",       "ms",      "Malay",                     "ms-MY-YasminNeural"),
        new("ml-IN",       "ml",      "Malayalam",                 "ml-IN-SobhanaNeural"),
        new("mt-MT",       "mt",      "Maltese",                   "mt-MT-GraceNeural"),
        new("mr-IN",       "mr",      "Marathi",                   "mr-IN-AarohiNeural"),
        new("my-MM",       "my",      "Myanmar (Burmese)",         "my-MM-NilarNeural"),
        new("ne-NP",       "ne",      "Nepali",                    "ne-NP-HemkalaNeural"),
        new("nb-NO",       "nb",      "Norwegian",                 "nb-NO-PernilleNeural"),
        new("or-IN",       "or",      "Odia",                      "or-IN-SubhasiniNeural"),
        new("pa-IN",       "pa",      "Punjabi",                   "pa-IN-VaaniNeural"),
        new("ps-AF",       "ps",      "Pashto",                    "ps-AF-LatifaNeural"),
        new("fa-IR",       "fa",      "Persian",                   "fa-IR-DilaraNeural"),
        new("pl-PL",       "pl",      "Polish",                    "pl-PL-AgnieszkaNeural"),
        new("pt-PT",       "pt-pt",   "Portuguese (Portugal)",     "pt-PT-RaquelNeural"),
        new("ro-RO",       "ro",      "Romanian",                  "ro-RO-AlinaNeural"),
        new("sr-RS",       "sr-Cyrl", "Serbian (Cyrillic)",        "sr-RS-SophieNeural"),
        new("sr-Latn-RS",  "sr-Latn", "Serbian (Latin)",           "sr-Latn-RS-SophieNeural"),
        new("sk-SK",       "sk",      "Slovak",                    "sk-SK-ViktoriaNeural"),
        new("sl-SI",       "sl",      "Slovenian",                 "sl-SI-PetraNeural"),
        new("es-AR",       "es",      "Spanish (Argentina)",       "es-AR-ElenaNeural"),
        new("es-CO",       "es",      "Spanish (Colombia)",        "es-CO-SalomeNeural"),
        new("es-MX",       "es",      "Spanish (Mexico)",          "es-MX-DaliaNeural"),
        new("es-US",       "es",      "Spanish (US)",              "es-US-PalomaNeural"),
        new("sw-KE",       "sw",      "Swahili (Kenya)",           "sw-KE-ZuriNeural"),
        new("sw-TZ",       "sw",      "Swahili (Tanzania)",        "sw-TZ-RehemaNeural"),
        new("sv-SE",       "sv",      "Swedish",                   "sv-SE-SofieNeural"),
        new("ta-IN",       "ta",      "Tamil (India)",             "ta-IN-PallaviNeural"),
        new("ta-LK",       "ta",      "Tamil (Sri Lanka)",         "ta-LK-SaranyaNeural"),
        new("ta-MY",       "ta",      "Tamil (Malaysia)",          "ta-MY-KaniNeural"),
        new("ta-SG",       "ta",      "Tamil (Singapore)",         "ta-SG-VenbaNeural"),
        new("te-IN",       "te",      "Telugu",                    "te-IN-ShrutiNeural"),
        new("th-TH",       "th",      "Thai",                      "th-TH-PremwadeeNeural"),
        new("tr-TR",       "tr",      "Turkish",                   "tr-TR-EmelNeural"),
        new("uk-UA",       "uk",      "Ukrainian",                 "uk-UA-PolinaNeural"),
        new("ur-IN",       "ur",      "Urdu (India)",              "ur-IN-GulNeural"),
        new("ur-PK",       "ur",      "Urdu (Pakistan)",           "ur-PK-UzmaNeural"),
        new("vi-VN",       "vi",      "Vietnamese",                "vi-VN-HoaiMyNeural"),
        new("cy-GB",       "cy",      "Welsh",                     "cy-GB-NiaNeural"),

        // ── Recognition + TTS only (no Azure Speech Translation target support) ────────
        // These can be auto-detected from microphone and played via TTS, but Azure Speech
        // Translation does not support them as translation targets.
        // Text replies via gpt-4o will still work for these languages.
        new("eu-ES",       "",        "Basque",                    "eu-ES-AinhoaNeural"),
        new("gl-ES",       "",        "Galician",                  "gl-ES-SabelaNeural"),
        new("jv-ID",       "",        "Javanese",                  "jv-ID-SitiNeural"),
        new("ka-GE",       "",        "Georgian",                  "ka-GE-EkaNeural"),
        new("mk-MK",       "",        "Macedonian",                "mk-MK-MarijaNeural"),
        new("mn-MN",       "",        "Mongolian",                 "mn-MN-YesuiNeural"),
        new("si-LK",       "",        "Sinhala",                   "si-LK-ThiliniNeural"),
        new("so-SO",       "",        "Somali",                    "so-SO-UbaxNeural"),
        new("uz-UZ",       "",        "Uzbek",                     "uz-UZ-MadinaNeural"),
        new("zu-ZA",       "",        "Zulu",                      "zu-ZA-ThandoNeural"),

        // ── Translation-only (no speech recognition locale / no TTS voice) ────────────
        // These can only be used as text translation display targets.
        // Azure Speech Translation supports them but there is no corresponding TTS voice.
        new("", "lzh",      "Chinese (Literary)",        ""),
        new("", "prs",      "Dari",                      ""),
        new("", "fj",       "Fijian",                    ""),
        new("", "ht",       "Haitian Creole",            ""),
        new("", "mww",      "Hmong Daw",                 ""),
        new("", "tlh-Latn", "Klingon",                   ""),
        new("", "tlh-Piqd", "Klingon (plqaD)",           ""),
        new("", "ku",       "Kurdish (Central)",         ""),
        new("", "kmr",      "Kurdish (Northern)",        ""),
        new("", "mg",       "Malagasy",                  ""),
        new("", "mi",       "Maori",                     ""),
        new("", "otq",      "Queretaro Otomi",           ""),
        new("", "sm",       "Samoan",                    ""),
        new("", "ty",       "Tahitian",                  ""),
        new("", "ti",       "Tigrinya",                  ""),
        new("", "to",       "Tongan",                    ""),
        new("", "yua",      "Yucatec Maya",              ""),
    };

    /// <summary>
    /// Male Azure Neural TTS voices keyed by locale.
    /// Falls back to the language's default voice when a locale is not listed.
    /// Source: https://learn.microsoft.com/azure/ai-services/speech-service/language-support
    /// </summary>
    public static readonly IReadOnlyDictionary<string, string> MaleVoices =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["af-ZA"]      = "af-ZA-WillemNeural",
        ["sq-AL"]      = "sq-AL-IlirNeural",
        ["am-ET"]      = "am-ET-AmehaNeural",
        ["ar-SA"]      = "ar-SA-HamedNeural",
        ["ar-AE"]      = "ar-AE-HamdanNeural",
        ["ar-EG"]      = "ar-EG-ShakirNeural",
        ["ar-IQ"]      = "ar-IQ-BasselNeural",
        ["ar-MA"]      = "ar-MA-JamalNeural",
        ["ar-YE"]      = "ar-YE-SalehNeural",
        ["hy-AM"]      = "hy-AM-HaykNeural",
        ["as-IN"]      = "as-IN-PriyomNeural",
        ["az-AZ"]      = "az-AZ-BabekNeural",
        ["bn-BD"]      = "bn-BD-PradeepNeural",
        ["bn-IN"]      = "bn-IN-BashkarNeural",
        ["bs-BA"]      = "bs-BA-GoranNeural",
        ["bg-BG"]      = "bg-BG-BorislavNeural",
        ["yue-CN"]     = "yue-CN-YunSongNeural",
        ["zh-HK"]      = "zh-HK-WanLungNeural",
        ["ca-ES"]      = "ca-ES-EnricNeural",
        ["zh-TW"]      = "zh-TW-YunJheNeural",
        ["zh-CN"]      = "zh-CN-YunxiNeural",
        ["hr-HR"]      = "hr-HR-SreckoNeural",
        ["cs-CZ"]      = "cs-CZ-AntoninNeural",
        ["da-DK"]      = "da-DK-JeppeNeural",
        ["nl-BE"]      = "nl-BE-ArnaudNeural",
        ["nl-NL"]      = "nl-NL-MaartenNeural",
        ["en-US"]      = "en-US-GuyNeural",
        ["en-AU"]      = "en-AU-WilliamNeural",
        ["en-CA"]      = "en-CA-LiamNeural",
        ["en-GB"]      = "en-GB-RyanNeural",
        ["en-IN"]      = "en-IN-PrabhatNeural",
        ["et-EE"]      = "et-EE-KertNeural",
        ["fil-PH"]     = "fil-PH-AngeloNeural",
        ["fi-FI"]      = "fi-FI-HarriNeural",
        ["fr-BE"]      = "fr-BE-GerardNeural",
        ["fr-CA"]      = "fr-CA-ThierryNeural",
        ["fr-CH"]      = "fr-CH-FabriceNeural",
        ["fr-FR"]      = "fr-FR-HenriNeural",
        ["de-AT"]      = "de-AT-JonasNeural",
        ["de-CH"]      = "de-CH-JanNeural",
        ["de-DE"]      = "de-DE-ConradNeural",
        ["el-GR"]      = "el-GR-NestorasNeural",
        ["gu-IN"]      = "gu-IN-NiranjanNeural",
        ["he-IL"]      = "he-IL-AvriNeural",
        ["hi-IN"]      = "hi-IN-MadhurNeural",
        ["hu-HU"]      = "hu-HU-TamasNeural",
        ["is-IS"]      = "is-IS-GunnarNeural",
        ["id-ID"]      = "id-ID-ArdiNeural",
        ["iu-Cans-CA"] = "iu-Cans-CA-TaqqiqNeural",
        ["iu-Latn-CA"] = "iu-Latn-CA-TaqqiqNeural",
        ["ga-IE"]      = "ga-IE-ColmNeural",
        ["it-IT"]      = "it-IT-DiegoNeural",
        ["ja-JP"]      = "ja-JP-KeitaNeural",
        ["kn-IN"]      = "kn-IN-GaganNeural",
        ["kk-KZ"]      = "kk-KZ-DauletNeural",
        ["km-KH"]      = "km-KH-PisethNeural",
        ["ko-KR"]      = "ko-KR-InJoonNeural",
        ["lo-LA"]      = "lo-LA-ChanthavongNeural",
        ["lv-LV"]      = "lv-LV-NilsNeural",
        ["lt-LT"]      = "lt-LT-LeonasNeural",
        ["ms-MY"]      = "ms-MY-OsmanNeural",
        ["ml-IN"]      = "ml-IN-MidhunNeural",
        ["mt-MT"]      = "mt-MT-JosephNeural",
        ["mr-IN"]      = "mr-IN-ManoharNeural",
        ["my-MM"]      = "my-MM-ThihaNeural",
        ["ne-NP"]      = "ne-NP-SagarNeural",
        ["nb-NO"]      = "nb-NO-FinnNeural",
        ["or-IN"]      = "or-IN-SukantNeural",
        ["ps-AF"]      = "ps-AF-GulNawazNeural",
        ["fa-IR"]      = "fa-IR-FaridNeural",
        ["pl-PL"]      = "pl-PL-MarekNeural",
        ["pt-BR"]      = "pt-BR-AntonioNeural",
        ["pt-PT"]      = "pt-PT-DuarteNeural",
        ["ro-RO"]      = "ro-RO-EmilNeural",
        ["ru-RU"]      = "ru-RU-DmitryNeural",
        ["sr-RS"]      = "sr-RS-NicholasNeural",
        ["sr-Latn-RS"] = "sr-Latn-RS-NicholasNeural",
        ["sk-SK"]      = "sk-SK-LukasNeural",
        ["sl-SI"]      = "sl-SI-RokNeural",
        ["es-AR"]      = "es-AR-TomasNeural",
        ["es-CO"]      = "es-CO-GonzaloNeural",
        ["es-ES"]      = "es-ES-AlvaroNeural",
        ["es-MX"]      = "es-MX-JorgeNeural",
        ["es-US"]      = "es-US-AlonsoNeural",
        ["sw-KE"]      = "sw-KE-RafikiNeural",
        ["sw-TZ"]      = "sw-TZ-DaudiNeural",
        ["sv-SE"]      = "sv-SE-MattiasNeural",
        ["ta-IN"]      = "ta-IN-ValluvarNeural",
        ["ta-LK"]      = "ta-LK-KumarNeural",
        ["ta-MY"]      = "ta-MY-SuryaNeural",
        ["ta-SG"]      = "ta-SG-AnbuNeural",
        ["te-IN"]      = "te-IN-MohanNeural",
        ["th-TH"]      = "th-TH-NiwatNeural",
        ["tr-TR"]      = "tr-TR-AhmetNeural",
        ["uk-UA"]      = "uk-UA-OstapNeural",
        ["ur-IN"]      = "ur-IN-SalmanNeural",
        ["ur-PK"]      = "ur-PK-AsadNeural",
        ["vi-VN"]      = "vi-VN-NamMinhNeural",
        ["cy-GB"]      = "cy-GB-AledNeural",
        // Recognition+TTS only tier
        ["eu-ES"]      = "eu-ES-AitorNeural",
        ["gl-ES"]      = "gl-ES-RoiNeural",
        ["jv-ID"]      = "jv-ID-DimasNeural",
        ["ka-GE"]      = "ka-GE-GiorgiNeural",
        ["mk-MK"]      = "mk-MK-AleksandarNeural",
        ["mn-MN"]      = "mn-MN-BataaNeural",
        ["si-LK"]      = "si-LK-SameeraNeural",
        ["so-SO"]      = "so-SO-MuuseNeural",
        ["uz-UZ"]      = "uz-UZ-SardorNeural",
        ["zu-ZA"]      = "zu-ZA-LutheNeural",
    };

    /// <summary>Returns the appropriate voice name for the given gender selection.</summary>
    public static string GetVoiceName(LanguageOption lang, bool male) =>
        male && !string.IsNullOrEmpty(lang.Locale) && MaleVoices.TryGetValue(lang.Locale, out var mv)
            ? mv : lang.VoiceName;

    // Default user language (English)
    public LanguageOption UserLanguage { get; set; } = Languages[0];

    // Other One's language — defaults to Thai so user can speak first without listening first
    public LanguageOption? SpeakerALanguage { get; set; } = Languages.First(l => l.Locale == "th-TH");

    // Speaker A recognition mode constants
    public const string ModeWhisper    = "whisper";   // Whisper AI — 99 languages, auto-detect
    public const string ModeAzureAuto  = "azure-auto"; // Azure LID — top 10, fast/real-time

    /// <summary>
    /// Find a LanguageOption from a Whisper-returned ISO 639-1 code (e.g. "my", "fr", "zh").
    /// Whisper sometimes returns full English names ("burmese") — handled via fallback map.
    /// </summary>
    public static LanguageOption? FindByWhisperCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;
        code = code.Trim().ToLowerInvariant();

        // Whisper occasionally returns full English language names — map them to ISO codes
        var nameToIso = new Dictionary<string, string>
        {
            ["english"]="en", ["french"]="fr", ["german"]="de", ["spanish"]="es",
            ["portuguese"]="pt", ["russian"]="ru", ["japanese"]="ja", ["chinese"]="zh",
            ["arabic"]="ar", ["hindi"]="hi", ["burmese"]="my", ["thai"]="th",
            ["vietnamese"]="vi", ["korean"]="ko", ["italian"]="it", ["dutch"]="nl",
            ["polish"]="pl", ["turkish"]="tr", ["swedish"]="sv", ["norwegian"]="nb",
            ["danish"]="da", ["finnish"]="fi", ["greek"]="el", ["hebrew"]="he",
            ["indonesian"]="id", ["malay"]="ms", ["ukrainian"]="uk", ["catalan"]="ca",
            ["croatian"]="hr", ["czech"]="cs", ["hungarian"]="hu", ["romanian"]="ro",
            ["slovak"]="sk", ["slovenian"]="sl", ["bulgarian"]="bg", ["latvian"]="lv",
            ["lithuanian"]="lt", ["estonian"]="et", ["icelandic"]="is", ["irish"]="ga",
            ["welsh"]="cy", ["macedonian"]="mk", ["mongolian"]="mn", ["nepali"]="ne",
            ["persian"]="fa", ["pashto"]="ps", ["punjabi"]="pa", ["gujarati"]="gu",
            ["marathi"]="mr", ["kannada"]="kn", ["malayalam"]="ml", ["telugu"]="te",
            ["tamil"]="ta", ["sinhala"]="si", ["bengali"]="bn", ["assamese"]="as",
            ["uzbek"]="uz", ["azerbaijani"]="az", ["kazakh"]="kk", ["armenian"]="hy",
            ["georgian"]="ka", ["khmer"]="km", ["lao"]="lo", ["swahili"]="sw",
            ["somali"]="so", ["zulu"]="zu", ["afrikaans"]="af", ["albanian"]="sq",
            ["amharic"]="am", ["bosnian"]="bs", ["galician"]="gl", ["basque"]="eu",
            ["javanese"]="jv", ["maltese"]="mt", ["maori"]="mi", ["samoan"]="sm",
        };

        if (code.Length > 3 && nameToIso.TryGetValue(code, out var iso))
            code = iso;

        // Match against first 2 chars of locale (e.g. "my" → "my-MM")
        return Languages.FirstOrDefault(l =>
            !string.IsNullOrEmpty(l.Locale) &&
            l.Locale.StartsWith(code + "-", StringComparison.OrdinalIgnoreCase));
    }

    public event Action? OnChange;
    public void NotifyStateChanged() => OnChange?.Invoke();
}
