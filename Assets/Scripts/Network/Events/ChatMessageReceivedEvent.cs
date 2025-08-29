using System;
using Network.Services;

namespace Network.Events
{
    public class ChatMessageReceivedEvent : IMessage
    {
        public ChatMessageReceivedEvent(string formattedMessage)
        {
            FormattedMessage = formattedMessage;
            ReceivedTime = DateTime.Now;
        }

        public string FormattedMessage { get; }
        public DateTime ReceivedTime { get; }
    }
}