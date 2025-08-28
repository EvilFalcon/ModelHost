public static class GameConstants
{
    public static class Input
    {
        public const string HORIZONTAL_AXIS = "Horizontal";
        public const string VERTICAL_AXIS = "Vertical";
        public const string JUMP_BUTTON = "Jump";
        public const string CHAT_KEY = "Space";
        public const string SPAWN_KEY = "F";
    }

    public static class Network
    {
        public const int DEFAULT_PORT = 7777;
        public const string DEFAULT_ADDRESS = "localhost";
        public const int MAX_CONNECTIONS = 4;
        public const float NETWORK_UPDATE_RATE = 30f;
        public const float SPAWN_COOLDOWN = 1.0f;
    }

    public static class Animation
    {
        public const string RUN_PARAMETER = "IsRunning";
        public const string JUMP_PARAMETER = "IsJumping";
        public const float ANIMATION_SYNC_RATE = 0.1f;
    }

    public static class Player
    {
        public const float DEFAULT_SPEED = 5.0f;
        public const float DEFAULT_JUMP_FORCE = 8.0f;
        public const float DEFAULT_GRAVITY = -9.81f;
        public const float NAMEplate_OFFSET = 2.0f;
    }
}