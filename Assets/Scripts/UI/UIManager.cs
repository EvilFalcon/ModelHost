using Network.Events;
using Network.Interfaces;
using UnityEngine;
using Zenject;

namespace UI
{
    public class UIManager : MonoBehaviour
    {//TODO: More seems like a god-class, there is so much ways to refactor this, and this impl allowed ONLY for prototype
         //TODO: Only prototyping in real-world needed VC-system
        [Header("UI References")]
        [SerializeField] private LobbyUI _lobbyUI;
        [SerializeField] private ConnectionUI _connectionUI;
        [SerializeField] private ChatUI _chatUI;
        [SerializeField] private Camera _cameraUI;

        private IMessageBroker _messageBroker;
        private INetworkManager _networkManager;
        public bool IsChatInputActive => _chatUI != null && _chatUI.IsChatInputActive;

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
            _lobbyUI.Initialize(_messageBroker);
            _chatUI.Initialize(_messageBroker);
            _cameraUI.gameObject.SetActive(true);

            _lobbyUI.OnHostButtonClick += StartHost;
            _lobbyUI.OnClientButtonClick += ShowConnectionUI;
            _connectionUI.OnConnectButtonClick += StartClient;
            _connectionUI.OnBackButtonClick += ShowLobbyUI;
        }

        private void RegisterEventHandlers()
        {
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
            _cameraUI.gameObject.SetActive(true);
            _lobbyUI.gameObject.SetActive(true);
        }

        private void ShowConnectionUI()
        {
            HideAllUI();
            _cameraUI.gameObject.SetActive(true);
            _connectionUI.gameObject.SetActive(true);
        }

        private void ShowGameUI()
        {
            HideAllUI();
            _chatUI.gameObject.SetActive(true);
        }

        private void HideAllUI()
        {
            _cameraUI.gameObject.SetActive(false);
            _lobbyUI.gameObject.SetActive(false);
            _connectionUI.gameObject.SetActive(false);
            _chatUI.gameObject.SetActive(false);
        }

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
            _chatUI.AddSystemMessage($"Player {e.PlayerName} connected");
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Return) && _chatUI.gameObject.activeInHierarchy)
            {
                _chatUI.ToggleChatInput(false);
            }

            if (!Input.GetKeyDown(KeyCode.Escape))
                return;

            if (_chatUI.IsChatInputActive)
            {
                _chatUI.ToggleChatInput(false);
            }
            else
            {
                _networkManager.Shutdown();
                ShowLobbyUI();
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

            if (_lobbyUI != null)
            {
                _lobbyUI.OnHostButtonClick -= StartHost;
                _lobbyUI.OnClientButtonClick -= ShowConnectionUI;
            }

            if (_connectionUI == null)
                return;

            _connectionUI.OnConnectButtonClick -= StartClient;
            _connectionUI.OnBackButtonClick -= ShowLobbyUI;
        }
    }
}