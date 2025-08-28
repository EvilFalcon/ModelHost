using Data.ScriptableObjects;
using Entities.Player.Components;
using Entities.Player.Factories;
using Mirror;
using UnityEngine;

namespace Network.Services
{
    public class PlayerFactoryService : IPlayerFactory
    {
        private readonly PrefabsCollection config;
        private GameObject playerPrefab;
        private int playerCount;

        public PlayerFactoryService(PrefabsCollection config)
        {
            this.config = config ?? throw new System.ArgumentNullException(nameof(config));
            this.playerPrefab = config.PlayerPrefab;
            this.playerCount = 0;

            ValidatePrefab();
        }

        public GameObject CreatePlayer(NetworkConnection conn, Vector3 position, Quaternion rotation)
        {
            if (playerPrefab == null)
            {
                throw new System.InvalidOperationException("Player prefab is not registered");
            }

            try
            {
                GameObject player = Object.Instantiate(playerPrefab, position, rotation);
                player.name = $"Player_{playerCount++}";

                InitializePlayerComponents(player, conn);
               // ApplyPlayerConfiguration(player);

                Debug.Log($"Player created: {player.name} at {position}");
                return player;
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Failed to create player: {ex.Message}");
                throw;
            }
        }

        private void ValidatePrefab()
        {
            if (playerPrefab == null)
            {
                Debug.LogError("Player prefab is null in configuration");
                return;
            }

            if (playerPrefab.GetComponent<NetworkIdentity>() == null)
            {
                Debug.LogError("Player prefab must have NetworkIdentity component");
            }

            if (playerPrefab.GetComponent<PlayerNetworkController>() == null)
            {
                Debug.LogWarning("Player prefab doesn't have PlayerNetworkController component");
            }
        }

        private void InitializePlayerComponents(GameObject player, NetworkConnection conn)
        {
            var networkIdentity = player.GetComponent<NetworkIdentity>();

            if (networkIdentity == null)
            {
                Debug.LogError("Player prefab missing NetworkIdentity");
                return;
            }
            // Initialize controller if present
            var controller = player.GetComponent<PlayerNetworkController>();

            if (controller != null)
            {
                controller.Initialize(playerCount, player.name);
            }

            // Initialize other components
            InitializeComponent<PlayerMovement>(player);
            InitializeComponent<PlayerAnimation>(player);
            InitializeComponent<PlayerChat>(player);
            InitializeComponent<PlayerData>(player);
        }

        private void InitializeComponent<T>(GameObject player) where T : MonoBehaviour
        {
            var component = player.GetComponent<T>();

            if (component != null)
            {
                // Component-specific initialization can be added here
                Debug.Log($"Initialized {typeof(T).Name} component");
            }
        }
    }
}