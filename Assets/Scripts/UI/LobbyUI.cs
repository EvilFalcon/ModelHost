using Network.Events;
using Network.Interfaces;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LobbyUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;
    [SerializeField] private Button quitButton;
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
    }

    private void SetupUI()
    {
        if (hostButton != null)
            hostButton.onClick.AddListener(() => OnHostButtonClick?.Invoke());
        if (clientButton != null)
            clientButton.onClick.AddListener(() => OnClientButtonClick?.Invoke());
        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);
        
        // Загрузка и сохранение ника (если поле присвоено в инспекторе)
        if (nicknameInput != null)
        {
            nicknameInput.text = PlayerPrefs.GetString("PlayerNick", string.Empty);
            nicknameInput.onEndEdit.AddListener(SaveNickname);
        }

        // Add keyboard navigation
        if (hostButton != null)
            hostButton.onClick.AddListener(() => Debug.Log("Host game started"));
        if (clientButton != null)
            clientButton.onClick.AddListener(() => Debug.Log("Client mode selected"));
    }

    private void RegisterEventHandlers()
    {
        if (_messageBroker == null)
        {
            Debug.LogError("LobbyUI: _messageBroker is null in RegisterEventHandlers");
            return;
        }
        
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
        if (hostButton != null)
            hostButton.interactable = interactable && _currentPlayers < _maxPlayers;
        if (clientButton != null)
            clientButton.interactable = interactable && _currentPlayers < _maxPlayers;
        if (quitButton != null)
            quitButton.interactable = interactable;
    }

    private void OnDestroy()
    {
        // Cleanup button events
        if (hostButton != null)
            hostButton.onClick.RemoveAllListeners();
        if (clientButton != null)
            clientButton.onClick.RemoveAllListeners();
        if (quitButton != null)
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