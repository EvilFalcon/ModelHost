using UnityEngine;

namespace Data.Constants
{
    public static class AnimationConstants
    {
        public const string IS_RUNNING = "IsRunning";
        public const string IS_JUMPING = "IsJumping";
        public const string IS_GROUNDED = "IsGrounded";
        public const string VERTICAL_VELOCITY = "VerticalVelocity";
        public const string HORIZONTAL_SPEED = "HorizontalSpeed";
    
        public const float ANIMATION_TRANSITION_SMOOTHNESS = 0.1f;
        public const float ANIMATION_SYNC_INTERVAL = 0.1f;
        public const float MIN_MOVEMENT_THRESHOLD = 0.1f;
    
        public static class Layer
        {
            public const int BASE_LAYER = 0;
            public const int UPPER_BODY_LAYER = 1;
            public const int FULL_BODY_LAYER = 2;
        }
    
        public static class Parameters
        {
            public static readonly int IsRunning = Animator.StringToHash("IsRunning");
            public static readonly int IsJumping = Animator.StringToHash("IsJumping");
            public static readonly int MoveSpeed = Animator.StringToHash("MoveSpeed");
        }
    }
}