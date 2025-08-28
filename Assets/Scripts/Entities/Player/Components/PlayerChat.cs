using Mirror;
using Network.Events;
using Network.Services;
using UnityEngine;

public class PlayerChat : NetworkBehaviour
{
    [Header("Chat Settings")]
    [SerializeField] private int maxMessageLength = 100;
    [SerializeField] private float messageCooldown = 0.5f;

    private string playerName;
    private float lastMessageTime;
    private IMessageBroker messageBroker;

    public override void OnStartClient()
    {
        // Ensure broker/name even if Initialize(...) wasn't called
        if (messageBroker == null)
            messageBroker = ServiceLocator.Get<IMessageBroker>();

        if (string.IsNullOrWhiteSpace(playerName))
        {
            if (TryGetComponent<Entities.Player.Components.PlayerData>(out var data))
            {
                playerName = data.GetPlayerName();
            }
        }

        lastMessageTime = -messageCooldown;
    }

    public void Initialize(int connectionId, string name)
    {
        playerName = name;
        messageBroker = ServiceLocator.Get<IMessageBroker>();
        lastMessageTime = -messageCooldown;
    }

    public bool ValidateMessage(string message)
    {
        if (messageBroker == null)
            messageBroker = ServiceLocator.Get<IMessageBroker>();

        if (string.IsNullOrEmpty(message))
        {
            messageBroker?.Publish(new ChatErrorEvent("Message cannot be empty", 3001));
            return false;
        }

        if (message.Length > maxMessageLength)
        {
            messageBroker?.Publish(new ChatErrorEvent($"Message too long (max {maxMessageLength} chars)", 3002));
            return false;
        }

        if (Time.time - lastMessageTime < messageCooldown)
        {
            messageBroker?.Publish(new ChatErrorEvent("Message cooldown active", 3003));
            return false;
        }

        return true;
    }

    public void HandleOutgoingMessage(string message)
    {
        if (messageBroker == null)
            messageBroker = ServiceLocator.Get<IMessageBroker>();

        if (!ValidateMessage(message)) return;

        lastMessageTime = Time.time;
        string formattedMessage = $"{playerName}: {message}";
        
        CmdBroadcastMessage(formattedMessage);
        messageBroker?.Publish(new ChatMessageSentEvent(formattedMessage));
    }

    public void HandleIncomingMessage(string formattedMessage)
    {
        if (messageBroker == null)
            messageBroker = ServiceLocator.Get<IMessageBroker>();

        messageBroker?.Publish(new ChatMessageReceivedEvent(formattedMessage));
    }

    [Command]
    private void CmdBroadcastMessage(string formattedMessage)
    {
        if (isServer)
        {
            RpcReceiveMessage(formattedMessage);
            messageBroker?.Publish(new ChatMessageBroadcastEvent(formattedMessage));
        }
    }

    [ClientRpc]
    private void RpcReceiveMessage(string formattedMessage)
    {
        Debug.Log(formattedMessage);
        HandleIncomingMessage(formattedMessage);
    }
}