using Mirror;
using UnityEngine;

namespace Entities.Player.Components
{
    public class PlayerCameraController : NetworkBehaviour
    {
        [SerializeField] private Camera _playerCamera;
        [SerializeField] private AudioListener _audioListener;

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

            ActivateLocalCamera();
        }

        private void ActivateLocalCamera()
        {
            if (_playerCamera == null) return;

            // Disable all other cameras
            var cameras = Camera.allCameras;

            for (int i = 0; i < cameras.Length; i++)
            {
                if (cameras[i] != _playerCamera)
                {
                    cameras[i].enabled = false;
                }
            }

            _playerCamera.enabled = true;

            // Ensure only one audio listener
            var listeners = Object.FindObjectsOfType<AudioListener>(true);

            for (int i = 0; i < listeners.Length; i++)
            {
                listeners[i].enabled = listeners[i] == _audioListener;
            }
        }

        private void OnDestroy()
        {
            if (!isLocalPlayer) return;

            // Re-enable a fallback scene camera if exists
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
        }
    }
}