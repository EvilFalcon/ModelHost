using UnityEngine;
using Zenject;
using Network.Services;
using Network.Interfaces;
using Data.ScriptableObjects;
using UI;
using Network;

namespace Core
{
    public class GameInstaller : MonoInstaller
    {
        [Header("Scriptable Objects")]
        [SerializeField] private NetworkConfig _networkConfig;
        [SerializeField] private PrefabsCollection _prefabsCollection;

        [Header("Services")]
        [SerializeField] private NetworkManagerService _networkManagerService;

        [Header("Network")]
        [SerializeField] private CustomNetworkManager _customNetworkManager;

        [Header("UI")]
        [SerializeField] private UIManager _uiManager;

        public override void InstallBindings()
        {
            // Регистрируем ScriptableObjects
            Container.Bind<INetworkConfig>().FromInstance(_networkConfig).AsSingle();
            Container.Bind<IPrefabsCollection>().FromInstance(_prefabsCollection).AsSingle();

            // Регистрируем сервисы
            Container.Bind<INetworkManager>().FromInstance(_networkManagerService).AsSingle();
            
            // Регистрируем MessageBrokerService как IMessageBroker
            Container.Bind<IMessageBroker>().To<MessageBrokerService>().AsSingle();

            // Регистрируем CustomNetworkManager если он есть
            if (_customNetworkManager != null)
            {
                Container.Bind<CustomNetworkManager>().FromInstance(_customNetworkManager).AsSingle();
            }
            else
            {
                Debug.LogWarning("GameInstaller: CustomNetworkManager is not assigned. Consider using it for proper dependency injection.");
            }

            // Регистрируем UI
            Container.Bind<UIManager>().FromInstance(_uiManager).AsSingle();

            Container.InstantiatePrefabForComponent<GameBootstrapper>(_prefabsCollection.GameBootstrapper);
            Debug.Log("GameInstaller: All bindings installed successfully");
        }
    }
}
