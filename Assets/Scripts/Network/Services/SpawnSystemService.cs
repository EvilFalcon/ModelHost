using System.Collections.Generic;
using System.Linq;
using Network.Events;
using Network.Services;
using UnityEngine;

public class SpawnSystemService : MonoBehaviour
{
    [System.Serializable]
    public class SpawnPoint
    {
        public Transform transform;
        public bool isOccupied;
        public float lastSpawnTime;
    }

    [Header("Spawn Settings")] [SerializeField]
    private List<SpawnPoint> spawnPoints = new List<SpawnPoint>();

    [SerializeField] private float spawnProtectionTime = 3f;
    [SerializeField] private float respawnDelay = 5f;
    [SerializeField] private bool useRoundRobin = true;

    private int currentSpawnIndex;
    private IMessageBroker messageBroker;

    public void Initialize(IMessageBroker messageBroker)
    {
        this.messageBroker = messageBroker;
        ValidateSpawnPoints();

        messageBroker.Subscribe<PlayerConnectedEvent>(OnPlayerConnected);
        messageBroker.Subscribe<PlayerDisconnectedEvent>(OnPlayerDisconnected);

        Debug.Log($"Spawn system initialized with {spawnPoints.Count} points");
    }

    public Vector3 GetNextSpawnPosition()
    {
        if (spawnPoints.Count == 0)
        {
            Debug.LogWarning("No spawn points available, returning default position");
            return Vector3.zero;
        }

        Transform spawnPoint = useRoundRobin ? GetRoundRobinSpawnPoint() : GetRandomSpawnPoint();

        return spawnPoint != null ? spawnPoint.position : Vector3.zero;
    }

    public Quaternion GetSpawnRotation()
    {
        if (spawnPoints.Count > 0 && currentSpawnIndex < spawnPoints.Count)
        {
            return spawnPoints[currentSpawnIndex].transform.rotation;
        }

        return Quaternion.identity;
    }

    public bool TryGetSpawnPosition(out Vector3 position, out Quaternion rotation)
    {
        position = GetNextSpawnPosition();
        rotation = GetSpawnRotation();
        return position != Vector3.zero;
    }

    private Transform GetRoundRobinSpawnPoint()
    {
        for (int i = 0; i < spawnPoints.Count; i++)
        {
            currentSpawnIndex = (currentSpawnIndex + 1) % spawnPoints.Count;
            var spawnPoint = spawnPoints[currentSpawnIndex];

            if (!spawnPoint.isOccupied && Time.time - spawnPoint.lastSpawnTime > spawnProtectionTime)
            {
                spawnPoint.lastSpawnTime = Time.time;
                return spawnPoint.transform;
            }
        }

        // Fallback to first available point
        return spawnPoints[0].transform;
    }

    private Transform GetRandomSpawnPoint()
    {
        var availablePoints = spawnPoints.FindAll(p =>
            !p.isOccupied && Time.time - p.lastSpawnTime > spawnProtectionTime);

        if (availablePoints.Count > 0)
        {
            int randomIndex = Random.Range(0, availablePoints.Count);
            var spawnPoint = availablePoints[randomIndex];
            spawnPoint.lastSpawnTime = Time.time;
            return spawnPoint.transform;
        }

        return spawnPoints[0].transform;
    }

    private void ValidateSpawnPoints()
    {
        for (int i = spawnPoints.Count - 1; i >= 0; i--)
        {
            if (spawnPoints[i].transform == null)
            {
                spawnPoints.RemoveAt(i);
                Debug.LogWarning("Removed null spawn point");
            }
        }

        if (spawnPoints.Count == 0)
        {
            Debug.LogError("No valid spawn points found!");
        }
    }

    private void OnPlayerConnected(PlayerConnectedEvent e)
    {
        Debug.Log($"Player {e.PlayerName} connected, assigning spawn point");
        MarkSpawnPointOccupied(e.ConnectionId, true);
    }

    private void OnPlayerDisconnected(PlayerDisconnectedEvent e)
    {
        Debug.Log($"Player {e.ConnectionId} disconnected, freeing spawn point");
        MarkSpawnPointOccupied(e.ConnectionId, false);
    }

    private void MarkSpawnPointOccupied(int connectionId, bool occupied)
    {
        // Implementation for tracking which spawn point is used by which player
    }

    public void AddSpawnPoint(Transform spawnTransform)
    {
        if (spawnTransform == null) return;

        spawnPoints.Add(new SpawnPoint
        {
            transform = spawnTransform,
            isOccupied = false,
            lastSpawnTime = -spawnProtectionTime
        });

        Debug.Log($"Added new spawn point: {spawnTransform.name}");
    }

    public void RemoveSpawnPoint(Transform spawnTransform)
    {
        if (spawnTransform == null) return;

        int removed = spawnPoints.RemoveAll(p => p.transform == spawnTransform);

        if (removed > 0)
        {
            Debug.Log($"Removed spawn point: {spawnTransform.name}");
        }
    }

    private void OnDestroy()
    {
        if (messageBroker == null)
            return;

        messageBroker.Unsubscribe<PlayerConnectedEvent>(OnPlayerConnected);
        messageBroker.Unsubscribe<PlayerDisconnectedEvent>(OnPlayerDisconnected);
    }
}
