using Network.Events;
using Network.Interfaces;
using Network.Services;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChatUI : MonoBehaviour
{
    [Header("Chat UI Elements")]
    [SerializeField] private TMP_Text chatDisplay;
    [SerializeField] private TMP_InputField chatInput;
    [SerializeField] private ScrollRect chatScrollRect;
    [SerializeField] private GameObject chatPanel;
    [SerializeField] private int maxMessages = 20;
    [SerializeField] private int maxMessageLength = 128;

    [Header("Colors")]
    [SerializeField] private Color systemMessageColor = Color.yellow;
    [SerializeField] private Color playerMessageColor = Color.white;
    [SerializeField] private Color errorMessageColor = Color.red;

    private IMessageBroker _messageBroker;
    private bool _isChatInputActive = false;
    private RectTransform _contentRect;

    public bool IsChatInputActive => _isChatInputActive;

    public void Initialize(IMessageBroker messageBroker)
    {
        _messageBroker = messageBroker;
        
        EnsureBuiltUI();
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
        
        // Clear initial text
        chatDisplay.text = "";
    }

    private void EnsureBuiltUI()
    {
        // Build ScrollRect + TMP Text if missing
        if (chatScrollRect == null || chatDisplay == null)
        {
            var scrollGo = new GameObject("ChatScrollView", typeof(RectTransform), typeof(Image), typeof(Mask), typeof(ScrollRect));
            var scrollRt = (RectTransform)scrollGo.transform;
            scrollRt.SetParent(transform, false);
            scrollRt.anchorMin = new Vector2(0, 0.2f);
            scrollRt.anchorMax = new Vector2(1, 1);
            scrollRt.offsetMin = new Vector2(10, 10);
            scrollRt.offsetMax = new Vector2(-10, -10);

            var viewportGo = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            var viewportRt = (RectTransform)viewportGo.transform;
            viewportRt.SetParent(scrollRt, false);
            viewportRt.anchorMin = new Vector2(0, 0);
            viewportRt.anchorMax = new Vector2(1, 1);
            viewportRt.offsetMin = Vector2.zero;
            viewportRt.offsetMax = Vector2.zero;

            var contentGo = new GameObject("Content", typeof(RectTransform), typeof(ContentSizeFitter));
            var contentRt = (RectTransform)contentGo.transform;
            contentRt.SetParent(viewportRt, false);
            contentRt.anchorMin = new Vector2(0, 1);
            contentRt.anchorMax = new Vector2(1, 1);
            contentRt.pivot = new Vector2(0.5f, 1);
            contentRt.offsetMin = new Vector2(10, 0);
            contentRt.offsetMax = new Vector2(-10, 0);

            var csf = contentGo.GetComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var textGo = new GameObject("ChatText", typeof(RectTransform), typeof(TextMeshProUGUI));
            var textRt = (RectTransform)textGo.transform;
            textRt.SetParent(contentRt, false);
            textRt.anchorMin = new Vector2(0, 1);
            textRt.anchorMax = new Vector2(1, 1);
            textRt.pivot = new Vector2(0.5f, 1);
            textRt.offsetMin = new Vector2(0, 0);
            textRt.offsetMax = new Vector2(0, 0);

            var tmp = textGo.GetComponent<TextMeshProUGUI>();
            tmp.enableWordWrapping = true;
            tmp.richText = true;
            tmp.fontSize = 20;

            var sr = scrollGo.GetComponent<ScrollRect>();
            sr.viewport = viewportRt;
            sr.content = contentRt;
            sr.horizontal = false;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.inertia = true;
            sr.scrollSensitivity = 30f;

            chatScrollRect = sr;
            chatDisplay = tmp;
            chatPanel = gameObject;
            _contentRect = contentRt;
        }

        // Build InputField if missing
        if (chatInput == null)
        {
            var inputGo = new GameObject("ChatInput", typeof(RectTransform), typeof(Image));
            var inputRt = (RectTransform)inputGo.transform;
            inputRt.SetParent(transform, false);
            inputRt.anchorMin = new Vector2(0, 0);
            inputRt.anchorMax = new Vector2(1, 0);
            inputRt.offsetMin = new Vector2(10, 10);
            inputRt.offsetMax = new Vector2(-10, 50);

            var textGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            var textRt = (RectTransform)textGo.transform;
            textRt.SetParent(inputRt, false);
            textRt.anchorMin = new Vector2(0, 0);
            textRt.anchorMax = new Vector2(1, 1);
            textRt.offsetMin = new Vector2(10, 6);
            textRt.offsetMax = new Vector2(-10, -6);

            var placeholderGo = new GameObject("Placeholder", typeof(RectTransform), typeof(TextMeshProUGUI));
            var placeholderRt = (RectTransform)placeholderGo.transform;
            placeholderRt.SetParent(inputRt, false);
            placeholderRt.anchorMin = new Vector2(0, 0);
            placeholderRt.anchorMax = new Vector2(1, 1);
            placeholderRt.offsetMin = new Vector2(10, 6);
            placeholderRt.offsetMax = new Vector2(-10, -6);

            var input = inputGo.AddComponent<TMP_InputField>();
            var text = textGo.GetComponent<TextMeshProUGUI>();
            var placeholder = placeholderGo.GetComponent<TextMeshProUGUI>();
            placeholder.text = "Введите сообщение...";
            placeholder.color = new Color(1, 1, 1, 0.5f);

            input.textComponent = text;
            input.placeholder = placeholder;
            input.characterLimit = maxMessageLength;

            chatInput = input;
        }
    }

    private void RegisterEventHandlers()
    {
        _messageBroker.Subscribe<ChatMessageReceivedEvent>(OnChatMessageReceived);
        _messageBroker.Subscribe<ChatMessageSentEvent>(OnChatMessageSent);
        _messageBroker.Subscribe<ChatErrorEvent>(OnChatError);
        _messageBroker.Subscribe<PlayerConnectedEvent>(OnPlayerConnected);
        _messageBroker.Subscribe<PlayerDisconnectedEvent>(OnPlayerDisconnected);
    }

    public void AddMessage(string message, Color? color = null)
    {
        if (string.IsNullOrEmpty(message)) return;

        Color messageColor = color ?? playerMessageColor;
        string coloredMessage = $"<color=#{ColorUtility.ToHtmlStringRGB(messageColor)}>{message}</color>";
        
        chatDisplay.text += $"\n{coloredMessage}";
        
        // Limit message history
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

    public void AddErrorMessage(string message)
    {
        AddMessage($"Error: {message}", errorMessageColor);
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

        // Send chat message through network
        var networkManager = ServiceLocator.Get<INetworkManager>();
        networkManager.SendChatMessage(message);
        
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
        if (chatScrollRect != null)
        {
            Canvas.ForceUpdateCanvases();
            if (_contentRect != null)
            {
                UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(_contentRect);
            }
            chatScrollRect.verticalNormalizedPosition = 0f;
        }
    }

    // Event Handlers
    private void OnChatMessageReceived(ChatMessageReceivedEvent e)
    {
        AddMessage(e.FormattedMessage);
    }

    private void OnChatMessageSent(ChatMessageSentEvent e)
    {
        AddMessage(e.Message, Color.gray); // Dim sent messages
    }

    private void OnChatError(ChatErrorEvent e)
    {
        AddErrorMessage(e.ErrorMessage);
    }

    private void OnPlayerConnected(PlayerConnectedEvent e)
    {
        AddSystemMessage($"{e.PlayerName} joined the game");
    }

    private void OnPlayerDisconnected(PlayerDisconnectedEvent e)
    {
        AddSystemMessage($"Player {e.ConnectionId} left the game");
    }

    public void ClearChat()
    {
        chatDisplay.text = "";
    }

    public void SetVisible(bool visible)
    {
        chatPanel.SetActive(visible);
    }

    private void Update()
    {
        // Quick chat commands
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
        
        // Cleanup UI events
        chatInput.onSubmit.RemoveAllListeners();
        chatInput.onEndEdit.RemoveAllListeners();
    }
}