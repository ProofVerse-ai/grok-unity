
# Grok for Unity (ProofVerse)

A lightweight, production-ready starting point to call the **Grok API** from Unity via C#.
Includes:
- `Runtime/` HTTP client and typed request/response models
- `Editor/` settings window with key storage guidance
- `Samples~/Quickstart/` minimal script to send a prompt and print response
- `Tests/` NUnit smoke test (mocked)

> Unity UPM package name: `com.proofverse.grok-unity`

## 1) Install (via Git URL)
Add this line to your project's `Packages/manifest.json` in the `dependencies` block:

```json
"com.proofverse.grok-unity": "https://github.com/YOUR_ORG/grok-unity.git#v0.1.0"
```

Or import the local package: **Window → Package Manager → + → Add package from disk...** and select `package.json`.

## 2) Configure
- Open **Edit → Project Settings → Grok Settings**.
- Paste your **GROK_API_KEY**.
- Set **Base URL** (placeholder): `https://api.grok.example/v1` (replace with actual endpoint).
- Choose default model (e.g., `grok-2` placeholder).

⚠️ **Do not ship secrets in source control**. For production, inject keys at build time or use platform secure storage.

## 3) Use (Quickstart)
- Install the sample via **Package Manager → Grok for Unity → Samples → Import**.
- Add the `Quickstart` script to an empty GameObject and hit Play.
- Check the Console for the response.

## 4) Platforms
Tested with Unity **2021 LTS+**. Uses `HttpClient` and `UnityWebRequest` fallback.
Targets: Editor, Windows, macOS, iOS, Android. (WebGL: experimental—enable CORS + streaming JSON.)

## 5) Versioning & Releases
- Semantic Versioning: `MAJOR.MINOR.PATCH`
- Tag releases: `v0.1.0`, `v0.2.0-beta.1`
- Changelog required for every release.

## 6) License
MIT (see `LICENSE`).

## 7) Support
- Issues & Discussions enabled on GitHub
- PRs welcome — see `CONTRIBUTING.md`

---
### Legal & Security
- You are responsible for complying with Grok/xAI API Terms and applicable data/privacy laws.
- This SDK ships **telemetry disabled** by default.


## Extras
- **WebGL integration notes:** `Docs/WebGL.md`
- **Sample UI (TMP):** `Samples~/ChatUI` — a prefab-ready chat panel
- **CI release pipeline:** `.github/workflows/release.yml` packs and attaches a UPM tarball on tag push


## Advanced
- **Streaming SSE client:** `Runtime/Streaming/GrokStreamingClient.cs` — call `StreamChatAsync` and handle chunks via callbacks.
- **Retry/backoff helper:** `Runtime/Util/RetryHelper.cs` — wrap any async operation for resilience.


## Streaming & Retry
```csharp
var client = new GrokClient();

// 1) Simple retrying call
var resp = await client.ChatWithRetryAsync("Hello with retries");

// 2) Streaming (SSE) — non-WebGL platforms in this starter
await client.StreamingChatAsync(
    "Stream me a haiku",
    onChunk: (jsonLine) => Debug.Log($"chunk: {jsonLine}")
);
```

- **Retry**: jittered exponential backoff on transient errors (429/5xx/timeout).
- **Streaming**: reads `text/event-stream` lines and invokes your callback with each `data:` payload.
  - You parse the chunk according to the Grok streaming schema (usually JSON deltas).
  - WebGL: not supported here—bridge via a JS plugin for SSE.
