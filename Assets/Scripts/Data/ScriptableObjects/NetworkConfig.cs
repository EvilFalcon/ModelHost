using UnityEngine;

[CreateAssetMenu(menuName = "Network/Network Config")]
public class NetworkConfig : ScriptableObject,INetworkConfig
{
    [Header("Connection Settings")]
    [SerializeField] private string serverAddress = "localhost";
    [SerializeField] private int serverPort = 7777;
    [SerializeField] private int maxConnections = 4;
    [SerializeField] private float networkUpdateRate = 30f;

    [Header("Prefab References")]
    [SerializeField] private GameObject[] spawnablePrefabs;

    [Header("Game Settings")]
    [SerializeField] private int maxChatMessageLength = 100;
    [SerializeField] private float messageCooldown = 0.5f;
    [SerializeField] private int maxPlayerNameLength = 20;

    public string ServerAddress => serverAddress;
    public int ServerPort => serverPort;
    public int MaxConnections => maxConnections;
    public float NetworkUpdateRate => networkUpdateRate;
    public GameObject[] SpawnablePrefabs => spawnablePrefabs;
    public int MaxChatMessageLength => maxChatMessageLength;
    public float MessageCooldown => messageCooldown;
    public int MaxPlayerNameLength { get; }
}