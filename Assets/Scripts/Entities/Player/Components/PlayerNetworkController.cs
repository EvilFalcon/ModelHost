using Mirror;
using Network.Events;
using Network.Services;
using UnityEngine;

namespace Entities.Player.Components
{
    public class PlayerNetworkController : NetworkBehaviour
    {
        [Header("Dependencies")] [SerializeField]
        private PlayerMovement movement;

        [SerializeField] private PlayerAnimation animation;
        [SerializeField] private PlayerChat chat;
        [SerializeField] private PlayerData data;

        private IMessageBroker messageBroker;
        private string _playerName;

        public void Initialize(int connectionId, string playerName)
        {
            messageBroker = ServiceLocator.Get<IMessageBroker>();
            _playerName = playerName;

           // movement.Initialize();
            animation.Initialize(connectionId,isLocalPlayer);
            chat.Initialize(connectionId, playerName);
            //data.Initialize(connectionId);

            messageBroker.Publish(new PlayerConnectedEvent(connectionId, playerName));
        }

        public override void OnStartLocalPlayer()
        {
            // Resolve nickname (stored or random)
            string savedName = PlayerPrefs.GetString("PlayerNick", string.Empty);
            if (string.IsNullOrWhiteSpace(savedName))
            {
                savedName = $"Player_{Random.Range(1000, 9999)}";
                PlayerPrefs.SetString("PlayerNick", savedName);
                PlayerPrefs.Save();
            }

            _playerName = savedName;
            CmdSetNickname(savedName);
        }

        [Command(requiresAuthority = false)]
        public void CmdSendChatMessage(string message)
        {
            // Форматирование и рассылка выполняются на сервере
            string senderName = data != null ? data.GetPlayerName() : _playerName;
            if (string.IsNullOrWhiteSpace(senderName)) senderName = "Player";

            string formatted = $"{senderName}: {message}";
            Debug.Log($"[Server] Broadcast: {formatted}");
            RpcReceiveChatMessage(formatted);
        }

        [ClientRpc]
        public void RpcReceiveChatMessage(string formattedMessage)
        {
            Debug.Log($"[Client] Received: {formattedMessage}");
            chat.HandleIncomingMessage(formattedMessage);
        }

        [Command]
        private void CmdSetNickname(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return;
            data.SetPlayerName(name);
        }

        private void Update()
        {
            if (!isLocalPlayer) return;

            movement.HandleMovementInput();
            animation.UpdateAnimationState();

            var uiManager = ServiceLocator.Get<UI.UIManager>();
            bool uiTyping = uiManager != null && uiManager.IsChatInputActive;

            if (!uiTyping && Input.GetKeyDown(KeyCode.Space))
            {
                string payload = $"Привет от {_playerName}";
                if (chat == null || chat.ValidateMessage(payload))
                {
                    Debug.Log($"[Client] Send Space payload: {payload}");
                    CmdSendChatMessage(payload);
                }
            }

            if (!uiTyping && Input.GetKeyDown(KeyCode.F))
            {
                CmdSpawnCube();
            }
        }

        [Command(requiresAuthority = false)]
        private void CmdSpawnCube()
        {
            var prefabs = ServiceLocator.Get<Data.ScriptableObjects.PrefabsCollection>();
            if (prefabs == null || prefabs.CubePrefab == null)
                return;

            Vector3 spawnPos = transform.position + transform.forward * 2f + Vector3.up * 0.5f;
            Quaternion spawnRot = Quaternion.identity;
            var go = Instantiate(prefabs.CubePrefab, spawnPos, spawnRot);

            if (!go.TryGetComponent<Rigidbody>(out var rb))
            {
                rb = go.AddComponent<Rigidbody>();
            }
            rb.useGravity = true;
            rb.isKinematic = false;
            rb.velocity = Vector3.zero;

            NetworkServer.Spawn(go);
        }

        private void OnDestroy()
        {
            if (messageBroker != null)
            {
                messageBroker.Publish(new PlayerDisconnectedEvent(connectionToClient.connectionId));
            }
        }
    }
}