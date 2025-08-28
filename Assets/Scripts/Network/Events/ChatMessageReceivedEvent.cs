using System;
using Network.Services;

namespace Network.Events
{
    public class ChatMessageReceivedEvent : IMessage
    {
        public string FormattedMessage { get; }
        public DateTime ReceivedTime { get; }
    
        public ChatMessageReceivedEvent(string formattedMessage)
        {
            FormattedMessage = formattedMessage;
            ReceivedTime = DateTime.Now;
        }
    }
}