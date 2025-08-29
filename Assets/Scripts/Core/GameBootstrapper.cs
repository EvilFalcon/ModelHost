using Network.Events;
using Network.Interfaces;
using UnityEngine;
using Zenject;

public class GameBootstrapper : MonoBehaviour
{
    
    [Inject] private INetworkManager _networkManager;
    [Inject] private IMessageBroker _messageBroker;

    private void Awake()
    {
        Debug.Log("[Bootstrap] GameBootstrapper.Awake()");
        RegisterEventHandlers();
        StartApplication();
    }
    
    private void RegisterEventHandlers()
    {
        _messageBroker.Subscribe<PlayerConnectedEvent>(OnPlayerConnected);
        _messageBroker.Subscribe<ChatMessageEvent>(OnChatMessage);
        _messageBroker.Subscribe<NetworkErrorEvent>(OnNetworkError);
    }

    private void StartApplication()
    {
        _networkManager.Initialize();

        Debug.Log("Game application started successfully");
    }

    private void OnPlayerConnected(PlayerConnectedEvent e)
    {
        Debug.Log($"Player connected: {e.PlayerName} (ID: {e.ConnectionId})");
    }

    private void OnChatMessage(ChatMessageEvent e)
    {
        Debug.Log($"Chat message: {e.Message}");
    }

    private void OnNetworkError(NetworkErrorEvent e)
    {
        Debug.LogError($"Network error: {e.ErrorMessage} (Code: {e.ErrorCode})");
    }

    private void OnDestroy()
    {
        _messageBroker.Unsubscribe<PlayerConnectedEvent>(OnPlayerConnected);
        _messageBroker.Unsubscribe<ChatMessageEvent>(OnChatMessage);
        _messageBroker.Unsubscribe<NetworkErrorEvent>(OnNetworkError);

        _networkManager.Shutdown();
    }
}