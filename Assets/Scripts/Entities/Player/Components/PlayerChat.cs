using Mirror;
using Network.Events;
using Network.Interfaces;
using UnityEngine;

namespace Entities.Player.Components
{
    public class PlayerChat : NetworkBehaviour
    {
        [Header("Chat Settings")] [SerializeField]
        private int _maxMessageLength = 100;
        
        
        [SerializeField] private float _messageCooldown = 0.5f;

        private string _playerName;
        private float _lastMessageTime;
        private IMessageBroker _messageBroker;
        
        public void Constructor(IMessageBroker messageBroker)
        {
            _messageBroker = messageBroker;
        }

        public override void OnStartClient()
        {

            if (string.IsNullOrWhiteSpace(_playerName))
            {
                if (TryGetComponent<Entities.Player.Components.PlayerData>(out var data))
                {
                    _playerName = data.GetPlayerName();
                }
            }

            _lastMessageTime = -_messageCooldown;
            
        }

        public bool ValidateMessage(string message)
        {

            if (string.IsNullOrEmpty(message))
            {
                _messageBroker?.Publish(new ChatErrorEvent("Message cannot be empty", 3001));
                return false;
            }

            if (message.Length > _maxMessageLength)
            {
                _messageBroker?.Publish(new ChatErrorEvent($"Message too long (max {_maxMessageLength} chars)", 3002));
                return false;
            }

            if (Time.time - _lastMessageTime < _messageCooldown)
            {
                _messageBroker?.Publish(new ChatErrorEvent("Message cooldown active", 3003));
                return false;
            }

            return true;
        }

        public void HandleOutgoingMessage(string message)
        {
            if (!ValidateMessage(message)) return;

            _lastMessageTime = Time.time;
            string formattedMessage = $"{_playerName}: {message}";

            CmdBroadcastMessage(formattedMessage);
            // Убираем отправку ChatMessageSentEvent чтобы избежать дублирования
             //_messageBroker?.Publish(new ChatMessageSentEvent(formattedMessage));
        }

        public void HandleIncomingMessage(string formattedMessage)
        {
            _messageBroker?.Publish(new ChatMessageReceivedEvent(formattedMessage));
        }

        [Command]
        private void CmdBroadcastMessage(string formattedMessage)
        {
            if (isServer)
            {
                RpcReceiveMessage(formattedMessage);
                _messageBroker?.Publish(new ChatMessageBroadcastEvent(formattedMessage));
            }
        }

        [ClientRpc]
        private void RpcReceiveMessage(string formattedMessage)
        {
            Debug.Log(" RpcReceiveMessage " + formattedMessage);
            HandleIncomingMessage(formattedMessage);
        }
    }
}