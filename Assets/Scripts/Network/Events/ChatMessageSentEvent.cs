using System;
using Network.Services;

namespace Network.Events
{
    public class ChatMessageSentEvent : IMessage
    {
        public string Message { get; }
        public DateTime SendTime { get; }
    
        public ChatMessageSentEvent(string message)
        {
            Message = message;
            SendTime = DateTime.Now;
        }
    }
}