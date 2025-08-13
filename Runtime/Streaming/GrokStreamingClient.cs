
    using System;
    using System.Text;
    using System.Threading.Tasks;
    using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
    using UnityEngine.Networking;
#else
    using System.Net.Http;
    using System.IO;
#endif

    namespace Grok.Unity.Streaming
    {
        public class GrokStreamingClient
        {
            private readonly string _apiKey;
            private readonly string _baseUrl;
            private readonly string _model;

#if !(UNITY_WEBGL && !UNITY_EDITOR)
            private static readonly HttpClient _http = new HttpClient
            {
                Timeout = TimeSpan.FromMinutes(5)
            };
#endif

            public GrokStreamingClient(GrokSettings settings = null)
            {
                settings ??= GrokSettings.LoadOrCreate();
                _apiKey = settings.apiKey;
                _baseUrl = settings.baseUrl.TrimEnd('/');
                _model = settings.defaultModel;
            }

            /// <summary>
            /// Connect to Grok streaming endpoint and invoke onChunk for each delta text piece.
            /// </summary>
            public async Task StreamChatAsync(string userPrompt, Action<string> onChunk, Action onComplete = null)
            {
                if (string.IsNullOrEmpty(_apiKey))
                    throw new InvalidOperationException("Grok API key missing");

                var payload = new Models.ChatRequest
                {
                    model = _model,
                    messages = new System.Collections.Generic.List<Models.ChatMessage>
                    {
                        new Models.ChatMessage{ role = "user", content = userPrompt }
                    },
                    stream = true
                };
                var json = JsonUtility.ToJson(payload);
                var endpoint = $"{_baseUrl}/chat/completions"; // SSE path placeholder

#if UNITY_WEBGL && !UNITY_EDITOR
                Debug.LogWarning("Streaming SSE not implemented for WebGL in this sample.");
                await Task.CompletedTask;
#else
                using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
                request.Headers.Add("Authorization", $"Bearer {_apiKey}");
                request.Headers.Add("Accept", "text/event-stream");
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"HTTP {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync()}");
                }

                using var stream = await response.Content.ReadAsStreamAsync();
                using var reader = new StreamReader(stream);
                string line;
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    if (line.StartsWith("data:"))
                    {
                        var data = line.Substring(5).Trim();
                        if (data == "[DONE]")
                        {
                            break;
                        }
                        try
                        {
                            var delta = JsonUtility.FromJson<StreamingDelta>(data);
                            if (!string.IsNullOrEmpty(delta?.choices?[0]?.delta?.content))
                            {
                                onChunk?.Invoke(delta.choices[0].delta.content);
                            }
                        }
                        catch (Exception ex)
                        {
                            Debug.LogWarning($"[GrokStreaming] Parse error: {ex.Message}");
                        }
                    }
                }
                onComplete?.Invoke();
#endif
            }

            [Serializable]
            private class StreamingDelta
            {
                public Choice[] choices;
            }

            [Serializable]
            private class Choice
            {
                public Delta delta;
            }

            [Serializable]
            private class Delta
            {
                public string content;
            }
        }
    }
