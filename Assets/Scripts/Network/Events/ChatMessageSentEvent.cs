using System;
using Network.Services;

namespace Network.Events
{
    public class ChatMessageSentEvent : IMessage
    {
        public ChatMessageSentEvent(string message)
        {
            Message = message;
            SendTime = DateTime.Now;
        }

        public string Message { get; }
        public DateTime SendTime { get; }
    }
}