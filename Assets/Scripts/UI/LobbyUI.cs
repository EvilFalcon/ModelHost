using Network.Interfaces;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class LobbyUI : MonoBehaviour
    {
        //TODO: More seems like a god-class, there is so much ways to refactor this, and this impl allowed ONLY for prototype
        //TODO: Only prototyping in real-world needed VC-system   
        
        [Header("UI Elements")]
        [SerializeField] private Button _hostButton;
        [SerializeField] private Button _clientButton;
        [SerializeField] private Button _quitButton;
        [SerializeField] private TMP_InputField _nicknameInput;

        public System.Action OnHostButtonClick;
        public System.Action OnClientButtonClick;

        private IMessageBroker _messageBroker;
        private int _currentPlayers;
        private int _maxPlayers = 4;

        public void Initialize(IMessageBroker messageBroker)
        {
            _messageBroker = messageBroker;

            SetupUI();
        }

        private void SetupUI()
        {
            _hostButton.onClick.AddListener(() => OnHostButtonClick?.Invoke());
            _clientButton.onClick.AddListener(() => OnClientButtonClick?.Invoke());
            _quitButton.onClick.AddListener(QuitGame);

            if (_nicknameInput != null)
            {
                _nicknameInput.text = PlayerPrefs.GetString("PlayerNick", string.Empty);
                _nicknameInput.onEndEdit.AddListener(SaveNickname);
            }

            if (_hostButton != null)
                _hostButton.onClick.AddListener(() => Debug.Log("Host game started"));
            if (_clientButton != null)
                _clientButton.onClick.AddListener(() => Debug.Log("Client mode selected"));
        }

        private void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
        }

        private void OnDestroy()
        {
            _hostButton.onClick.RemoveAllListeners();
            _clientButton.onClick.RemoveAllListeners();
            _quitButton.onClick.RemoveAllListeners();
            _nicknameInput.onEndEdit.RemoveAllListeners();
        }

        private void SaveNickname(string value)
        {
            var nameToStore = string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();
            PlayerPrefs.SetString("PlayerNick", nameToStore);
            PlayerPrefs.Save();
        }
    }
}