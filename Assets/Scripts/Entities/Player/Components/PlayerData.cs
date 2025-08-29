using Data.Constants;
using Mirror;
using UnityEngine;

namespace Entities.Player.Components
{
    public class PlayerData : NetworkBehaviour
    {
        [SyncVar(hook = nameof(OnPlayerNameChanged))]
        private string _playerName;
        private bool isInitialized;
    
        public event System.Action<string> OnNameChangedEvent;
        public event System.Action<int> OnHealthChangedEvent;
        public event System.Action<int> OnScoreChangedEvent;
    
        [Server]
        public void SetPlayerName(string newName)
        {
            if (string.IsNullOrEmpty(newName) || newName.Length > NetworkConstants.MAX_USERNAME_LENGTH)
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
    
        private void OnHealthChanged(int oldHealth, int newHealth)
        {
            OnHealthChangedEvent?.Invoke(newHealth);
            Debug.Log($"Health changed: {oldHealth} -> {newHealth}");
        }
    
        private void OnScoreChanged(int oldScore, int newScore)
        {
            OnScoreChangedEvent?.Invoke(newScore);
            Debug.Log($"Score changed: {oldScore} -> {newScore}");
        }
    
        private void OnDestroy()
        {
            // Cleanup events
            OnNameChangedEvent = null;
            OnHealthChangedEvent = null;
            OnScoreChangedEvent = null;
        }
    }
}