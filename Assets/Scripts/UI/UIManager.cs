using Network.Events;
using Network.Interfaces;
using UnityEngine;
using Zenject;

namespace UI
{
    public class UIManager : MonoBehaviour
    {
        [Header("UI References")] [SerializeField]
        private LobbyUI lobbyUI;

        [SerializeField] private ConnectionUI connectionUI;
        [SerializeField] private ChatUI chatUI;

        private IMessageBroker _messageBroker;
        private INetworkManager _networkManager;
        public bool IsChatInputActive => chatUI != null && chatUI.IsChatInputActive;

        [Inject]
        private void Construct(IMessageBroker messageBroker, INetworkManager networkManager)
        {
            _networkManager = networkManager;
            _messageBroker = messageBroker;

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
            _networkManager.StartHost();
        }

        private void StartClient(string address)
        {
            HideAllUI();
            _networkManager.StartClient(address);
        }

        private void ShowLobbyUI()
        {
            HideAllUI();
            lobbyUI.gameObject.SetActive(true);
        }

        private void ShowConnectionUI()
        {
            HideAllUI();
            connectionUI.gameObject.SetActive(true);
        }

        private void ShowGameUI()
        {
            HideAllUI();
            chatUI.gameObject.SetActive(true);
        }

        private void HideAllUI()
        {
            lobbyUI.gameObject.SetActive(false);
            connectionUI.gameObject.SetActive(false);
            chatUI.gameObject.SetActive(false);
        }

        // Event Handlers
        private void OnNetworkStatus(NetworkStatusEvent e)
        {
            if (e.IsConnected)
            {
                ShowGameUI();
            }
        }

        private void OnNetworkError(NetworkErrorEvent e)
        {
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