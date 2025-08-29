using Network.Services;

namespace Network.Events
{
    public class PlayerConnectedEvent : IMessage
    {
        public PlayerConnectedEvent(string playerName, int connectionId)
        {
            PlayerName = playerName;
            ConnectionId = connectionId;
        }

        public string PlayerName { get; }
        public int ConnectionId { get; }
    }
}