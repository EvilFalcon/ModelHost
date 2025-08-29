using Entities.Player.Components;
using Mirror;
using UnityEngine;

public class PlayerAnimation : NetworkBehaviour
{
    [Header("Animation References")]
    [SerializeField] private PlayerMovement _playerMovement;
    [SerializeField] private Animator _animator;
    [SerializeField] private string _runParameter = "IsRunning";

    private float _lastSyncTime;
    private bool _currentMovementState;
    private bool _isInitialized = false;

    public void UpdateAnimationState()
    {
        if ( _playerMovement == null || _animator == null)
            return;

        UpdateLocalAnimations();
        SyncNetworkAnimations();
    }

    private void UpdateLocalAnimations()
    {
        bool isMoving = _playerMovement.IsMoving();
        
        // Обновляем анимацию только если состояние изменилось
        if (_currentMovementState != isMoving)
        {
            _animator.SetBool(_runParameter, isMoving);
            _currentMovementState = isMoving;
            
            Debug.Log($"Animation state changed: {_runParameter} = {isMoving}");
        }
    }

    private void SyncNetworkAnimations()
    {
        // Sync with network at intervals
        if (Time.time - _lastSyncTime >= GameConstants.Animation.ANIMATION_SYNC_RATE)
        {
            if (isLocalPlayer)
            {
                CmdSyncAnimationState(_currentMovementState);
            }
            
            _lastSyncTime = Time.time;
        }
    }

    [Command]
    private void CmdSyncAnimationState(bool isMoving)
    {
        RpcUpdateAnimationState(isMoving);
    }

    [ClientRpc]
    private void RpcUpdateAnimationState(bool isMoving)
    {
        if (!isLocalPlayer && _animator != null)
        {
            _animator.SetBool(_runParameter, isMoving);
            Debug.Log($"Remote animation updated: {_runParameter} = {isMoving}");
        }
    }

    // Метод для принудительного обновления анимации
    public void ForceUpdateAnimation()
    {
        if (!_isInitialized) return;
        
        UpdateLocalAnimations();
    }
}