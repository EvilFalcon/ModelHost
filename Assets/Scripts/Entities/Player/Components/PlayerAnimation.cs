using Entities.Player.Components;
using Mirror;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [Header("Animation References")]
    [SerializeField] private Animator animator;
    [SerializeField] private string runParameter = "IsRunning";
    [SerializeField] private string jumpParameter = "IsJumping";

    private PlayerMovement movement;
    private float lastSyncTime;
    private bool currentMovementState;
    private bool _isLocalPlayer;

    public void Initialize(int connectionId, bool isLocalPlayer)
    {
        movement = GetComponent<PlayerMovement>();
        _isLocalPlayer = isLocalPlayer;
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (animator == null)
        {
            Debug.LogError("Animator not found!");
        }
    }

    public void UpdateAnimationState()
    {
        if (movement == null || animator == null) return;

        UpdateLocalAnimations();
        SyncNetworkAnimations();
    }

    private void UpdateLocalAnimations()
    {
        bool isMoving = movement.IsMoving();
        bool isGrounded = movement.IsGrounded;

        animator.SetBool(runParameter, isMoving);
        animator.SetBool(jumpParameter, !isGrounded);

        currentMovementState = isMoving;
    }

    private void SyncNetworkAnimations()
    {
        // Sync with network at intervals
        if (Time.time - lastSyncTime >= GameConstants.Animation.ANIMATION_SYNC_RATE)
        {
            if (TryGetComponent<PlayerNetworkController>(out var controller))
            {
               // CmdSyncAnimationState(currentMovementState, !movement.IsGrounded);
            }
            
            lastSyncTime = Time.time;
        }
    }

    // Placeholder for future animation sync if Humanoid is used
    // [Command]
    // private void CmdSyncAnimationState(bool isMoving, bool isJumping)
    // {
    //     RpcUpdateAnimationState(isMoving, isJumping);
    // }

    // [ClientRpc]
    // private void RpcUpdateAnimationState(bool isMoving, bool isJumping)
    // {
    //     if (!_isLocalPlayer && animator != null)
    //     {
    //         animator.SetBool(runParameter, isMoving);
    //         animator.SetBool(jumpParameter, isJumping);
    //     }
    // }
}