
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Threading.Tasks;
using Grok.Unity;

public class ChatUI : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField inputField;
    public Button sendButton;
    public ScrollRect scrollRect;
    public TMP_Text transcript;

    private GrokClient client;
    private bool isBusy;

    void Awake()
    {
        client = new GrokClient();
        sendButton.onClick.AddListener(OnSendClicked);
    }

    private async void OnSendClicked()
    {
        if (isBusy) return;
        var text = inputField != null ? inputField.text : "";
        if (string.IsNullOrWhiteSpace(text)) return;

        AppendLine($"> You: {text}");
        inputField.text = "";
        isBusy = true;
        sendButton.interactable = false;

        try
        {
            var resp = await client.ChatAsync(text);
            var reply = (resp != null && resp.choices != null && resp.choices.Count > 0)
                ? resp.choices[0].message.content
                : "(no reply)";
            AppendLine($"Grok: {reply}");
        }
        catch (System.Exception ex)
        {
            AppendLine($"[Error] {ex.Message}");
        }
        finally
        {
            isBusy = false;
            sendButton.interactable = true;
            ScrollToBottom();
        }
    }

    private void AppendLine(string line)
    {
        if (transcript == null) return;
        transcript.text += (transcript.text.Length > 0 ? "\n" : "") + line;
    }

    private void ScrollToBottom()
    {
        Canvas.ForceUpdateCanvases();
        if (scrollRect != null)
        {
            scrollRect.verticalNormalizedPosition = 0f;
        }
    }
}
