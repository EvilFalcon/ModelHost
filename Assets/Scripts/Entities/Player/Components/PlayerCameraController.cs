using Mirror;
using UnityEngine;

namespace Entities.Player.Components
{
    public class PlayerCameraController : NetworkBehaviour
    {
        [Header("Camera Settings")] 
        [SerializeField] private Camera _playerCamera;
        [SerializeField] private AudioListener _audioListener;
        [SerializeField] private Transform _cameraPivot;
        [Header("Mouse Look Settings")]
        [SerializeField] private float _mouseSensitivity = 2.0f;
        [SerializeField] private float _maxLookUpAngle = 80f;
        [SerializeField] private float _maxLookDownAngle = -80f;
        [Header("Minecraft-style Settings")]
        [SerializeField] private bool _invertY = false;
        [SerializeField] private bool _lockCursorOnStart = true;

        private float _currentRotationX = 0f;
        private float _currentRotationY = 0f;
        private bool _isCursorLocked = false;

        public Camera PlayerCamera => _playerCamera;
        public Transform CameraTransform => _playerCamera != null ? _playerCamera.transform : null;

        public override void OnStartLocalPlayer()
        {
            if (_playerCamera == null)
            {
                _playerCamera = GetComponentInChildren<Camera>(true);
            }

            if (_audioListener == null && _playerCamera != null)
            {
                _audioListener = _playerCamera.GetComponent<AudioListener>();
            }
            
            if (_cameraPivot == null)
            {
                _cameraPivot = transform.Find("CameraPivot");

                if (_cameraPivot == null)
                {
                    GameObject pivotGO = new GameObject("CameraPivot");
                    _cameraPivot = pivotGO.transform;
                    _cameraPivot.SetParent(transform);
                    _cameraPivot.localPosition = new Vector3(0, 1f, -2.30f); 
                    _cameraPivot.localRotation = Quaternion.identity;
                    
                    if (_playerCamera != null)
                    {
                        _playerCamera.transform.SetParent(_cameraPivot);
                        _playerCamera.transform.localPosition = Vector3.zero;
                        _playerCamera.transform.localRotation = Quaternion.identity;
                    }
                }
            }

            ActivateLocalCamera();
            
            if (_lockCursorOnStart)
            {
                LockCursor();
            }
        }

        private void Update()
        {
            if (!isLocalPlayer || _playerCamera == null) return;

            HandleMouseLook();
            HandleCursorToggle();
        }

        private void HandleMouseLook()
        {
            if (!_isCursorLocked) return;
            
            float mouseX = Input.GetAxis("Mouse X") * _mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * _mouseSensitivity;
            
            if (_invertY)
                mouseY = -mouseY;
            
            _currentRotationY += mouseX;
            transform.rotation = Quaternion.Euler(0, _currentRotationY, 0);
            
            _currentRotationX -= mouseY;
            _currentRotationX = Mathf.Clamp(_currentRotationX, _maxLookDownAngle, _maxLookUpAngle);

            if (_cameraPivot != null)
            {
                _cameraPivot.localRotation = Quaternion.Euler(_currentRotationX, 0, 0);
            }
        }

        private void HandleCursorToggle()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (_isCursorLocked)
                {
                    UnlockCursor();
                }
                else
                {
                    LockCursor();
                }
            }
        }

        public void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            _isCursorLocked = true;
        }

        public void UnlockCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            _isCursorLocked = false;
        }

        private void ActivateLocalCamera()
        {
            if (_playerCamera == null) return;
            
            var cameras = Camera.allCameras;

            for (int i = 0; i < cameras.Length; i++)
            {
                if (cameras[i] != _playerCamera)
                {
                    cameras[i].enabled = false;
                }
            }

            _playerCamera.enabled = true;
            
            var listeners = Object.FindObjectsOfType<AudioListener>(true);

            for (int i = 0; i < listeners.Length; i++)
            {
                listeners[i].enabled = listeners[i] == _audioListener;
            }
        }

        private void OnDestroy()
        {
            if (!isLocalPlayer) return;
            
            var cameras = Camera.allCameras;
            Camera fallback = null;

            for (int i = 0; i < cameras.Length; i++)
            {
                if (cameras[i] != _playerCamera)
                {
                    fallback = cameras[i];
                    break;
                }
            }

            if (fallback != null)
            {
                fallback.enabled = true;
                var fallbackListener = fallback.GetComponent<AudioListener>();

                if (fallbackListener != null)
                {
                    var listeners = Object.FindObjectsOfType<AudioListener>(true);

                    for (int i = 0; i < listeners.Length; i++)
                    {
                        listeners[i].enabled = listeners[i] == fallbackListener;
                    }
                }
            }
            
            UnlockCursor();
        }
    }
}