using Microsoft.JSInterop;
using LanguageAssistant.Models;

namespace LanguageAssistant.Services;

/// <summary>
/// Wraps the Azure Cognitive Services Speech JavaScript SDK via JS Interop.
/// Supports three recognition modes:
///   1. Whisper AI    — MediaRecorder → Azure OpenAI Whisper → 99 languages, auto-detect
///   2. Azure auto    — Azure Speech LID (up to 10 locales, real-time streaming)
///   3. Single lang   — Azure Speech with explicit locale (all 120+ languages, streaming)
/// </summary>
public class SpeechService : IAsyncDisposable
{
    private readonly IJSRuntime _js;
    private DotNetObjectReference<SpeechService>? _dotNetRef;

    public bool IsListening    { get; private set; }
    public bool IsUserSpeaking { get; private set; }
    public bool IsSpeaking     { get; private set; }
    public bool IsWhisperMode  { get; private set; }

    public event Action<string, string>?         OnRecognizing;       // (original, translated)
    public event Action<string, string, string>? OnRecognized;        // (original, translated, detectedLocale)
    public event Action<string, string>?         OnWhisperTranscribed;// (text, isoLangCode)
    public event Action<string, string>?         OnUserReply;         // (original, translated)
    public event Action<string>?                 OnError;

    public SpeechService(IJSRuntime js) => _js = js;

    public async Task InitializeAsync(string subscriptionKey, string region)
    {
        _dotNetRef = DotNetObjectReference.Create(this);
        await _js.InvokeVoidAsync("SpeechInterop.initialize", subscriptionKey, region);
    }

    // ── Mode 1: Whisper AI (any language, chunk-based) ───────────────────────────

    public async Task StartWhisperListeningAsync(
        string endpoint, string apiKey, string deployment, string apiVersion,
        LanguageOption targetLanguage)
    {
        await _js.InvokeVoidAsync(
            "SpeechInterop.startWhisperRecognition",
            _dotNetRef, endpoint, apiKey, deployment, apiVersion,
            targetLanguage.TranslationCode);
        IsListening   = true;
        IsWhisperMode = true;
    }

    public async Task StopWhisperListeningAsync()
    {
        await _js.InvokeVoidAsync("SpeechInterop.stopWhisperRecognition");
        IsListening   = false;
        IsWhisperMode = false;
    }

    // ── Mode 2: Azure auto language detection (top 10, real-time) ───────────────

    public async Task StartListeningAsync(LanguageOption targetLanguage)
    {
        var sourceLocales = AppState.Languages
            .Where(l => l.HasSpeechRecognition)
            .Select(l => l.Locale)
            .Take(10)
            .ToArray();
        await _js.InvokeVoidAsync(
            "SpeechInterop.startTranslationRecognition",
            _dotNetRef, sourceLocales, targetLanguage.TranslationCode);
        IsListening   = true;
        IsWhisperMode = false;
    }

    public async Task StopListeningAsync()
    {
        await _js.InvokeVoidAsync("SpeechInterop.stopTranslationRecognition");
        IsListening = false;
    }

    // ── Mode 3: Single explicit language (all 120+ languages, real-time) ─────────

    public async Task StartListeningWithLanguageAsync(
        LanguageOption speakerLanguage, LanguageOption targetLanguage)
    {
        await _js.InvokeVoidAsync(
            "SpeechInterop.startSingleLanguageRecognition",
            _dotNetRef, speakerLanguage.Locale, targetLanguage.TranslationCode);
        IsListening   = true;
        IsWhisperMode = false;
    }

    // ── User reply (single utterance, translated to Speaker A's language) ────────

    public async Task StartUserReplyAsync(LanguageOption userLanguage, LanguageOption speakerALanguage)
    {
        await _js.InvokeVoidAsync(
            "SpeechInterop.startUserReply",
            _dotNetRef, userLanguage.Locale, speakerALanguage.TranslationCode);
        IsUserSpeaking = true;
    }

    public async Task StopUserReplyAsync()
    {
        await _js.InvokeVoidAsync("SpeechInterop.stopUserReply");
        IsUserSpeaking = false;
    }

    // ── TTS ──────────────────────────────────────────────────────────────────────

    public async Task SpeakAsync(string text, LanguageOption language)
        => await SpeakAsync(text, language.VoiceName);

    public async Task SpeakAsync(string text, string voiceName)
    {
        IsSpeaking = true;
        try   { await _js.InvokeVoidAsync("SpeechInterop.speak", text, voiceName); }
        finally { IsSpeaking = false; }
    }

    // ── Stop everything ──────────────────────────────────────────────────────────

    public async Task StopAllAsync()
    {
        if (IsWhisperMode) await StopWhisperListeningAsync();
        else if (IsListening) await StopListeningAsync();
    }

    // ── JS Invokable Callbacks ───────────────────────────────────────────────────

    [JSInvokable]
    public void OnRecognizingCallback(string original, string translated)
        => OnRecognizing?.Invoke(original, translated);

    [JSInvokable]
    public void OnRecognizedCallback(string original, string translated, string detectedLocale)
    {
        IsListening = true;
        OnRecognized?.Invoke(original, translated, detectedLocale);
    }

    [JSInvokable]
    public void OnWhisperResult(string text, string isoLangCode)
        => OnWhisperTranscribed?.Invoke(text, isoLangCode);

    [JSInvokable]
    public void OnUserReplyCallback(string original, string translated)
    {
        IsUserSpeaking = false;
        OnUserReply?.Invoke(original, translated);
    }

    [JSInvokable]
    public void OnErrorCallback(string error)
    {
        IsListening    = false;
        IsUserSpeaking = false;
        IsWhisperMode  = false;
        OnError?.Invoke(error);
    }

    [JSInvokable]
    public void OnListeningStoppedCallback() => IsListening = false;

    public async ValueTask DisposeAsync()
    {
        await StopAllAsync();
        if (IsUserSpeaking) await StopUserReplyAsync();
        _dotNetRef?.Dispose();
    }
}
