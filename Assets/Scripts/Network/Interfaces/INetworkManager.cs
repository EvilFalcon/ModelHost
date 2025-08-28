using System;
using Network.Events;

namespace Network.Interfaces
{
    public interface INetworkManager
    {
        event Action OnServerStarted;
        event Action OnServerStopped;
        event Action<PlayerConnectedEvent> OnPlayerConnected;
        event Action<PlayerDisconnectedEvent> OnPlayerDisconnected;
    
        bool IsServerActive { get; }
        bool IsClientConnected { get; }
        int PlayerCount { get; }
    
        void Initialize();
        void StartHost();
        void StartClient(string address);
        void StartServer();
        void Shutdown();
        void SendChatMessage(string message);
    }
}