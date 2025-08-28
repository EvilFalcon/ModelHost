namespace Data.Constants
{
    public static class NetworkConstants
    {
        public const int DEFAULT_PORT = 7777;
        public const string DEFAULT_ADDRESS = "localhost";
        public const int MAX_PLAYERS = 4;
        public const int MAX_CONNECTION_ATTEMPTS = 3;
        public const float CONNECTION_TIMEOUT = 10f;
        public const float RECONNECT_DELAY = 5f;
    
        public const float NETWORK_TICK_RATE = 30f;
        public const float SNAPSHOT_INTERVAL = 0.1f;
        public const float INTERPOLATION_TIME = 0.1f;
    
        public const int MAX_CHAT_MESSAGE_LENGTH = 128;
        public const float CHAT_MESSAGE_COOLDOWN = 0.5f;
    
        public const int MAX_USERNAME_LENGTH = 32;
        public const int MIN_USERNAME_LENGTH = 3;
    
        public static class ErrorCodes
        {
            public const int CONNECTION_FAILED = 1001;
            public const int CONNECTION_TIMEOUT = 1002;
            public const int SERVER_FULL = 1003;
            public const int VERSION_MISMATCH = 1004;
            public const int KICKED = 1005;
            public const int BANNED = 1006;
        }
    
        public static class Channels
        {
            public const int RELIABLE = 0;
            public const int UNRELIABLE = 1;
            public const int UNRELIABLE_FRAGMENTED = 2;
        }
    }
}