using Network.Services;
using System;

namespace Network.Events
{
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
}