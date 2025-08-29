using Network.Services;

namespace Network.Events
{
    public class NetworkStatusEvent : IMessage
    {
        public NetworkStatusEvent(string message, bool isConnected)
        {
            Message = message;
            IsConnected = isConnected;
        }

        public NetworkStatusEvent(string message)
        {
            Message = message;
        }
        
        public string Message { get; }
        public bool IsConnected { get; set; }
    }
}