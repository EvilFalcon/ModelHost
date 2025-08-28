using Network.Events;
using Network.Services;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LobbyUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private TMP_Text playerCountText;
    [SerializeField] private TMP_InputField nicknameInput;

    public System.Action OnHostButtonClick;
    public System.Action OnClientButtonClick;

    private IMessageBroker _messageBroker;
    private int _currentPlayers;
    private int _maxPlayers = 4;

    public void Initialize(IMessageBroker messageBroker)
    {
        _messageBroker = messageBroker;
        
        SetupUI();
        RegisterEventHandlers();
        
        UpdatePlayerCount(0, _maxPlayers);
    }

    private void SetupUI()
    {
        hostButton.onClick.AddListener(() => OnHostButtonClick?.Invoke());
        clientButton.onClick.AddListener(() => OnClientButtonClick?.Invoke());
        quitButton.onClick.AddListener(QuitGame);
        
        // Загрузка и сохранение ника (если поле присвоено в инспекторе)
        if (nicknameInput != null)
        {
            nicknameInput.text = PlayerPrefs.GetString("PlayerNick", string.Empty);
            nicknameInput.onEndEdit.AddListener(SaveNickname);
        }

        // Add keyboard navigation
        hostButton.onClick.AddListener(() => Debug.Log("Host game started"));
        clientButton.onClick.AddListener(() => Debug.Log("Client mode selected"));
    }

    private void RegisterEventHandlers()
    {
        _messageBroker.Subscribe<PlayerConnectedEvent>(OnPlayerConnected);
        _messageBroker.Subscribe<PlayerDisconnectedEvent>(OnPlayerDisconnected);
    }

    public void UpdatePlayerCount(int current, int max)
    {
        _currentPlayers = current;
        _maxPlayers = max;
        playerCountText.text = $"Players: {current}/{max}";
        
        // Update button interactivity
        hostButton.interactable = current < max;
        clientButton.interactable = current < max;
    }

    private void OnPlayerConnected(PlayerConnectedEvent e)
    {
        _currentPlayers++;
        UpdatePlayerCount(_currentPlayers, _maxPlayers);
    }

    private void OnPlayerDisconnected(PlayerDisconnectedEvent e)
    {
        _currentPlayers = Mathf.Max(0, _currentPlayers - 1);
        UpdatePlayerCount(_currentPlayers, _maxPlayers);
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void SetInteractable(bool interactable)
    {
        hostButton.interactable = interactable && _currentPlayers < _maxPlayers;
        clientButton.interactable = interactable && _currentPlayers < _maxPlayers;
        quitButton.interactable = interactable;
    }

    private void OnDestroy()
    {
        if (_messageBroker != null)
        {
            _messageBroker.Unsubscribe<PlayerConnectedEvent>(OnPlayerConnected);
            _messageBroker.Unsubscribe<PlayerDisconnectedEvent>(OnPlayerDisconnected);
        }
        
        // Cleanup button events
        hostButton.onClick.RemoveAllListeners();
        clientButton.onClick.RemoveAllListeners();
        quitButton.onClick.RemoveAllListeners();
        if (nicknameInput != null)
        {
            nicknameInput.onEndEdit.RemoveAllListeners();
        }
    }

    private void SaveNickname(string value)
    {
        var nameToStore = string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();
        PlayerPrefs.SetString("PlayerNick", nameToStore);
        PlayerPrefs.Save();
    }
}