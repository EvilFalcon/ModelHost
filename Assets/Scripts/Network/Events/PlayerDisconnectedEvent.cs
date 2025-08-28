using Network.Services;

namespace Network.Events
{
    public class PlayerDisconnectedEvent : IMessage
    {
        public int ConnectionId { get; }
    
        public PlayerDisconnectedEvent(int connectionId)
        {
            ConnectionId = connectionId;
        }
    }
}