
    using System;
    using System.Text;
    using System.Threading.Tasks;
    using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
    using UnityEngine.Networking;
#else
    using System.Net.Http;
#endif
    using Grok.Unity.Models;

    namespace Grok.Unity
    {
        public class GrokClient
        {
            private readonly string _apiKey;
            private readonly string _baseUrl;
            private readonly string _model;

#if !(UNITY_WEBGL && !UNITY_EDITOR)
            private static readonly HttpClient _http = new HttpClient();
#endif

            public GrokClient(GrokSettings settings = null)
            {
                settings ??= GrokSettings.LoadOrCreate();
                _apiKey = settings.apiKey;
                _baseUrl = settings.baseUrl.TrimEnd('/');
                _model = settings.defaultModel;
            }

            public async Task<ChatResponse> ChatAsync(string userPrompt)
            {
                if (string.IsNullOrEmpty(_apiKey)) throw new InvalidOperationException("Grok API key missing");
                var req = new ChatRequest
                {
                    model = _model,
                    messages = new System.Collections.Generic.List<ChatMessage> {
                        new ChatMessage{ role = "user", content = userPrompt }
                    }
                };

                var json = JsonUtility.ToJson(req);
                var endpoint = $"{_baseUrl}/chat/completions"; // placeholder path

#if UNITY_WEBGL && !UNITY_EDITOR
                using (var uwr = new UnityWebRequest(endpoint, "POST"))
                {
                    byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
                    uwr.uploadHandler = new UploadHandlerRaw(bodyRaw);
                    uwr.downloadHandler = new DownloadHandlerBuffer();
                    uwr.SetRequestHeader("Content-Type", "application/json");
                    uwr.SetRequestHeader("Authorization", $"Bearer {_apiKey}");
                    var op = uwr.SendWebRequest();
                    while (!op.isDone) await Task.Yield();
#if UNITY_2020_2_OR_NEWER
                    if (uwr.result != UnityWebRequest.Result.Success)
#else
                    if (uwr.isNetworkError || uwr.isHttpError)
#endif
                        throw new Exception($"HTTP {uwr.responseCode}: {uwr.error}");
                    var respJson = uwr.downloadHandler.text;
                    return JsonUtility.FromJson<ChatResponse>(respJson);
                }
#else
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
                request.Headers.Add("Authorization", $"Bearer {_apiKey}");
                request.Content = content;

                using var response = await _http.SendAsync(request);
                var respText = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                    throw new Exception($"HTTP {(int)response.StatusCode}: {respText}");

                return JsonUtility.FromJson<ChatResponse>(respText);
#endif
            }
        
            /// <summary>
            /// Wrapper that retries ChatAsync with exponential backoff on transient errors.
            /// Retries on HTTP 429/5xx indicated by thrown Exception message, or any network Exception.
            /// </summary>
            public async Task<ChatResponse> ChatWithRetryAsync(string userPrompt, int maxAttempts = 5, System.Threading.CancellationToken cancellationToken = default)
            {
                return await Utils.RetryPolicy.ExecuteAsync(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    return await ChatAsync(userPrompt);
                },
                maxAttempts: maxAttempts,
                shouldRetry: (ex, attempt) =>
                {
                    // Lightweight heuristic; you can refine by custom exception types/status codes
                    var msg = ex.Message ?? string.Empty;
                    return msg.Contains("HTTP 429") || msg.Contains("HTTP 5") || msg.Contains("timeout") || msg.Contains("temporarily") || msg.Contains("network");
                },
                cancellationToken: cancellationToken);
            }

            /// <summary>
            /// Streaming chat using text/event-stream (SSE). Calls onChunk for each data message.
            /// Not supported on WebGL in this starter (use a JS plugin + WebGL bridge); throws on WebGL.
            /// </summary>
            public async System.Threading.Tasks.Task StreamingChatAsync(
                string userPrompt,
                System.Action<string> onChunk,
                System.Threading.CancellationToken cancellationToken = default)
            {
                if (string.IsNullOrEmpty(_apiKey)) throw new System.InvalidOperationException("Grok API key missing");
                if (onChunk == null) onChunk = _ => {};

                var req = new Models.ChatRequest
                {
                    model = _model,
                    messages = new System.Collections.Generic.List<Models.ChatMessage> {
                        new Models.ChatMessage{ role = "user", content = userPrompt }
                    },
                    stream = true
                };

                var json = UnityEngine.JsonUtility.ToJson(req);
                var endpoint = $"{_baseUrl}/chat/completions"; // placeholder path

#if UNITY_WEBGL && !UNITY_EDITOR
                throw new System.NotSupportedException("Streaming is not supported on WebGL in this starter. Use a JS plugin for SSE and bridge to C#.");
#else
                using var request = new System.Net.Http.HttpRequestMessage(System.Net.Http.HttpMethod.Post, endpoint);
                request.Headers.Add("Authorization", $"Bearer {_apiKey}");
                request.Headers.Accept.ParseAdd("text/event-stream");
                request.Content = new System.Net.Http.StringContent(json, System.Text.Encoding.UTF8, "application/json");

                using var response = await _http.SendAsync(request, System.Net.Http.HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync();
                    throw new System.Exception($"HTTP {(int)response.StatusCode}: {body}");
                }

                using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
                using var reader = new System.IO.StreamReader(stream, System.Text.Encoding.UTF8);
                while (!reader.EndOfStream && !cancellationToken.IsCancellationRequested)
                {
                    var line = await reader.ReadLineAsync();
                    if (line == null) break;
                    if (line.StartsWith("data:"))
                    {
                        var payload = line.Substring("data:".Length).Trim();
                        if (payload == "[DONE]") break;
                        // Pass raw chunk (JSON line) to caller; they can parse or append text
                        onChunk(payload);
                    }
                }
#endif
            }
}
    }
