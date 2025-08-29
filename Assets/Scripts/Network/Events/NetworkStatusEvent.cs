using System;
using Network.Services;

namespace Network.Events
{
    public class NetworkStatusEvent : IMessage
    {
        public string StatusMessage { get; }
        public DateTime StatusTime { get; }
        public bool IsConnected { get; }
    
        public NetworkStatusEvent(string statusMessage, bool isConnected = true)
        {
            StatusMessage = statusMessage;
            StatusTime = DateTime.Now;
            IsConnected = isConnected;
        }
    }
}