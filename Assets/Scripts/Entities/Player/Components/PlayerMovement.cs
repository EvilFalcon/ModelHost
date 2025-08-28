using UnityEngine;
using UnityEngine.Serialization;

namespace Entities.Player.Components
{
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement Settings")] [SerializeField]
        [FormerlySerializedAs("movementSpeed")] private float _movementSpeed = 5.0f;

        [SerializeField, FormerlySerializedAs("jumpForce")] private float _jumpForce = 8.0f;
        [SerializeField, FormerlySerializedAs("gravityMultiplier")] private float _gravityMultiplier = 2.0f;

        [SerializeField, FormerlySerializedAs("characterController")] private CharacterController _characterController;
        [SerializeField] private float _sprintMultiplier = 1.5f;
        [SerializeField] private float _rotationSpeed = 12f;
        [SerializeField] private float _acceleration = 12f;
        [SerializeField] private Transform _cameraTransform;

        private Vector3 _velocity;
        private Vector3 _currentHorizontalVelocity;
        private bool _isGrounded;
        private float _gravity;

        public void Initialize(float speed, float jump, float gravityMult)
        {
            _movementSpeed = speed;
            _jumpForce = jump;
            _gravityMultiplier = gravityMult;
            _gravity = Physics.gravity.y * _gravityMultiplier;

            if (_characterController == null)
            {
                Debug.LogError("CharacterController not found!");
            }
        }

        public void HandleMovementInput()
        {
            CheckGrounded();
            ProcessHorizontalMovement();
            ProcessJump();
            ApplyGravity();
            MoveCharacter();
        }

        private void CheckGrounded()
        {
            _isGrounded = _characterController.isGrounded;

            if (_isGrounded && _velocity.y < 0)
            {
                _velocity.y = -0.5f;
            }
        }

        private void ProcessHorizontalMovement()
        {
            float inputX = Input.GetAxis(GameConstants.Input.HORIZONTAL_AXIS);
            float inputZ = Input.GetAxis(GameConstants.Input.VERTICAL_AXIS);

            Vector3 input = new Vector3(inputX, 0f, inputZ);
            if (input.sqrMagnitude > 1f) input.Normalize();

            // Camera-relative vectors
            Vector3 camForward = Vector3.forward;
            Vector3 camRight = Vector3.right;
            if (_cameraTransform != null)
            {
                camForward = _cameraTransform.forward; camForward.y = 0f; camForward.Normalize();
                camRight = _cameraTransform.right; camRight.y = 0f; camRight.Normalize();
            }

            Vector3 desiredMove = camForward * input.z + camRight * input.x;
            float speed = _movementSpeed * (Input.GetKey(KeyCode.LeftShift) ? _sprintMultiplier : 1f);
            Vector3 targetVelocity = desiredMove * speed;

            _currentHorizontalVelocity = Vector3.Lerp(
                _currentHorizontalVelocity,
                targetVelocity,
                1f - Mathf.Exp(-_acceleration * Time.deltaTime)
            );

            _characterController.Move(_currentHorizontalVelocity * Time.deltaTime);

            if (desiredMove.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(desiredMove, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
            }
        }

        private void ProcessJump()
        {
            if (Input.GetButtonDown(GameConstants.Input.JUMP_BUTTON) && _isGrounded)
            {
                _velocity.y = Mathf.Sqrt(_jumpForce * -2f * _gravity);
            }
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
            float horizontal = Input.GetAxis(GameConstants.Input.HORIZONTAL_AXIS);
            float vertical = Input.GetAxis(GameConstants.Input.VERTICAL_AXIS);
            return new Vector3(horizontal, 0, vertical).magnitude > 0.1f;
        }

        public bool IsGrounded => _isGrounded;
    }
}