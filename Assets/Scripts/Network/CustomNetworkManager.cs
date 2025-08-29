using UnityEngine;
using Mirror;
using Zenject;

namespace Network
{
    /// <summary>
    /// Кастомный NetworkManager, который правильно создает игроков с внедрением зависимостей
    /// </summary>
    public class CustomNetworkManager : NetworkManager
    {
        [Inject] private DiContainer _container;
        
        public override void OnServerAddPlayer(NetworkConnectionToClient conn)
        {
            // Получаем позицию спавна
            Transform startPos = GetStartPosition();
            Vector3 spawnPosition = startPos != null ? startPos.position : Vector3.zero;
            Quaternion spawnRotation = startPos != null ? startPos.rotation : Quaternion.identity;

            // Создаем игрока через Zenject для правильного внедрения зависимостей
            GameObject player = _container.InstantiatePrefab(playerPrefab, spawnPosition, spawnRotation, null);
            
            // Дополнительно внедряем зависимости в компоненты игрока
            InjectPlayerDependencies(player);

            // Добавляем игрока к соединению
            NetworkServer.AddPlayerForConnection(conn, player);
        }
        
        private void InjectPlayerDependencies(GameObject player)
        {
            if (_container == null)
            {
                Debug.LogError("CustomNetworkManager: DiContainer is null. Make sure dependencies are properly injected.");
                return;
            }

            try
            {
                // Внедряем зависимости во все компоненты игрока
                var components = player.GetComponents<MonoBehaviour>();
                
                foreach (var component in components)
                {
                    if (component != null)
                    {
                        _container.Inject(component);
                    }
                }
                
                var networkComponents = player.GetComponents<NetworkBehaviour>();
                
                foreach (var component in networkComponents)
                {
                    if (component != null)
                    {
                        _container.Inject(component);
                    }
                }

                Debug.Log($"CustomNetworkManager: Successfully injected dependencies into {components.Length + networkComponents.Length} components on {player.name}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"CustomNetworkManager: Failed to inject dependencies: {e.Message}");
            }
        }
    }
}
