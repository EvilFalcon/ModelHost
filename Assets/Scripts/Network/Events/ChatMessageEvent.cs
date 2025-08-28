using Network.Services;

namespace Network.Events
{
    using System;

    public class ChatMessageEvent : IMessage
    {
        public string Message { get; }
        public string Sender { get; }
        public DateTime Timestamp { get; }
        public int Channel { get; }
    
        public ChatMessageEvent(string message, string sender = "", int channel = 0)
        {
            Message = message ?? throw new ArgumentNullException(nameof(message));
            Sender = sender;
            Timestamp = DateTime.Now;
            Channel = channel;
        }
    }
}