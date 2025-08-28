using Network.Services;

namespace Network.Events
{
    using System;

    public class NetworkErrorEvent : IMessage
    {
        public string ErrorMessage { get; }
        public int ErrorCode { get; }
        public DateTime ErrorTime { get; }
        public string StackTrace { get; }
        public bool IsCritical { get; }
    
        public NetworkErrorEvent(string errorMessage, int errorCode = 0, bool isCritical = false)
        {
            ErrorMessage = errorMessage;
            ErrorCode = errorCode;
            ErrorTime = DateTime.Now;
            StackTrace = Environment.StackTrace;
            IsCritical = isCritical;
        }
    }

    public class NetworkStatusEvent : IMessage
    {
        public string StatusMessage { get; }
        public DateTime StatusTime { get; }
        public bool IsConnected { get; }
    
        public NetworkStatusEvent(string statusMessage, bool isConnected = true)
        {
            StatusMessage = statusMessage;
            StatusTime = DateTime.Now;
            IsConnected = isConnected;
        }
    }

    public class ConnectionAttemptEvent : IMessage
    {
        public string Address { get; }
        public int Port { get; }
        public int AttemptNumber { get; }
        public bool Success { get; }
    
        public ConnectionAttemptEvent(string address, int port, int attemptNumber, bool success)
        {
            Address = address;
            Port = port;
            AttemptNumber = attemptNumber;
            Success = success;
        }
    }
}