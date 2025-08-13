
using System.Collections.Generic;

namespace Grok.Unity.Models
{
    [System.Serializable]
    public class ChatMessage
    {
        public string role;
        public string content;
    }

    [System.Serializable]
    public class ChatRequest
    {
        public string model;
        public List<ChatMessage> messages;
        public float temperature = 0.7f;
        public int max_tokens = 256;
        public bool stream = false;
    }
}
