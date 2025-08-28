using Mirror;
using UnityEngine;

namespace Entities.Interactables
{
    public class NetworkCube : NetworkBehaviour
    {
        [Header("Cube Settings")] [SerializeField]
        private float lifetime = 30f;

        [SerializeField] private float rotationSpeed = 30f;
        [SerializeField] private float respawnTime = 10f;
        [SerializeField] private bool isDestructible = true;

        [SyncVar(hook = nameof(OnColorChanged))]
        private Color cubeColor = Color.white;

        [SyncVar(hook = nameof(OnScaleChanged))]
        private Vector3 cubeScale = Vector3.one;

        private Renderer cubeRenderer;
        private Rigidbody cubeRigidbody;
        private Collider cubeCollider;
        private float spawnTime;
        private bool isActive = true;

        public override void OnStartServer()
        {
            base.OnStartServer();
            InitializeCube();
            spawnTime = Time.time;
        }

        public override void OnStartClient()
        {
            base.OnStartClient();
            InitializeCube();
            UpdateCubeAppearance();
        }

        private void InitializeCube()
        {
            cubeRenderer = GetComponent<Renderer>();
            cubeRigidbody = GetComponent<Rigidbody>();
            cubeCollider = GetComponent<Collider>();

            if (isServer)
            {
                GenerateRandomProperties();
            }
        }

        [Server]
        private void GenerateRandomProperties()
        {
            cubeColor = new Color(Random.value, Random.value, Random.value, 1f);
            cubeScale = Vector3.one * Random.Range(0.5f, 2f);
            transform.localScale = cubeScale;

            if (cubeRigidbody != null)
            {
                cubeRigidbody.mass = Random.Range(1f, 10f);
                cubeRigidbody.drag = Random.Range(0.1f, 1f);
            }
        }

        private void Update()
        {
            if (!isActive) return;

            HandleRotation();
            HandleLifetime();
            HandleClientSideEffects();
        }

        private void HandleRotation()
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
            transform.Rotate(Vector3.right, rotationSpeed * 0.5f * Time.deltaTime);
        }

        private void HandleLifetime()
        {
            if (isServer && Time.time - spawnTime > lifetime)
            {
                NetworkServer.Destroy(gameObject);
            }
        }

        private void HandleClientSideEffects()
        {
            // Клиентские визуальные эффекты
            if (cubeRenderer != null)
            {
                float pulse = Mathf.Sin(Time.time * 2f) * 0.1f + 1f;
                cubeRenderer.material.SetFloat("_Emission", pulse);
            }
        }

        [ServerCallback]
        private void OnCollisionEnter(Collision collision)
        {
            if (isDestructible && collision.relativeVelocity.magnitude > 5f)
            {
                // Куб разрушается при сильном ударе
                NetworkServer.Destroy(gameObject);
            }
        }

        private void OnColorChanged(Color oldColor, Color newColor)
        {
            cubeColor = newColor;
            UpdateCubeAppearance();
        }

        private void OnScaleChanged(Vector3 oldScale, Vector3 newScale)
        {
            cubeScale = newScale;
            transform.localScale = newScale;
        }

        private void UpdateCubeAppearance()
        {
            if (cubeRenderer != null)
            {
                cubeRenderer.material.color = cubeColor;
                cubeRenderer.material.SetColor("_EmissionColor", cubeColor * 0.5f);
            }
        }

        [Server]
        public void ApplyForce(Vector3 force, ForceMode forceMode = ForceMode.Impulse)
        {
            if (cubeRigidbody != null)
            {
                cubeRigidbody.AddForce(force, forceMode);
            }
        }

        [Server]
        public void SetColor(Color newColor)
        {
            cubeColor = newColor;
        }

        [Server]
        public void SetScale(Vector3 newScale)
        {
            cubeScale = newScale;
            transform.localScale = newScale;
        }

        [ClientRpc]
        public void RpcPlayEffect()
        {
            // Воспроизведение эффектов на всех клиентах
            PlaySpawnEffect();
        }

        private void PlaySpawnEffect()
        {
            // Реализация визуальных/звуковых эффектов
            Debug.Log("Cube spawn effect played");
        }

        private void OnDestroy()
        {
            if (isServer)
            {
                Debug.Log($"Cube destroyed after {Time.time - spawnTime:0.00} seconds");
            }
        }
    }
}
