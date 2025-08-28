using UnityEngine;

namespace Data.ScriptableObjects
{
    [CreateAssetMenu(menuName = "Game")]
    public class PrefabsCollection : ScriptableObject
    {
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private GameObject cubePrefab;
    
        public GameObject PlayerPrefab => playerPrefab;
        public GameObject CubePrefab => cubePrefab;
    }
}