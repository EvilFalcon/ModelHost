using Data.ScriptableObjects;
using Entities.Player.Factories;
using Mirror;
using Network.Events;
using Network.Interfaces;
using Network.Services;
using UI;
using UnityEngine;
using UnityEngine.Serialization;

public class GameBootstrapper : MonoBehaviour
{
    //[Header("Configuration Files")] [SerializeField]
    //private GameConfig _gameConfig;

    [SerializeField] private NetworkConfig _networkConfig;
    [SerializeField] private UIManager _uiManager;
    [FormerlySerializedAs("_playerConfig")] [SerializeField] private PrefabsCollection _prefabsCollection;

    [SerializeField] private NetworkManagerService _networkManager;
    private IMessageBroker _messageBroker;
    private IPlayerFactory _playerFactory;

    private void Awake()
    {
        InitializeServices();
        ConfigureApplication();
        RegisterEventHandlers();
        StartApplication();
    }

    private void InitializeServices()
    {
        // Инициализация ядра
        _messageBroker = new MessageBrokerService();
        _playerFactory = new PlayerFactoryService(_prefabsCollection);

        // Сетевые сервисы
        if (_networkManager == null)
        {
            _networkManager = FindObjectOfType<NetworkManagerService>();
            if (_networkManager == null)
            {
                var go = new GameObject("NetworkManagerService");
                _networkManager = go.AddComponent<NetworkManagerService>();
            }
        }
        _networkManager.Configure(_networkConfig, _prefabsCollection, _messageBroker, _playerFactory);

        // UI сервисы


        // Регистрация в Service Locator
        ServiceLocator.Register<IMessageBroker>(_messageBroker);
        ServiceLocator.Register<INetworkManager>(_networkManager);
        ServiceLocator.Register<IPlayerFactory>(_playerFactory);
        ServiceLocator.Register<UIManager>(_uiManager);
        ServiceLocator.Register<PrefabsCollection>(_prefabsCollection);
    }

    private void ConfigureApplication()
    {
        // Application.targetFrameRate = _gameConfig.TargetFrameRate;
        // QualitySettings.vSyncCount = _gameConfig.VSyncEnabled ? 1 : 0;
        // Physics.autoSimulation = _gameConfig.PhysicsAutoSimulation;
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
        _uiManager.Initialize(_messageBroker);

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