using UnityEngine;

namespace Data.ScriptableObjects
{
    public interface IPrefabsCollection
    {
        GameObject PlayerPrefab { get; }
        GameObject CubePrefab { get; }
    }
}