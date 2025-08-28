using Network.Events;
using Network.Interfaces;
using Network.Services;
using TMPro;
using UnityEngine;

namespace UI
{
    public class UIManager : MonoBehaviour
    {
        [Header("UI References")] [SerializeField]
        private LobbyUI lobbyUI;

        [SerializeField] private ConnectionUI connectionUI;
        [SerializeField] private ChatUI chatUI;
        [SerializeField] private GameObject loadingScreen;
        [SerializeField] private TMP_Text statusText;

        private IMessageBroker _messageBroker;
        private INetworkManager _networkManager;
        public bool IsChatInputActive => chatUI != null && chatUI.IsChatInputActive;

        public void Initialize(IMessageBroker messageBroker)
        {
            _messageBroker = messageBroker;
            _networkManager = ServiceLocator.Get<INetworkManager>();

            InitializeUIComponents();
            RegisterEventHandlers();
            ShowLobbyUI();

            Debug.Log("UI Manager initialized");
        }

        private void InitializeUIComponents()
        {
            lobbyUI.Initialize(_messageBroker);
            connectionUI.Initialize(_messageBroker);
            chatUI.Initialize(_messageBroker);

            lobbyUI.OnHostButtonClick += StartHost;
            lobbyUI.OnClientButtonClick += ShowConnectionUI;
            connectionUI.OnConnectButtonClick += StartClient;
            connectionUI.OnBackButtonClick += ShowLobbyUI;
        }

        private void RegisterEventHandlers()
        {
            _messageBroker.Subscribe<NetworkStatusEvent>(OnNetworkStatus);
            _messageBroker.Subscribe<NetworkErrorEvent>(OnNetworkError);
            _messageBroker.Subscribe<PlayerConnectedEvent>(OnPlayerConnected);
        }

        private void StartHost()
        {
            HideAllUI();
            ShowLoadingScreen("Starting host...");
            _networkManager.StartHost();
        }

        private void StartClient(string address)
        {
            HideAllUI();
            ShowLoadingScreen($"Connecting to {address}...");
            _networkManager.StartClient(address);
        }

        private void ShowLobbyUI()
        {
            HideAllUI();
            lobbyUI.gameObject.SetActive(true);
            UpdateStatus("Ready to play");
        }

        private void ShowConnectionUI()
        {
            HideAllUI();
            connectionUI.gameObject.SetActive(true);
            UpdateStatus("Enter server address");
        }

        private void ShowGameUI()
        {
            HideAllUI();
            chatUI.gameObject.SetActive(true);
            UpdateStatus("Connected to game");
        }

        private void ShowLoadingScreen(string message)
        {
            // loadingScreen.SetActive(true);
            UpdateStatus(message);
        }

        private void HideAllUI()
        {
            lobbyUI.gameObject.SetActive(false);
            connectionUI.gameObject.SetActive(false);
            chatUI.gameObject.SetActive(false);
            // loadingScreen.SetActive(false);
        }

        private void UpdateStatus(string message)
        {
            if (statusText != null)
                statusText.text = message;
        }

        // Event Handlers
        private void OnNetworkStatus(NetworkStatusEvent e)
        {
            UpdateStatus(e.StatusMessage);

            if (e.IsConnected)
            {
                ShowGameUI();
            }
        }

        private void OnNetworkError(NetworkErrorEvent e)
        {
            UpdateStatus($"Error: {e.ErrorMessage}");
            ShowLobbyUI();
        }

        private void OnPlayerConnected(PlayerConnectedEvent e)
        {
            chatUI.AddSystemMessage($"Player {e.PlayerName} connected");
        }

        // Chat messages обрабатывает сам ChatUI через подписку на IMessageBroker

        private void Update()
        {
            // Handle UI input
            if (Input.GetKeyDown(KeyCode.Return) && chatUI.gameObject.activeInHierarchy)
            {
                chatUI.ToggleChatInput();
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (chatUI.IsChatInputActive)
                {
                    chatUI.ToggleChatInput(false);
                }
                else
                {
                    // Show pause menu or disconnect
                    _networkManager.Shutdown();
                    ShowLobbyUI();
                }
            }
        }

        private void OnDestroy()
        {
            if (_messageBroker != null)
            {
                _messageBroker.Unsubscribe<NetworkStatusEvent>(OnNetworkStatus);
                _messageBroker.Unsubscribe<NetworkErrorEvent>(OnNetworkError);
                _messageBroker.Unsubscribe<PlayerConnectedEvent>(OnPlayerConnected);
            }

            // Cleanup events
            if (lobbyUI != null)
            {
                lobbyUI.OnHostButtonClick -= StartHost;
                lobbyUI.OnClientButtonClick -= ShowConnectionUI;
            }

            if (connectionUI != null)
            {
                connectionUI.OnConnectButtonClick -= StartClient;
                connectionUI.OnBackButtonClick -= ShowLobbyUI;
            }
        }
    }
}