using System.Collections.Generic;
using UnityEngine;
using Zenject;
using Mirror;

namespace Core
{
    /// <summary>
    /// Компонент для автоматического внедрения зависимостей в Mirror-созданные объекты
    /// Добавляется на префаб игрока и автоматически внедряет зависимости при создании
    /// </summary>
    public class NetworkObjectInjector : NetworkBehaviour
    {
        [SerializeField] private bool injectOnStart = true;
        [SerializeField] private bool injectOnStartLocalPlayer = true;
        
        [SerializeField] private List<MonoBehaviour> _injectComponents = new List<MonoBehaviour>();
        [SerializeField] private List<NetworkBehaviour> _injectNetworkComponents = new List<NetworkBehaviour>();

        [Inject] private DiContainer _container;

        private void Awake()
        {
            _container = FindObjectOfType<SceneContext>().Container; 
            
            if (injectOnStart)
            {
                InjectDependencies();
            }
        }

        public override void OnStartLocalPlayer()
        {
            if (injectOnStartLocalPlayer)
            {
                InjectDependencies();
            }
        }

        private void InjectDependencies()
        {
            if (_container == null)
            {
                Debug.LogError("NetworkObjectInjector: DiContainer is null. Make sure ProjectContext is initialized.");
                return;
            }

            try
            {
                // Внедряем зависимости во все компоненты на этом GameObject
                var components = GetComponents<MonoBehaviour>();
                
                foreach (var component in components)
                {
                    if (component != null && component != this)
                    {
                        _container.Inject(component);
                    }
                }
                

                Debug.Log($"NetworkObjectInjector: Successfully injected dependencies into {components.Length } components on {gameObject.name}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"NetworkObjectInjector: Failed to inject dependencies: {e.Message}");
            }
        }

        /// <summary>
        /// Публичный метод для ручного внедрения зависимостей
        /// </summary>
        public void InjectDependenciesManually()
        {
            InjectDependencies();
        }
    }
}
