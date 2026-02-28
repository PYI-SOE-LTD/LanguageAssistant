# LanguageAssistant

> Real-time bidirectional voice translator — speak naturally, understand instantly.

**Live app:** [voice.uzalike.com](https://voice.uzalike.com/)

**LanguageAssistant** is a browser-based Progressive Web App (PWA) that translates live conversations between two people in real time. No download required. Works on any phone, tablet, or computer.

Powered by **Microsoft Azure Speech Services** and **Azure OpenAI (gpt-4.1 + Whisper)**.

---

## Features

- **Real-time voice translation** — speak and hear translations instantly in both directions
- **127 languages** with voice support for most
- **Auto language detection** — no need to know what language the other person speaks
- **Whisper AI mode** — detects and transcribes 99+ languages including rare and regional ones
- **Image translation** — photograph any sign, menu, or document and get an instant translation
- **In-app AI assistant** — ask usage questions in plain language via the Ask AI tab
- **PWA / installable** — add to home screen on Android or iOS, works like a native app
- **Frontend only** — no backend server, no account required

---

## Pages

| Tab | Purpose |
|-----|---------|
| ⇄ **Translator** | Bidirectional real-time voice translation |
| 💬 **Ask AI** | In-app help chat powered by gpt-4.1 |
| 📷 **Image** | Photo OCR + translation via gpt-4.1 Vision |

---

## How It Works

### Translator

Two panels sit side by side — **You** (left) and **Other One** (right).

1. Set your language in the **You** panel
2. Set or auto-detect the other person's language in the **Other One** panel
3. Tap the microphone and speak — the translation is read aloud automatically
4. Hand the device to the other person and repeat

#### Other One — Recognition Modes

| Mode | Technology | Languages | Latency |
|------|-----------|-----------|---------|
| Specific language | Azure Speech streaming | 120+ | Real-time |
| Azure Auto-Detect | Azure Speech LID | Top 10 | Real-time |
| Whisper AI | Azure OpenAI Whisper | 99+ | ~5–7 s/chunk |

### Image Translation

1. Tap the **📷 Image** tab
2. Take a photo or upload an image
3. Choose your target language
4. See the detected language, original text, and translation

---

## Install as a PWA

No app store needed — install directly from your browser:

- **Android** — open in Chrome → tap ⋮ → **Add to Home Screen**
- **iPhone / iPad** — open in Safari → tap Share → **Add to Home Screen**

Once installed, the app launches full-screen with no browser chrome.

---

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Framework | Blazor WebAssembly (.NET 8) |
| Speech recognition | Azure Cognitive Services Speech SDK |
| Speech translation | Azure Speech Translation (streaming) |
| Text-to-speech | Azure Neural TTS |
| Translation + chat | Azure OpenAI gpt-4.1 |
| Language detection | Azure OpenAI Whisper |
| Image OCR | Azure OpenAI gpt-4.1 Vision |
| PWA | service-worker.js + manifest.json |

---

## Getting Started (Development)

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) with Blazor WebAssembly workload
- Azure Speech Service resource (key + region)
- Azure OpenAI resource with:
  - A `gpt-4.1` deployment (vision-capable)
  - A `whisper` deployment

### Configuration

Copy the template and fill in your Azure credentials:

```bash
cp wwwroot/appsettings.template.json wwwroot/appsettings.json
```

Edit `wwwroot/appsettings.json` with your Azure credentials:

```json
{
  "AzureSpeech": {
    "Key": "<your-speech-key>",
    "Region": "<your-region>"
  },
  "AzureOpenAI": {
    "Endpoint": "https://<your-resource>.openai.azure.com/",
    "ApiKey": "<your-openai-key>",
    "DeploymentName": "<gpt-4.1-deployment>",
    "WhisperDeploymentName": "<whisper-deployment>",
    "ApiVersion": "2024-10-21"
  }
}
```

> **Note:** `wwwroot/appsettings.json` is loaded by the browser at runtime. Do not commit real API keys to a public repository.

### Run

```bash
dotnet run
```

Then open `https://localhost:5001` in your browser.

---

## Supported Languages (sample)

Arabic · Bengali · Bulgarian · Catalan · Chinese (Simplified & Traditional) · Croatian · Czech · Danish · Dutch · English · Finnish · French · German · Greek · Gujarati · Hebrew · Hindi · Hungarian · Indonesian · Italian · Japanese · Kannada · Korean · Latvian · Lithuanian · Malay · Marathi · Norwegian · Persian · Polish · Portuguese · Romanian · Russian · Serbian · Slovak · Slovenian · Spanish · Swahili · Swedish · Tamil · Telugu · Thai · Turkish · Ukrainian · Urdu · Vietnamese · Welsh · *and 80+ more*

---

## Privacy

- No conversation audio or images are stored by this app
- All processing is done via Microsoft Azure's secure APIs in real time
- API credentials are used solely for live speech and translation requests

---

## License

MIT

---

## Contact

**Email:** [admin@uzalike.com](mailto:admin@uzalike.com)
**Website:** [voice.uzalike.com](https://voice.uzalike.com/)
