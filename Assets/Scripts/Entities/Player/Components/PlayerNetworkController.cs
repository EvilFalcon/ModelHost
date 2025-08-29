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
        [Header("Dependencies")]
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private PlayerAnimation animation;
        [SerializeField] private PlayerChat _chat;
        [SerializeField] private PlayerData _data;
        [SerializeField] private PlayerCameraController _cameraController;

        private string _playerName;
        private UIManager _uiManager;
        private IPrefabsCollection _prefabsCollection;

        [Inject]
        private void Construct(UIManager uiManager, IPrefabsCollection prefabsCollection, IMessageBroker messageBroker)
        {
            _uiManager = uiManager;
            _prefabsCollection = prefabsCollection;
        }

        public override void OnStartLocalPlayer()
        {
            string savedName = PlayerPrefs.GetString("PlayerNick", string.Empty);

            if (string.IsNullOrWhiteSpace(savedName))
            {
                savedName = $"Player_{Random.Range(1000, 9999)}";
                PlayerPrefs.SetString("PlayerNick", savedName);
                PlayerPrefs.Save();
            }

            _playerName = savedName;
            CmdSetNickname(savedName);

            SetupMinecraftStyleCamera();
        }

        private void SetupMinecraftStyleCamera()
        {
            if (_cameraController == null)
            {
                _cameraController = GetComponent<PlayerCameraController>();
            }

            if (movement == null || _cameraController == null)
                return;

            var cameraTransform = _cameraController.CameraTransform;

            if (cameraTransform == null)
                return;

            var field = typeof(PlayerMovement).GetField("_cameraTransform",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            if (field != null)
            {
                field.SetValue(movement, cameraTransform);
            }
        }

        [Command]
        public void CmdSendChatMessage(string message)
        {
            string senderName = _data != null ? _data.GetPlayerName() : _playerName;
            if (string.IsNullOrWhiteSpace(senderName)) senderName = "Player";

            string formatted = $"{senderName}: {message}";
            Debug.Log($"[Server] Broadcast: {formatted}");
            RpcReceiveChatMessage(formatted);
        }

        [ClientRpc]
        public void RpcReceiveChatMessage(string formattedMessage)
        {
            Debug.Log($"[Client RpcReceiveChatMessage] Received: {formattedMessage}");
            _chat.HandleIncomingMessage(formattedMessage);
        }

        [Command]
        private void CmdSetNickname(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return;

            _data.SetPlayerName(name);
        }

        private void Update()
        {
            if (!isLocalPlayer) return;

            movement.HandleMovementInput();
            animation.UpdateAnimationState();

            bool uiTyping = _uiManager != null && _uiManager.IsChatInputActive;
            
            if (!uiTyping && Input.GetKeyDown(KeyCode.Space))
            {
                string payload = $"Привет от {_playerName}";

                if (_chat == null || _chat.ValidateMessage(payload))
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