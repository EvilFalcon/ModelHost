using System;
using Data.ScriptableObjects;
using Mirror;
using Network.Events;
using Network.Interfaces;
using UnityEngine;
using Zenject;

namespace Network.Services
{
    public class NetworkManagerService : MonoBehaviour, INetworkManager
    {
        [SerializeField] private CustomNetworkManager _networkManager;
        private INetworkConfig _networkConfig;
        private IPrefabsCollection _prefabsCollection;
        private IMessageBroker _messageBroker;

        public bool IsServerActive => NetworkServer.active;
        public bool IsClientConnected => NetworkClient.isConnected;
        public int PlayerCount => NetworkServer.connections.Count;

        public event Action OnServerStarted;
        public event Action OnServerStopped;
        public event Action<PlayerConnectedEvent> OnPlayerConnected;
        public event Action<PlayerDisconnectedEvent> OnPlayerDisconnected;

        [Inject]
        private void Construct(INetworkConfig networkConfig, IPrefabsCollection prefabsCollection, IMessageBroker messageBroker)
        {
            _networkConfig = networkConfig;
            _prefabsCollection = prefabsCollection;
            _messageBroker = messageBroker;
        }

        public void Initialize()
        {
            if (!ConfigureNetworkSettings())
            {
                _messageBroker?.Publish(new NetworkErrorEvent("NetworkManager not found in scene", 1100, true));
                Debug.LogError("Mirror NetworkManager.singleton is null. Please add and configure NetworkManager in the scene.");
                return;
            }

            RegisterPrefabs();
        }

        private bool ConfigureNetworkSettings()
        {
            if (_networkManager == null)
            {
                return false;
            }

            _networkManager.networkAddress = _networkConfig.ServerAddress;
            _networkManager.maxConnections = _networkConfig.MaxConnections;
            
            // Проверяем, используем ли мы CustomNetworkManager
            if (NetworkManager.singleton is CustomNetworkManager customManager)
            {
                Debug.Log("Using CustomNetworkManager for proper dependency injection");
            }
            else
            {
                Debug.LogWarning("Consider using CustomNetworkManager for proper dependency injection in Mirror-created objects");
            }
            
            // Устанавливаем playerPrefab
            _networkManager.playerPrefab = _prefabsCollection.PlayerPrefab;
            
            return true;
        }

        private void RegisterPrefabs()
        {
            if (_networkConfig.SpawnablePrefabs != null)
            {
                foreach (var prefab in _networkConfig.SpawnablePrefabs)
                {
                    NetworkClient.RegisterPrefab(prefab);
                }
            }
        }

        public void StartHost()
        {
            try
            {
                if (NetworkManager.singleton == null)
                {
                    throw new InvalidOperationException("NetworkManager.singleton is null");
                }
                NetworkManager.singleton.StartHost();
                _messageBroker.Publish(new NetworkStatusEvent("Host started", true));
            }
            catch (Exception e)
            {
                _messageBroker.Publish(new NetworkErrorEvent($"Failed to start host: {e.Message}", 1001));
            }
        }

        public void StartClient(string address)
        {
            try
            {
                if (NetworkManager.singleton == null)
                {
                    throw new InvalidOperationException("NetworkManager.singleton is null");
                }
                ApplyAddressAndPort(address);
                Debug.Log($"Connecting to {NetworkManager.singleton.networkAddress} using transport {Transport.active?.GetType().Name}");
                NetworkManager.singleton.StartClient();
                // Покажем игровой UI сразу после старта клиента
                _messageBroker.Publish(new NetworkStatusEvent("Client started", true));
            }
            catch (Exception e)
            {
                _messageBroker.Publish(new NetworkErrorEvent($"Failed to start client: {e.Message}", 1002));
            }
        }

        private void ApplyAddressAndPort(string address)
        {
            if (string.IsNullOrEmpty(address))
            {
                address = _networkConfig.ServerAddress;
            }

            // Parse address:port format
            string[] parts = address.Split(':');
            string host = parts[0];
            int port = parts.Length > 1 ? int.Parse(parts[1]) : _networkConfig.ServerPort;

            NetworkManager.singleton.networkAddress = host;
            SetTransportPort(port);
        }

        private void SetTransportPort(int port)
        {
            var transport = Transport.active;
            if (transport == null)
            {
                Debug.LogWarning("No active transport found");
                return;
            }

            var type = transport.GetType();

            // Try field "Port" (e.g., Telepathy)
            var fieldUpper = type.GetField("Port");
            if (fieldUpper != null)
            {
                try
                {
                    fieldUpper.SetValue(transport, Convert.ChangeType(port, fieldUpper.FieldType));
                    return;
                }
                catch
                {
                }
            }

            // Try field "port" (e.g., Telepathy)
            var fieldLower = type.GetField("port");

            if (fieldLower != null)
            {
                try
                {
                    fieldLower.SetValue(transport, Convert.ChangeType(port, fieldLower.FieldType));
                    return;
                }
                catch
                {
                }
            }

            Debug.LogWarning($"Could not set port on transport {type.Name}. Please set it in the inspector.");
        }

        public void StartServer()
        {
            try
            {
                if (NetworkManager.singleton == null)
                {
                    throw new InvalidOperationException("NetworkManager.singleton is null");
                }
                NetworkManager.singleton.StartServer();
                _messageBroker.Publish(new NetworkStatusEvent("Server started"));
            }
            catch (Exception e)
            {
                _messageBroker.Publish(new NetworkErrorEvent($"Failed to start server: {e.Message}", 1003));
            }
        }

        public void Shutdown()
        {
            if (IsServerActive)
            {
                NetworkManager.singleton.StopHost();
            }
            else if (IsClientConnected)
            {
                NetworkManager.singleton.StopClient();
            }
        }

        public void SendChatMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                _messageBroker?.Publish(new NetworkErrorEvent("Message cannot be empty", 2001));
                return;
            }

            if (!NetworkClient.isConnected)
            {
                _messageBroker?.Publish(new NetworkErrorEvent("Not connected", 2003));
                return;
            }

            var identity = NetworkClient.localPlayer;

            if (identity == null)
            {
                _messageBroker?.Publish(new NetworkErrorEvent("Local player not spawned", 2004));
                return;
            }

            var playerChat = identity.GetComponent<Entities.Player.Components.PlayerChat>();

            if (playerChat == null)
            {
                _messageBroker?.Publish(new NetworkErrorEvent("Player chat component not found", 2005));
                return;
            }

            // Используем единую валидацию/кулдаун PlayerChat
            playerChat.HandleOutgoingMessage(message);
        }
    }
}