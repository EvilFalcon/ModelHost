using System;
using Data.ScriptableObjects;
using Entities.Player.Factories;
using Mirror;
using Network.Events;
using Network.Interfaces;
using UnityEngine;

namespace Network.Services
{
    public class NetworkManagerService : MonoBehaviour, INetworkManager
    {
        private NetworkConfig _networkConfig;
        private PrefabsCollection _prefabsCollection;
        private IMessageBroker messageBroker;
        private IPlayerFactory playerFactory;

        public bool IsServerActive => NetworkServer.active;
        public bool IsClientConnected => NetworkClient.isConnected;
        public int PlayerCount => NetworkServer.connections.Count;

        public event Action OnServerStarted;
        public event Action OnServerStopped;
        public event Action<PlayerConnectedEvent> OnPlayerConnected;
        public event Action<PlayerDisconnectedEvent> OnPlayerDisconnected;

        public void Configure(NetworkConfig networkConfig, PrefabsCollection prefabsCollection, IMessageBroker messageBroker, IPlayerFactory playerFactory)
        {
            _networkConfig = networkConfig;
            _prefabsCollection = prefabsCollection;
            this.messageBroker = messageBroker;
            this.playerFactory = playerFactory;
        }

        public void Initialize()
        {
            ConfigureNetworkSettings();

            RegisterPrefabs();
        }

        private void ConfigureNetworkSettings()
        {
            NetworkManager.singleton.networkAddress = _networkConfig.ServerAddress;
            NetworkManager.singleton.maxConnections = _networkConfig.MaxConnections;
            NetworkManager.singleton.playerPrefab = _prefabsCollection.PlayerPrefab;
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
                NetworkManager.singleton.StartHost();
                messageBroker.Publish(new NetworkStatusEvent("Host started", true));
            }
            catch (Exception e)
            {
                messageBroker.Publish(new NetworkErrorEvent($"Failed to start host: {e.Message}", 1001));
            }
        }

        public void StartClient(string address)
        {
            try
            {
                ApplyAddressAndPort(address);
                Debug.Log($"Connecting to {NetworkManager.singleton.networkAddress} using transport {Transport.active?.GetType().Name}");
                NetworkManager.singleton.StartClient();
                // Покажем игровой UI сразу после старта клиента
                messageBroker.Publish(new NetworkStatusEvent("Client started", true));
            }
            catch (Exception e)
            {
                messageBroker.Publish(new NetworkErrorEvent($"Failed to start client: {e.Message}", 1002));
            }
        }

        private void ApplyAddressAndPort(string address)
        {
            if (string.IsNullOrWhiteSpace(address)) return;

            string host = address;
            int? port = null;

            int colonIndex = address.LastIndexOf(':');

            if (colonIndex > 0 && colonIndex < address.Length - 1)
            {
                host = address.Substring(0, colonIndex);
                string portStr = address.Substring(colonIndex + 1);

                if (int.TryParse(portStr, out int parsed))
                {
                    port = parsed;
                }
            }

            NetworkManager.singleton.networkAddress = host;

            if (port.HasValue)
            {
                TrySetTransportPort(port.Value);
            }
        }

        private void TrySetTransportPort(int port)
        {
            var transport = Transport.active;
            if (transport == null) return;

            var type = transport.GetType();

            // Try property "Port" (e.g., KCP)
            var prop = type.GetProperty("Port");

            if (prop != null && prop.CanWrite)
            {
                try
                {
                    prop.SetValue(transport, Convert.ChangeType(port, prop.PropertyType));
                    return;
                }
                catch
                {
                }
            }

            // Try field "Port"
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
                NetworkManager.singleton.StartServer();
                messageBroker.Publish(new NetworkStatusEvent("Server started"));
            }
            catch (Exception e)
            {
                messageBroker.Publish(new NetworkErrorEvent($"Failed to start server: {e.Message}", 1003));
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
                messageBroker?.Publish(new NetworkErrorEvent("Message cannot be empty", 2001));
                return;
            }

            if (_networkConfig != null && message.Length > _networkConfig.MaxChatMessageLength)
            {
                messageBroker?.Publish(new NetworkErrorEvent($"Message too long (max {_networkConfig.MaxChatMessageLength} chars)", 2002));
                return;
            }

            if (!NetworkClient.isConnected)
            {
                messageBroker?.Publish(new NetworkErrorEvent("Not connected", 2003));
                return;
            }

            var identity = NetworkClient.localPlayer;

            if (identity == null)
            {
                messageBroker?.Publish(new NetworkErrorEvent("Local player not spawned", 2004));
                return;
            }

            var controller = identity.GetComponent<Entities.Player.Components.PlayerNetworkController>();

            if (controller == null)
            {
                messageBroker?.Publish(new NetworkErrorEvent("Player controller not found", 2005));
                return;
            }

            controller.CmdSendChatMessage(message);
        }

        private void HandleServerStarted()
        {
            OnServerStarted?.Invoke();
            messageBroker.Publish(new NetworkStatusEvent("Server started successfully"));
        }

        private void HandleServerStopped()
        {
            OnServerStopped?.Invoke();
            messageBroker.Publish(new NetworkStatusEvent("Server stopped"));
        }
    }
}