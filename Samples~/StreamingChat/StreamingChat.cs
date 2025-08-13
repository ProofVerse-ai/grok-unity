
using UnityEngine;
using TMPro;
using System.Threading;
using System.Threading.Tasks;
using Grok.Unity;

public class StreamingChat : MonoBehaviour
{
    public TMP_Text transcript;
    private GrokClient client;
    private CancellationTokenSource cts;

    void Awake()
    {
        client = new GrokClient();
        cts = new CancellationTokenSource();
    }

    async void Start()
    {
        await StartStream("Write a single sentence, slowly.");
    }

    public async Task StartStream(string prompt)
    {
        if (transcript != null) transcript.text = "";
        try
        {
            await client.StreamingChatAsync(prompt, OnChunk, cts.Token);
        }
        catch (System.Exception ex)
        {
            Append($"[Error] {ex.Message}");
        }
    }

    private void OnChunk(string jsonLine)
    {
        // This assumes the provider sends SSE JSON chunks with a 'delta' or text field.
        // For now, we simply append the raw line. Customize to parse your exact schema.
        Append(jsonLine);
    }

    private void Append(string s)
    {
        if (transcript == null) return;
        transcript.text += (transcript.text.Length > 0 ? "\n" : "") + s;
    }

    void OnDestroy()
    {
        cts.Cancel();
        cts.Dispose();
    }
}
