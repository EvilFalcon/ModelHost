using System;
using Network.Services;

namespace Network.Interfaces
{
    public interface IMessageBroker
    {
        void Publish<T>(T message) where T : IMessage;
        void Subscribe<T>(Action<T> handler) where T : IMessage;
        void Unsubscribe<T>(Action<T> handler) where T : IMessage;
        void Clear();
    }
}