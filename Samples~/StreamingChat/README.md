
# StreamingChat Sample

Demonstrates `GrokClient.StreamingChatAsync` with a TMP text area. For real apps, parse the SSE `data:` JSON to extract deltas and append only the token text.

## Usage
1. Import this sample via Package Manager → Grok for Unity → Samples → StreamingChat → Import.
2. Create a Canvas with a `TMP_Text` and assign it to the `transcript` field.
3. Enter Play Mode; it will stream a short sentence.

> On WebGL, streaming is disabled in this starter. Use a JS plugin to handle SSE and send chunks into C# via `SendMessage`.
