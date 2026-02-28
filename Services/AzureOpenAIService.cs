using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Configuration;

namespace LanguageAssistant.Services;

/// <summary>
/// Calls Azure OpenAI gpt-4o for contextual translation of user replies.
/// Used as a higher-quality alternative to direct Azure Speech Translation
/// when translating back to Speaker A's language.
/// </summary>
public class AzureOpenAIService
{
    private readonly HttpClient _http;
    private readonly string _endpoint;
    private readonly string _apiKey;
    private readonly string _deployment;
    private readonly string _apiVersion;

    public AzureOpenAIService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _endpoint   = (config["AzureOpenAI:Endpoint"]   ?? "").TrimEnd('/');
        _apiKey     =  config["AzureOpenAI:Key"]        ?? "";
        _deployment =  config["AzureOpenAI:DeploymentName"] ?? "gpt-4.1";
        _apiVersion =  config["AzureOpenAI:ApiVersion"] ?? "2024-10-21";
    }

    // ── In-app help assistant ────────────────────────────────────────────────

    private const string AppHelpPrompt = """
        You are a friendly in-app assistant for "Real-Time Voice Translator" — a
        real-time bidirectional voice translator that runs in a web browser.

        ## Layout (two panels)
        - LEFT "You" panel — your side:
          • Language dropdown (default: English)
          • ♀/♂ Female / Male voice gender toggle
          • Type a message → "Translate & Speak" button
          • "Speak by Voice" button — record your voice, translate, and speak to Other One
        - RIGHT "Other One" panel — the other person's side:
          • Language / mode dropdown (default: Thai)
          • "Listen to Other One" button — starts listening and translating their speech

        ## Conversation flow
        1. Press "Speak by Voice" or type + "Translate & Speak" → your message is
           translated and spoken to Other One in their language.
        2. Press "Listen to Other One" → their speech is transcribed and translated
           for you; the translation appears below the original.

        ## Other One recognition modes
        - Specific language (default: Thai) — real-time Azure Speech, lowest latency
        - Auto — Whisper AI — detects any of 99 languages, 5-second audio chunks
        - Auto — Azure fast — detects from top 10 common languages in real-time

        ## Voice gender toggle (♀ Female / ♂ Male)
        Controls the voice gender when the app speaks your translated message aloud
        to Other One.

        ## Supported languages
        99 languages via Whisper AI; 120+ in specific-language mode; ~100 with full
        voice I/O (recognition + translation + TTS).
        Common languages include English, Thai, Burmese/Myanmar, Chinese, Japanese,
        Korean, Arabic, Hindi, Spanish, French, German, Russian, Vietnamese, and more.

        ## Installing as an app (PWA)
        - Android Chrome: tap ⋮ menu → "Add to Home screen"
        - iPhone/iPad Safari: tap Share → "Add to Home Screen"
        Opens full-screen like a native app once installed.

        ## Tips
        - Unknown language? Use "Auto — Whisper AI" on Other One's panel.
        - Known language? Pick it directly for the lowest latency.
        - Quiet environments give much better recognition accuracy.
        - If detection is wrong, switch from Whisper to a specific language.

        Answer questions about this app helpfully and concisely.
        If asked about anything unrelated to this app, kindly redirect to app topics.
        """;

    /// <summary>
    /// Ask the in-app help assistant a question.
    /// Pass the full conversation history (user + assistant turns) for multi-turn support.
    /// </summary>
    public async Task<string> AskAsync(IEnumerable<(string role, string content)> history)
    {
        var url = $"{_endpoint}/openai/deployments/{_deployment}/chat/completions?api-version={_apiVersion}";

        var messages = new List<object> { new { role = "system", content = AppHelpPrompt } };
        foreach (var (role, content) in history)
            messages.Add(new { role, content });

        var body = new { messages, max_tokens = 800, temperature = 0.7 };

        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.Add("api-key", _apiKey);
        request.Content = JsonContent.Create(body);

        var response = await _http.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<ChatResponse>();
        return result?.Choices?.FirstOrDefault()?.Message?.Content?.Trim() ?? "";
    }

    // ── Image OCR + translation ───────────────────────────────────────────────

    public record ImageResult(string Detected, string Original, string Translated);

    /// <summary>
    /// Send a base64 image to GPT-4.1 Vision: extract all text, detect language,
    /// and translate to <paramref name="targetLanguage"/> in one API call.
    /// </summary>
    public async Task<ImageResult> TranslateImageAsync(
        string base64Image, string mimeType, string targetLanguage)
    {
        var url = $"{_endpoint}/openai/deployments/{_deployment}/chat/completions?api-version={_apiVersion}";

        var dataUrl = $"data:{mimeType};base64,{base64Image}";

        var prompt =
            $"1. Extract ALL text visible in this image exactly as it appears.\n" +
            $"2. Identify the language of that text.\n" +
            $"3. Translate it to {targetLanguage}.\n\n" +
            $"Reply in EXACTLY this format — no extra text:\n" +
            $"DETECTED: [language name]\n" +
            $"ORIGINAL:\n[extracted text]\n" +
            $"TRANSLATED:\n[translation to {targetLanguage}]";

        var body = new
        {
            messages = new object[]
            {
                new
                {
                    role = "user",
                    content = new object[]
                    {
                        new { type = "text", text = prompt },
                        new { type = "image_url",
                              image_url = new { url = dataUrl, detail = "high" } }
                    }
                }
            },
            max_tokens = 2000,
            temperature = 0.1
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.Add("api-key", _apiKey);
        request.Content = JsonContent.Create(body);

        var response = await _http.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<ChatResponse>();
        var content = result?.Choices?.FirstOrDefault()?.Message?.Content?.Trim() ?? "";
        return ParseImageResponse(content);
    }

    private static ImageResult ParseImageResponse(string content)
    {
        var detectedM   = System.Text.RegularExpressions.Regex.Match(
                              content, @"DETECTED:\s*(.+?)(?:\r?\n|$)");
        var originalM   = System.Text.RegularExpressions.Regex.Match(
                              content, @"ORIGINAL:\r?\n([\s\S]*?)\r?\nTRANSLATED:");
        var translatedM = System.Text.RegularExpressions.Regex.Match(
                              content, @"TRANSLATED:\r?\n([\s\S]*)$");

        var detected   = detectedM.Success   ? detectedM.Groups[1].Value.Trim()   : "";
        var original   = originalM.Success   ? originalM.Groups[1].Value.Trim()   : "";
        var translated = translatedM.Success ? translatedM.Groups[1].Value.Trim() : content;

        return new ImageResult(detected, original, translated);
    }

    // ── Translation ───────────────────────────────────────────────────────────

    /// <summary>
    /// Translate <paramref name="text"/> from <paramref name="fromLanguage"/> to
    /// <paramref name="toLanguage"/>. Returns only the translated string.
    /// </summary>
    public async Task<string> TranslateAsync(string text, string fromLanguage, string toLanguage)
    {
        var url = $"{_endpoint}/openai/deployments/{_deployment}/chat/completions?api-version={_apiVersion}";

        var body = new
        {
            messages = new[]
            {
                new
                {
                    role = "system",
                    content = $"You are a professional real-time interpreter. " +
                              $"Translate the following text from {fromLanguage} to {toLanguage}. " +
                              $"Return ONLY the translation — no explanations, no notes, no quotes."
                },
                new { role = "user", content = text }
            },
            max_tokens = 512,
            temperature = 0.2
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.Add("api-key", _apiKey);
        request.Content = JsonContent.Create(body);

        var response = await _http.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<ChatResponse>();
        return result?.Choices?.FirstOrDefault()?.Message?.Content?.Trim() ?? text;
    }

    // --- Internal response models ---

    private record ChatResponse(
        [property: JsonPropertyName("choices")] List<Choice>? Choices);

    private record Choice(
        [property: JsonPropertyName("message")] ChatMessage? Message);

    private record ChatMessage(
        [property: JsonPropertyName("content")] string? Content);
}
