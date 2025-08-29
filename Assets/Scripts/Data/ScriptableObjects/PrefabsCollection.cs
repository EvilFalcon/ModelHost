using Core;
using Network.Services;
using UnityEngine;

namespace Data.ScriptableObjects
{
    [CreateAssetMenu(menuName = "Game")]
    public class PrefabsCollection : ScriptableObject,IPrefabsCollection
    {
        [SerializeField] private GameObject _playerPrefab;
        [SerializeField] private GameObject _cubePrefab;
        [SerializeField] private NetworkManagerService _networkManagerPrefab;
        [SerializeField] private GameBootstrapper _gameBootstrapper;

        public GameObject PlayerPrefab => _playerPrefab;
        public GameObject CubePrefab => _cubePrefab;
        public NetworkManagerService NetworkManagerPrefab => _networkManagerPrefab;
        public GameBootstrapper GameBootstrapper => _gameBootstrapper;
    }
}