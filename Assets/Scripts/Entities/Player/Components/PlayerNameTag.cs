using Mirror;
using TMPro;
using UnityEngine;

namespace Entities.Player.Components
{
    public class PlayerNameTag : NetworkBehaviour
    {
        [Header("3D Name (optional)")]
        [SerializeField] private TextMeshPro _nameText3D;

        [Header("UI Name (optional)")]
        [SerializeField] private TextMeshProUGUI _nameTextUI;
        [SerializeField] private RectTransform _uiTransform;

        [Header("Follow Target")]
        [SerializeField] private Transform _followTarget;
        [SerializeField] private Vector3 _worldOffset = new Vector3(0, 2f, 0);

        [Header("Options")]
        [SerializeField] private bool _hideForLocalPlayer = false;
        [SerializeField] private float _maxVisibleDistance = 100f;

        [SerializeField] private PlayerData _playerData;

        private Camera _mainCamera;

        private void Awake()
        {
            _mainCamera = Camera.main;
        }

        private void OnEnable()
        {
            if (_playerData != null)
            {
                _playerData.OnNameChangedEvent += UpdateName;
                UpdateName(_playerData.GetPlayerName());
            }
        }

        private void OnDisable()
        {
            if (_playerData != null)
            {
                _playerData.OnNameChangedEvent -= UpdateName;
            }
        }

        private void LateUpdate()
        {
            if (_mainCamera == null)
            {
                _mainCamera = Camera.main;
                if (_mainCamera == null) return;
            }

            if (_hideForLocalPlayer && isLocalPlayer)
            {
                SetActive(false);
                return;
            }

            if (_followTarget == null)
                return;

            float distance = Vector3.Distance(_mainCamera.transform.position, _followTarget.position);
            bool visibleByDistance = distance <= _maxVisibleDistance;

            // UI (screen-space) mode
            if (_nameTextUI != null && _uiTransform != null)
            {
                Vector3 worldPos = _followTarget.position + _worldOffset;
                Vector3 screenPos = _mainCamera.WorldToScreenPoint(worldPos);

                bool inFront = screenPos.z > 0f;
                _uiTransform.position = screenPos;
                _nameTextUI.enabled = inFront && visibleByDistance;
            }

            // 3D text mode
            if (_nameText3D != null)
            {
                _nameText3D.transform.position = _followTarget.position + _worldOffset;
                _nameText3D.transform.rotation = Quaternion.LookRotation(
                    _nameText3D.transform.position - _mainCamera.transform.position);
                _nameText3D.enabled = visibleByDistance;
            }
        }

        private void UpdateName(string newName)
        {
            if (_nameText3D != null)
                _nameText3D.text = newName;
            if (_nameTextUI != null)
                _nameTextUI.text = newName;
        }

        private void SetActive(bool active)
        {
            if (_nameText3D != null)
                _nameText3D.gameObject.SetActive(active);
            if (_nameTextUI != null)
                _nameTextUI.gameObject.SetActive(active);
        }
    }
}


