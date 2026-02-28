/**
 * speechInterop.js
 * Bridge between Blazor WASM (C#) and Azure Speech / Whisper APIs.
 *
 * Three recognition modes:
 *   startTranslationRecognition   — Azure Speech LID auto-detect (up to 10 locales, real-time)
 *   startSingleLanguageRecognition — Azure Speech single locale (all 120+ langs, real-time)
 *   startWhisperRecognition       — Azure OpenAI Whisper (99 langs, chunk-based 5s intervals)
 *
 * Plus: startUserReply, stopUserReply, speak (TTS)
 */
(function () {
    "use strict";

    // Whisper verbose_json returns language as full English name ("burmese", "thai", etc.)
    // but the API's language *input* parameter requires ISO-639-1 codes ("my", "th", etc.).
    // This map converts so the language hint sent on subsequent chunks is valid.
    const WHISPER_NAME_TO_ISO = {
        "afrikaans":"af",  "albanian":"sq",    "amharic":"am",     "arabic":"ar",
        "armenian":"hy",   "assamese":"as",    "azerbaijani":"az", "basque":"eu",
        "bengali":"bn",    "bosnian":"bs",      "bulgarian":"bg",   "burmese":"my",
        "catalan":"ca",    "chinese":"zh",      "croatian":"hr",    "czech":"cs",
        "danish":"da",     "dutch":"nl",        "english":"en",     "estonian":"et",
        "filipino":"fil",  "finnish":"fi",      "french":"fr",      "galician":"gl",
        "georgian":"ka",   "german":"de",       "greek":"el",       "gujarati":"gu",
        "hebrew":"he",     "hindi":"hi",        "hungarian":"hu",   "icelandic":"is",
        "indonesian":"id", "irish":"ga",        "italian":"it",     "japanese":"ja",
        "javanese":"jv",   "kannada":"kn",      "kazakh":"kk",      "khmer":"km",
        "korean":"ko",     "lao":"lo",          "latvian":"lv",     "lithuanian":"lt",
        "macedonian":"mk", "malay":"ms",        "malayalam":"ml",   "maltese":"mt",
        "maori":"mi",      "marathi":"mr",      "mongolian":"mn",   "nepali":"ne",
        "norwegian":"nb",  "odia":"or",         "pashto":"ps",      "persian":"fa",
        "polish":"pl",     "portuguese":"pt",   "punjabi":"pa",     "romanian":"ro",
        "russian":"ru",    "samoan":"sm",       "serbian":"sr",     "sinhala":"si",
        "slovak":"sk",     "slovenian":"sl",    "somali":"so",      "spanish":"es",
        "swahili":"sw",    "swedish":"sv",      "tagalog":"tl",     "tamil":"ta",
        "telugu":"te",     "thai":"th",         "turkish":"tr",     "ukrainian":"uk",
        "urdu":"ur",       "uzbek":"uz",        "vietnamese":"vi",  "welsh":"cy",
        "zulu":"zu",
    };

    let _key    = "";
    let _region = "";

    // Azure Speech recognizers
    let _translationRecognizer  = null;
    let _userReplyRecognizer    = null;

    // Whisper state
    let _whisperActive       = false;
    let _mediaRecorder       = null;
    let _whisperStream       = null;
    let _whisperDetectedLang = ""; // cached after first detection — used as hint for subsequent chunks

    function getSDK() {
        const sdk = window.SpeechSDK;
        if (!sdk) throw new Error("Azure Speech SDK not loaded. Check CDN script in index.html.");
        return sdk;
    }

    // ─── Shared event wiring for TranslationRecognizer ──────────────────────────
    function wireTranslationRecognizer(recognizer, dotnetRef, targetCode) {
        recognizer.recognizing = (_s, e) => {
            const translated = e.result.translations?.get(targetCode) ?? "";
            dotnetRef.invokeMethodAsync("OnRecognizingCallback", e.result.text, translated);
        };

        recognizer.recognized = (_s, e) => {
            const SDK = getSDK();
            if (e.result.reason === SDK.ResultReason.TranslatedSpeech) {
                const original   = e.result.text ?? "";
                const translated = e.result.translations?.get(targetCode) ?? "";
                const detected   = e.result.language ?? "";
                if (original.trim())
                    dotnetRef.invokeMethodAsync("OnRecognizedCallback", original, translated, detected);
            }
        };

        recognizer.canceled = (_s, e) => {
            const msg = e.errorDetails ?? `Canceled (reason: ${e.reason})`;
            dotnetRef.invokeMethodAsync("OnErrorCallback", msg);
        };
    }

    window.SpeechInterop = {

        initialize(key, region) {
            _key    = key;
            _region = region;
        },

        // ── Mode 2: Azure auto-detect LID (up to 10 locales) ────────────────────
        async startTranslationRecognition(dotnetRef, sourceLocales, targetTranslationCode) {
            const SDK = getSDK();

            const config = SDK.SpeechTranslationConfig.fromSubscription(_key, _region);
            config.addTargetLanguage(targetTranslationCode);
            config.setProperty(
                SDK.PropertyId.SpeechServiceConnection_LanguageIdMode, "Continuous");

            const detectLocales = sourceLocales.slice(0, 10);

            // SDK v1.42 requires speechRecognitionLanguage even with AutoDetect (validation quirk)
            config.speechRecognitionLanguage = detectLocales[0];

            const autoDetect = SDK.AutoDetectSourceLanguageConfig.fromLanguages(detectLocales);
            const audio      = SDK.AudioConfig.fromDefaultMicrophoneInput();

            _translationRecognizer = SDK.TranslationRecognizer.FromConfig(config, autoDetect, audio);
            wireTranslationRecognizer(_translationRecognizer, dotnetRef, targetTranslationCode);

            await new Promise((resolve, reject) => {
                _translationRecognizer.startContinuousRecognitionAsync(resolve, reject);
            });
        },

        async stopTranslationRecognition() {
            if (!_translationRecognizer) return;
            await new Promise(resolve => {
                _translationRecognizer.stopContinuousRecognitionAsync(resolve, resolve);
            });
            _translationRecognizer.close();
            _translationRecognizer = null;
        },

        // ── Mode 3: Single explicit language (all 120+ languages) ───────────────
        async startSingleLanguageRecognition(dotnetRef, sourceLocale, targetTranslationCode) {
            const SDK = getSDK();

            const config = SDK.SpeechTranslationConfig.fromSubscription(_key, _region);
            config.speechRecognitionLanguage = sourceLocale;
            config.addTargetLanguage(targetTranslationCode);

            const audio = SDK.AudioConfig.fromDefaultMicrophoneInput();
            _translationRecognizer = new SDK.TranslationRecognizer(config, audio);
            wireTranslationRecognizer(_translationRecognizer, dotnetRef, targetTranslationCode);

            await new Promise((resolve, reject) => {
                _translationRecognizer.startContinuousRecognitionAsync(resolve, reject);
            });
        },

        // ── Mode 1: Whisper AI (99 languages, chunk-based) ──────────────────────
        async startWhisperRecognition(dotnetRef, endpoint, apiKey, deployment, apiVersion, targetTranslationCode, languageHint) {
            _whisperActive       = true;
            _whisperDetectedLang = languageHint || ""; // pre-seed with user-supplied hint (or blank for pure auto-detect)

            try {
                _whisperStream = await navigator.mediaDevices.getUserMedia({ audio: true });
            } catch (e) {
                dotnetRef.invokeMethodAsync("OnErrorCallback", "Microphone access denied: " + e.message);
                return;
            }

            // Pick the best supported audio MIME type
            const mimeType = ["audio/webm;codecs=opus", "audio/webm", "audio/ogg;codecs=opus", "audio/mp4"]
                .find(t => MediaRecorder.isTypeSupported(t)) || "";

            const ext = mimeType.includes("ogg") ? "ogg"
                      : mimeType.includes("mp4") ? "mp4"
                      : "webm";

            const endpointBase = endpoint.endsWith("/") ? endpoint : endpoint + "/";
            const url = `${endpointBase}openai/deployments/${deployment}/audio/transcriptions?api-version=${apiVersion}`;

            const record = () => {
                if (!_whisperActive) return;

                const chunks = [];
                const opts   = mimeType ? { mimeType } : {};
                _mediaRecorder = new MediaRecorder(_whisperStream, opts);

                _mediaRecorder.ondataavailable = e => { if (e.data.size > 0) chunks.push(e.data); };

                _mediaRecorder.onstop = async () => {
                    if (chunks.length === 0) { if (_whisperActive) record(); return; }

                    const blob = new Blob(chunks, { type: mimeType || "audio/webm" });
                    if (blob.size < 1000) { if (_whisperActive) record(); return; } // skip near-silent chunks

                    try {
                        const formData = new FormData();
                        formData.append("file", blob, `audio.${ext}`);
                        formData.append("response_format", "verbose_json");
                        // Pass detected language as hint after first successful chunk
                        // (stabilises recognition and prevents hallucination on SE-Asian audio)
                        if (_whisperDetectedLang)
                            formData.append("language", _whisperDetectedLang);

                        const resp = await fetch(url, {
                            method:  "POST",
                            headers: { "api-key": apiKey },
                            body:    formData
                        });

                        if (resp.ok) {
                            const result  = await resp.json();
                            const text    = (result.text || "").trim();
                            const langRaw = (result.language || "").toLowerCase();
                            // Convert full name → ISO-639-1 (Whisper verbose_json returns names like
                            // "burmese" but the API language hint parameter requires "my")
                            const isoCode = WHISPER_NAME_TO_ISO[langRaw] || langRaw;
                            console.log(`[Whisper] detected="${langRaw}" iso="${isoCode}" hint="${_whisperDetectedLang}" text="${text.substring(0, 80)}"`);
                            // Cache ISO code for subsequent chunks so the hint is valid
                            if (isoCode && !_whisperDetectedLang)
                                _whisperDetectedLang = isoCode;
                            if (text)
                                dotnetRef.invokeMethodAsync("OnWhisperResult", text, isoCode);
                        } else {
                            const errText = await resp.text();
                            console.error("[Whisper] HTTP error", resp.status, errText);
                            dotnetRef.invokeMethodAsync("OnErrorCallback", `Whisper ${resp.status}: ${errText}`);
                        }
                    } catch (e) {
                        dotnetRef.invokeMethodAsync("OnErrorCallback", "Whisper error: " + e.message);
                    }

                    if (_whisperActive) record();
                };

                _mediaRecorder.start();
                // Collect 5-second chunks
                setTimeout(() => {
                    if (_mediaRecorder && _mediaRecorder.state === "recording")
                        _mediaRecorder.stop();
                }, 5000);
            };

            record();
        },

        stopWhisperRecognition() {
            _whisperActive = false;
            if (_mediaRecorder && _mediaRecorder.state !== "inactive")
                _mediaRecorder.stop();
            if (_whisperStream) {
                _whisperStream.getTracks().forEach(t => t.stop());
                _whisperStream = null;
            }
            _mediaRecorder = null;
        },

        // ── User reply — single utterance → translated ───────────────────────────
        async startUserReply(dotnetRef, userLocale, targetTranslationCode) {
            const SDK = getSDK();

            const config = SDK.SpeechTranslationConfig.fromSubscription(_key, _region);
            config.speechRecognitionLanguage = userLocale;
            config.addTargetLanguage(targetTranslationCode);

            const audio = SDK.AudioConfig.fromDefaultMicrophoneInput();
            _userReplyRecognizer = new SDK.TranslationRecognizer(config, audio);

            _userReplyRecognizer.recognizeOnceAsync(
                result => {
                    const original   = result.text ?? "";
                    const translated = result.translations?.get(targetTranslationCode) ?? "";
                    dotnetRef.invokeMethodAsync("OnUserReplyCallback", original, translated);
                    _userReplyRecognizer.close();
                    _userReplyRecognizer = null;
                },
                err => {
                    dotnetRef.invokeMethodAsync("OnErrorCallback", err);
                    _userReplyRecognizer?.close();
                    _userReplyRecognizer = null;
                }
            );
        },

        stopUserReply() {
            if (_userReplyRecognizer) {
                _userReplyRecognizer.close();
                _userReplyRecognizer = null;
            }
        },

        // ── TTS ──────────────────────────────────────────────────────────────────
        speak(text, voiceName) {
            const SDK    = getSDK();
            const config = SDK.SpeechConfig.fromSubscription(_key, _region);
            config.speechSynthesisVoiceName = voiceName;

            const synth = new SDK.SpeechSynthesizer(config);
            return new Promise((resolve, reject) => {
                synth.speakTextAsync(
                    text,
                    result => {
                        synth.close();
                        result.reason === SDK.ResultReason.SynthesizingAudioCompleted
                            ? resolve()
                            : reject(result.errorDetails ?? "TTS failed");
                    },
                    err => { synth.close(); reject(err); }
                );
            });
        }
    };
})();

