using System;
using Mirror;
using UnityEngine;
using Zenject;

namespace Entities.Player.Components
{
    public class PlayerData : NetworkBehaviour
    {
        [SyncVar(hook = nameof(OnPlayerNameChanged))]
        private string _playerName;

        private bool isInitialized;
        private INetworkConfig _networkConfig;
        public event Action<string> OnNameChangedEvent;

        [Inject]
        private void Construct(INetworkConfig networkConfig)
        {
            _networkConfig = networkConfig;
        }

        [Server]
        public void SetPlayerName(string newName)
        {
            if (string.IsNullOrEmpty(newName) || newName.Length > _networkConfig.MaxPlayerNameLength)
                return;

            _playerName = newName;
        }

        public string GetPlayerName()
        {
            return _playerName;
        }

        private void OnPlayerNameChanged(string oldName, string newName)
        {
            OnNameChangedEvent?.Invoke(newName);
            Debug.Log($"Player name changed: {oldName} -> {newName}");
        }

        private void OnDestroy()
        {
            OnNameChangedEvent = null;
        }
    }
}