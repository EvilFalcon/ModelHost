using UnityEngine;

public interface INetworkConfig
{
    string ServerAddress { get; }
    int ServerPort { get; }
    int MaxConnections { get; }
    float NetworkUpdateRate { get; }
    GameObject[] SpawnablePrefabs { get; }
    int MaxChatMessageLength { get; }
    float MessageCooldown { get; }
    int MaxPlayerNameLength { get; }
}