
using System.Collections.Generic;

namespace Grok.Unity.Models
{
    [System.Serializable]
    public class ChatChoice
    {
        public int index;
        public ChatMessage message;
        public string finish_reason;
    }

    [System.Serializable]
    public class ChatResponse
    {
        public string id;
        public long created;
        public string model;
        public List<ChatChoice> choices;
    }
}
