using UnityEngine;
using UnityEngine.Serialization;

namespace Entities.Player.Components
{
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement Settings")] 
        [SerializeField] private float _movementSpeed = 5.0f;
        [SerializeField] private float _sprintMultiplier = 1.5f;
        [SerializeField] private float _acceleration = 12f;
        [SerializeField] private Transform _cameraTransform;

        [Header("Minecraft-style Settings")]
        [SerializeField] private float _gravityMultiplier = 2.0f;

        private CharacterController _characterController;
        private Vector3 _velocity;
        private Vector3 _currentHorizontalVelocity;
        private float _gravity;
        private bool _isInitialized = false;

        private void Awake()
        {
            Initialize();
        }

        public void Initialize()
        {
            if (_isInitialized) return;

            _characterController = GetComponent<CharacterController>();
            if (_characterController == null)
            {
                Debug.LogError("PlayerMovement: CharacterController not found!");
                return;
            }

            _gravity = GameConstants.Player.DEFAULT_GRAVITY * _gravityMultiplier;
            _isInitialized = true;

            Debug.Log("PlayerMovement initialized successfully");
        }

        public void HandleMovementInput()
        {
            if (!_isInitialized) return;

            ProcessHorizontalMovement();
            ApplyGravity();
            MoveCharacter();
        }

        private void ProcessHorizontalMovement()
        {
            float inputX = Input.GetAxis(GameConstants.Input.HORIZONTAL_AXIS);
            float inputZ = Input.GetAxis(GameConstants.Input.VERTICAL_AXIS);

            Vector3 input = new Vector3(inputX, 0f, inputZ);
            if (input.sqrMagnitude > 1f) input.Normalize();

            // Minecraft-style: движение относительно камеры
            Vector3 camForward = Vector3.forward;
            Vector3 camRight = Vector3.right;

            if (_cameraTransform != null)
            {
                camForward = _cameraTransform.forward;
                camForward.y = 0f;
                camForward.Normalize();
                camRight = _cameraTransform.right;
                camRight.y = 0f;
                camRight.Normalize();
            }

            // Движение в направлении камеры
            Vector3 desiredMove = camForward * input.z + camRight * input.x;
            float speed = _movementSpeed * (Input.GetKey(KeyCode.LeftShift) ? _sprintMultiplier : 1f);
            Vector3 targetVelocity = desiredMove * speed;

            _currentHorizontalVelocity = Vector3.Lerp(
                _currentHorizontalVelocity,
                targetVelocity,
                1f - Mathf.Exp(-_acceleration * Time.deltaTime)
            );

            _characterController.Move(_currentHorizontalVelocity * Time.deltaTime);

            // Minecraft-style: персонаж НЕ поворачивается в направлении движения
            // Поворот происходит только через камеру
        }

        private void ApplyGravity()
        {
            _velocity.y += _gravity * Time.deltaTime;
        }

        private void MoveCharacter()
        {
            _characterController.Move(_velocity * Time.deltaTime);
        }

        public bool IsMoving()
        {
            // Проверяем текущую горизонтальную скорость
            return _currentHorizontalVelocity.magnitude > 0.1f;
        }

        // Альтернативный метод для проверки ввода
        public bool HasInput()
        {
            float horizontal = Input.GetAxis(GameConstants.Input.HORIZONTAL_AXIS);
            float vertical = Input.GetAxis(GameConstants.Input.VERTICAL_AXIS);
            return new Vector3(horizontal, 0, vertical).magnitude > 0.1f;
        }

        // Метод для получения направления движения (для анимации)
        public Vector3 GetMovementDirection()
        {
            return _currentHorizontalVelocity.normalized;
        }
    }
}