
# WebGL Integration Notes (Experimental)

Unity WebGL builds run in the browser sandbox and require CORS + HTTPS. This SDK uses `UnityWebRequest` on WebGL.

## Server Requirements
- **CORS**: Add the WebGL origin to `Access-Control-Allow-Origin` (or `*` for testing), and include:
  - `Access-Control-Allow-Headers: Authorization, Content-Type`
  - `Access-Control-Allow-Methods: POST, OPTIONS`
- **Preflight**: Respond to `OPTIONS` with 200.
- **HTTPS**: Required by most browsers for fetch + credentials.

## Unity Player Settings
- **Publishing Settings → Decompression Fallback**: Enable if your host can't serve Brotli/gzip correctly.
- **Response Size**: Consider streamed or chunked responses; long JSON blobs may hit limits on low-memory devices.

## Auth (Bearer)
- If the Grok endpoint blocks `Authorization` from browsers, proxy from your server to keep keys server-side.

## Known Limitations
- `HttpClient` is not used on WebGL; the SDK falls back to `UnityWebRequest`.
- Streaming (SSE / chunked) requires custom JS plugin + CORS; roadmap item.
