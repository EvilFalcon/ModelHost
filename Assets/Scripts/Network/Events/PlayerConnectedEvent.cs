using Network.Services;

namespace Network.Events
{
    public class PlayerConnectedEvent : IMessage
    {
        public int ConnectionId { get; }
        public string PlayerName { get; }
    
        public PlayerConnectedEvent(int connectionId, string playerName)
        {
            ConnectionId = connectionId;
            PlayerName = playerName;
        }
    }
}