using Mirror;
using Network.Interfaces;
using UnityEngine;
using Data.ScriptableObjects;
using UI;
using Zenject;

namespace Entities.Player.Components
{
    public class PlayerNetworkController : NetworkBehaviour
    {
        [Header("Dependencies")] [SerializeField]
        private PlayerMovement movement;

        [SerializeField] private PlayerAnimation animation;
        [SerializeField] private PlayerChat chat;
        [SerializeField] private PlayerData data;
        [SerializeField] private PlayerCameraController cameraController;
        
        private string _playerName;
        private UIManager _uiManager;
        private IPrefabsCollection _prefabsCollection;

        [Inject]
        private void Construct(UIManager uiManager, IPrefabsCollection prefabsCollection, IMessageBroker messageBroker)
        {
            _uiManager = uiManager;
            _prefabsCollection = prefabsCollection;
            chat.Constructor(messageBroker);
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

            // Настраиваем камеру для движения в Minecraft-стиле
            SetupMinecraftStyleCamera();
        }

        private void SetupMinecraftStyleCamera()
        {
            if (cameraController == null)
            {
                cameraController = GetComponent<PlayerCameraController>();
            }

            if (movement != null && cameraController != null)
            {
                // Передаем камеру в PlayerMovement для правильного движения
                var cameraTransform = cameraController.CameraTransform;

                if (cameraTransform != null)
                {
                    // Используем reflection для установки приватного поля _cameraTransform
                    var field = typeof(PlayerMovement).GetField("_cameraTransform",
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

                    if (field != null)
                    {
                        field.SetValue(movement, cameraTransform);
                    }
                }
            }
        }

        [Command]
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
            Debug.Log($"[Client RpcReceiveChatMessage] Received: {formattedMessage}");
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

            // Проверяем, не заблокирован ли курсор (для чата)

            movement.HandleMovementInput();
            animation.UpdateAnimationState();

            bool uiTyping = _uiManager != null && _uiManager.IsChatInputActive;

            // Обрабатываем ввод только если курсор не заблокирован или открыт чат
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
            if (_prefabsCollection == null || _prefabsCollection.CubePrefab == null)
                return;

            Vector3 spawnPos = transform.position + transform.forward * 2f + Vector3.up * 0.5f;
            Quaternion spawnRot = Quaternion.identity;
            var go = Instantiate(_prefabsCollection.CubePrefab, spawnPos, spawnRot);

            if (!go.TryGetComponent<Rigidbody>(out var rb))
            {
                rb = go.AddComponent<Rigidbody>();
            }

            rb.useGravity = true;
            rb.isKinematic = false;
            rb.velocity = Vector3.zero;

            NetworkServer.Spawn(go);
        }
    }
}