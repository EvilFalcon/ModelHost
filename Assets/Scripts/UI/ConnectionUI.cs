using System;
using Network.Events;
using Network.Interfaces;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class ConnectionUI : MonoBehaviour
{
    //TODO: More seems like a god-class, there is so much ways to refactor this, and this impl allowed ONLY for prototype
    //TODO: Only prototyping in real-world needed VC-system
    [Header("UI Elements")]
    [SerializeField] private TMP_InputField _addressInput;
    [SerializeField] private TMP_InputField _portInput;
    [SerializeField] private Button _connectButton;
    [SerializeField] private Button _backButton;

    public event Action<string> OnConnectButtonClick;
    public event Action OnBackButtonClick;

    private IMessageBroker _messageBroker;
    private INetworkConfig _networkConfig;

    [Inject]
    public void Construct(IMessageBroker messageBroker, INetworkConfig networkConfig)
    {
        _messageBroker = messageBroker;
        _networkConfig = networkConfig;
        SetupUI();
        LoadSavedSettings();
        RegisterEventHandlers();
    }

    private void SetupUI()
    {
        _connectButton.onClick.AddListener(OnConnectClick);
        _backButton.onClick.AddListener(() => OnBackButtonClick?.Invoke());

        _addressInput.onValueChanged.AddListener(OnAddressChanged);
        _portInput.onValueChanged.AddListener(OnPortChanged);

        _addressInput.onSubmit.AddListener(_ => OnConnectClick());
        _portInput.onSubmit.AddListener(_ => OnConnectClick());

        // Set default values
        _portInput.text = _networkConfig.ServerPort.ToString();
    }

    private void LoadSavedSettings()
    {
        _addressInput.text = PlayerPrefs.GetString("LastServerAddress", _networkConfig.ServerAddress);
        _portInput.text = PlayerPrefs.GetString("LastServerPort", _networkConfig.ServerPort.ToString());
    }

    private void SaveSettings()
    {
        PlayerPrefs.SetString("LastServerAddress", _addressInput.text);
        PlayerPrefs.SetString("LastServerPort", _portInput.text);
        PlayerPrefs.Save();
    }

    private void RegisterEventHandlers()
    {
        _messageBroker.Subscribe<NetworkErrorEvent>(OnNetworkError);
    }

    private void OnConnectClick()
    {
        if (ValidateInput())
        {
            SaveSettings();
            string fullAddress = $"{_addressInput.text}:{_portInput.text}";
            OnConnectButtonClick?.Invoke(fullAddress);
        }
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrEmpty(_addressInput.text))
        {
            return false;
        }

        if (!int.TryParse(_portInput.text, out int port) || port <= 0 || port > 65535)
        {
            return false;
        }

        return true;
    }

    private void OnAddressChanged(string value)
    {
        _connectButton.interactable = !string.IsNullOrEmpty(value);
    }

    private void OnPortChanged(string value)
    {
        _connectButton.interactable = int.TryParse(value, out int port) && port > 0;
    }

    private void OnNetworkError(NetworkErrorEvent e)
    {
        _connectButton.interactable = true;
    }

    

    private void OnDestroy()
    {
        if (_messageBroker != null)
        {
            _messageBroker.Unsubscribe<NetworkErrorEvent>(OnNetworkError);
        }
        
        _addressInput.onValueChanged.RemoveAllListeners();
        _portInput.onValueChanged.RemoveAllListeners();
        _connectButton.onClick.RemoveAllListeners();
        _backButton.onClick.RemoveAllListeners();
    }
}