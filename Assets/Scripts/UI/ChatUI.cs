using Network.Events;
using Network.Interfaces;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Zenject;

public class ChatUI : MonoBehaviour
{
    //TODO: More seems like a god-class, there is so much ways to refactor this, and this impl allowed ONLY for prototype
    //TODO: Only prototyping in real-world needed VC-system
    
    [Header("Chat UI Elements")]
    [SerializeField] private TMP_Text chatDisplay;
    [SerializeField] private TMP_InputField chatInput;
    [SerializeField] private ScrollRect chatScrollRect;
    [SerializeField] private GameObject chatPanel;
    [SerializeField] private int maxMessages = 5;
    [SerializeField] private int maxMessageLength = 128;
    [Header("Colors")]
    [SerializeField] private Color systemMessageColor = Color.yellow;
    [SerializeField] private Color playerMessageColor = Color.white;
    [SerializeField] private Color errorMessageColor = Color.red;

    private IMessageBroker _messageBroker;
    [Inject] private INetworkManager _networkManager;
    private bool _isChatInputActive = false;
    private RectTransform _contentRect;

    public bool IsChatInputActive => _isChatInputActive;

    public void Initialize(IMessageBroker messageBroker)
    {
        _messageBroker = messageBroker;
        
        SetupChatUI();
        RegisterEventHandlers();
        
        AddSystemMessage("Chat system initialized");
    }

    private void SetupChatUI()
    {
        if (chatPanel == null)
            chatPanel = gameObject;

        chatInput.gameObject.SetActive(false);
        chatInput.characterLimit = maxMessageLength;
        
        chatInput.onSubmit.AddListener(OnChatSubmit);
        chatInput.onEndEdit.AddListener(OnChatEndEdit);
        
        chatDisplay.text = "";
    }
    
    private void RegisterEventHandlers()
    {
        _messageBroker.Subscribe<ChatMessageReceivedEvent>(OnChatMessageReceived);
        _messageBroker.Subscribe<ChatMessageSentEvent>(OnChatMessageSent);
        _messageBroker.Subscribe<ChatErrorEvent>(OnChatError);
        _messageBroker.Subscribe<PlayerConnectedEvent>(OnPlayerConnected);
        _messageBroker.Subscribe<PlayerDisconnectedEvent>(OnPlayerDisconnected);
    }

    private void OnChatMessageSent(ChatMessageSentEvent e)
    {
        AddMessage(e.Message);
    }

    public void AddMessage(string message, Color? color = null)
    {
        if (string.IsNullOrEmpty(message)) return;

        Color messageColor = color ?? playerMessageColor;
        string coloredMessage = $"<color=#{ColorUtility.ToHtmlStringRGB(messageColor)}>{message}</color>";
        
        chatDisplay.text += $"\n{coloredMessage}";
        var lines = chatDisplay.text.Split('\n');
        
        if (lines.Length > maxMessages)
        {
            chatDisplay.text = string.Join("\n", lines[^maxMessages..]);
        }
        
        ScrollToBottom();
    }

    public void AddSystemMessage(string message)
    {
        AddMessage($"System: {message}", systemMessageColor);
    }

    public void AddErrorMessage(string message, int eErrorCode)
    {
        AddMessage($"Error: {message} ({eErrorCode})", errorMessageColor);
    }

    public void ToggleChatInput(bool? forceState = null)
    {
        _isChatInputActive = forceState ?? !_isChatInputActive;
        
        chatInput.gameObject.SetActive(_isChatInputActive);
        
        if (_isChatInputActive)
        {
            chatInput.ActivateInputField();
            chatInput.text = "";
        }
        else
        {
            chatInput.DeactivateInputField();
        }
    }

    private void OnChatSubmit(string message)
    {
        if (string.IsNullOrEmpty(message)) return;
        
        _networkManager?.SendChatMessage(message);
        
        chatInput.text = "";
        ToggleChatInput(false);
    }

    private void OnChatEndEdit(string message)
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleChatInput(false);
        }
    }

    private void ScrollToBottom()
    {
        if (chatScrollRect == null)
            return;

        Canvas.ForceUpdateCanvases();
        
        if (_contentRect != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(_contentRect);
        }
        
        chatScrollRect.verticalNormalizedPosition = 0f;
    }
    
    private void OnChatMessageReceived(ChatMessageReceivedEvent e)
    {
        AddMessage(e.FormattedMessage);
    }
    
    private void OnChatError(ChatErrorEvent e)
    {
        AddErrorMessage(e.ErrorMessage, e.ErrorCode);
    }

    private void OnPlayerConnected(PlayerConnectedEvent e)
    {
        AddSystemMessage($"{e.PlayerName} joined the game");
    }

    private void OnPlayerDisconnected(PlayerDisconnectedEvent e)
    {
        AddSystemMessage($"Player {e.ConnectionId} left the game");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T) && !_isChatInputActive)
        {
            ToggleChatInput(true);
        }
    }

    private void OnDestroy()
    {
        if (_messageBroker != null)
        {
            _messageBroker.Unsubscribe<ChatMessageReceivedEvent>(OnChatMessageReceived);
            _messageBroker.Unsubscribe<ChatMessageSentEvent>(OnChatMessageSent);
            _messageBroker.Unsubscribe<ChatErrorEvent>(OnChatError);
            _messageBroker.Unsubscribe<PlayerConnectedEvent>(OnPlayerConnected);
            _messageBroker.Unsubscribe<PlayerDisconnectedEvent>(OnPlayerDisconnected);
        }
        
        chatInput.onSubmit.RemoveAllListeners();
        chatInput.onEndEdit.RemoveAllListeners();
    }
}