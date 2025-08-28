using Mirror;
using UnityEngine;

namespace Entities.Player.Factories
{
    public interface IPlayerFactory
    {
        GameObject CreatePlayer(NetworkConnection conn, Vector3 position, Quaternion rotation);
    }
}