// Utility: scroll a scrollable element to its bottom (used by Ask page)
window.scrollToBottom = function (id) {
    const el = document.getElementById(id);
    if (el) el.scrollTop = el.scrollHeight;
};

// Utility: programmatically click a DOM element by id (used to open file picker)
window.clickElement = function (id) {
    const el = document.getElementById(id);
    if (el) el.click();
};

// Utility: resize an image data-URL client-side before sending to the Vision API.
// Shrinks phone camera shots (12MP+) to a manageable size, reducing latency and token cost.
// Returns a JPEG data-URL at the given max dimension and quality.
window.resizeImageForApi = function (dataUrl, maxDim, quality) {
    return new Promise(function (resolve) {
        const img = new Image();
        img.onload = function () {
            let w = img.width, h = img.height;
            if (w > maxDim || h > maxDim) {
                if (w >= h) { h = Math.round(h * maxDim / w); w = maxDim; }
                else        { w = Math.round(w * maxDim / h); h = maxDim; }
            }
            const canvas = document.createElement('canvas');
            canvas.width  = w;
            canvas.height = h;
            canvas.getContext('2d').drawImage(img, 0, 0, w, h);
            resolve(canvas.toDataURL('image/jpeg', quality));
        };
        img.onerror = function () { resolve(dataUrl); }; // fallback: send original
        img.src = dataUrl;
    });
};
