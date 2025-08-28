using Network.Services;

namespace Network.Events
{
    public class ChatMessageBroadcastEvent : IMessage
    {
        public string Message { get; }
    
        public ChatMessageBroadcastEvent(string message)
        {
            Message = message;
        }
    }
}