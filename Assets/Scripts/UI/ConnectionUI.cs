using Data.Constants;
using Network.Events;
using Network.Interfaces;
using Network.Services;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ConnectionUI : MonoBehaviour
{
    [Header("UI Elements")] 
    [SerializeField] private TMP_InputField addressInput;
    [SerializeField] private TMP_InputField portInput;
    [SerializeField] private Button connectButton;
    [SerializeField] private Button backButton;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private GameObject connectionErrorPanel;

    public System.Action<string> OnConnectButtonClick;
    public System.Action OnBackButtonClick;

    private IMessageBroker _messageBroker;

    public void Initialize(IMessageBroker messageBroker)
    {
        _messageBroker = messageBroker;

        SetupUI();
        LoadSavedSettings();
        RegisterEventHandlers();

        UpdateStatus("Enter server details");
    }

    private void SetupUI()
    {
        connectButton.onClick.AddListener(OnConnectClick);
        backButton.onClick.AddListener(() => OnBackButtonClick?.Invoke());

        addressInput.onValueChanged.AddListener(OnAddressChanged);
        portInput.onValueChanged.AddListener(OnPortChanged);

        addressInput.onSubmit.AddListener(_ => OnConnectClick());
        portInput.onSubmit.AddListener(_ => OnConnectClick());

        // Set default values
        portInput.text = NetworkConstants.DEFAULT_PORT.ToString();
    }

    private void LoadSavedSettings()
    {
        addressInput.text = PlayerPrefs.GetString("LastServerAddress", NetworkConstants.DEFAULT_ADDRESS);
        portInput.text = PlayerPrefs.GetString("LastServerPort", NetworkConstants.DEFAULT_PORT.ToString());
    }

    private void SaveSettings()
    {
        PlayerPrefs.SetString("LastServerAddress", addressInput.text);
        PlayerPrefs.SetString("LastServerPort", portInput.text);
        PlayerPrefs.Save();
    }

    private void RegisterEventHandlers()
    {
        _messageBroker.Subscribe<NetworkErrorEvent>(OnNetworkError);
        _messageBroker.Subscribe<NetworkStatusEvent>(OnNetworkStatus);
    }

    private void OnConnectClick()
    {
        if (ValidateInput())
        {
            SaveSettings();
            string fullAddress = $"{addressInput.text}:{portInput.text}";
            OnConnectButtonClick?.Invoke(fullAddress);
        }
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrEmpty(addressInput.text))
        {
            ShowError("Please enter server address");
            return false;
        }

        if (!int.TryParse(portInput.text, out int port) || port <= 0 || port > 65535)
        {
            ShowError("Invalid port number");
            return false;
        }

        return true;
    }

    private void OnAddressChanged(string value)
    {
        connectButton.interactable = !string.IsNullOrEmpty(value);
    }

    private void OnPortChanged(string value)
    {
        connectButton.interactable = int.TryParse(value, out int port) && port > 0;
    }

    private void OnNetworkError(NetworkErrorEvent e)
    {
        ShowError(e.ErrorMessage);
        connectionErrorPanel.SetActive(true);
        connectButton.interactable = true;
    }

    private void OnNetworkStatus(NetworkStatusEvent e)
    {
        UpdateStatus(e.StatusMessage);

        if (e.IsConnected)
        {
            connectButton.interactable = false;
        }
    }

    public void UpdateStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }

    public void ShowError(string errorMessage)
    {
        UpdateStatus($"Error: {errorMessage}");
        connectionErrorPanel.SetActive(true);

        // Auto-hide error after 3 seconds
        CancelInvoke(nameof(HideError));
        Invoke(nameof(HideError), 3f);
    }

    private void HideError()
    {
        connectionErrorPanel.SetActive(false);
    }

    public void SetInteractable(bool interactable)
    {
        addressInput.interactable = interactable;
        portInput.interactable = interactable;
        connectButton.interactable = interactable && ValidateInput();
        backButton.interactable = interactable;
    }

    private void OnDestroy()
    {
        if (_messageBroker != null)
        {
            _messageBroker.Unsubscribe<NetworkErrorEvent>(OnNetworkError);
            _messageBroker.Unsubscribe<NetworkStatusEvent>(OnNetworkStatus);
        }

        // Cleanup UI events
        addressInput.onValueChanged.RemoveAllListeners();
        portInput.onValueChanged.RemoveAllListeners();
        connectButton.onClick.RemoveAllListeners();
        backButton.onClick.RemoveAllListeners();
    }
}