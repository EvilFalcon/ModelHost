using Data.Constants;
using Mirror;
using UnityEngine;

namespace Entities.Player.Components
{
    public class PlayerData : NetworkBehaviour
    {
        [SyncVar(hook = nameof(OnPlayerNameChanged))]
        private string playerName;
    
        [SyncVar(hook = nameof(OnHealthChanged))]
        private int currentHealth;
    
        [SyncVar(hook = nameof(OnScoreChanged))]
        private int score;
    
        private int maxHealth;
        private bool isInitialized;
        
        public int Health => currentHealth;
        public int Score => score;
        public bool IsAlive => currentHealth > 0;
    
        public event System.Action<string> OnNameChangedEvent;
        public event System.Action<int> OnHealthChangedEvent;
        public event System.Action<int> OnScoreChangedEvent;
    
        public void Initialize( string name = "Player", int health = 100)
        {
            maxHealth = health;
            currentHealth = maxHealth;
            score = 0;
            isInitialized = true;
        }
    
        [Server]
        public void SetPlayerName(string newName)
        {
            if (string.IsNullOrEmpty(newName) || newName.Length > NetworkConstants.MAX_USERNAME_LENGTH)
                return;
            
            playerName = newName;
        }

        public string GetPlayerName()
        {
            return playerName;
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
    
        public override void OnStartLocalPlayer()
        {
            if (isInitialized)
            {
                Debug.Log($"Local player started: {playerName}");
            }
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