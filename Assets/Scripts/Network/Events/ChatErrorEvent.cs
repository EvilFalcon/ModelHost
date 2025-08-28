using System;
using Network.Services;

namespace Network.Events
{
    public class ChatErrorEvent : IMessage
    {
        public string ErrorMessage { get; }
        public int ErrorCode { get; }
        public DateTime ErrorTime { get; }
    
        public ChatErrorEvent(string errorMessage, int errorCode = 0)
        {
            ErrorMessage = errorMessage;
            ErrorCode = errorCode;
            ErrorTime = DateTime.Now;
        }
    }
}