using Network.Services;

namespace Network.Events
{
    public class ChatMessageBroadcastEvent : IMessage
    {
        public ChatMessageBroadcastEvent(string message)
        {
            Message = message;
        } 

        public string Message { get; }
    }
}