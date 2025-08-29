using System;
using System.Collections.Generic;
using System.Linq;
using Network.Interfaces;
using UnityEngine;

namespace Network.Services
{
    public class MessageBrokerService : IMessageBroker
    {
        private readonly Dictionary<Type, List<Delegate>> handlers = new Dictionary<Type, List<Delegate>>();

        public void Publish<T>(T message) where T : IMessage
        {
            if (message == null)
                return;

            var messageType = typeof(T);

            if (handlers.TryGetValue(messageType, out var delegates))
            {
                foreach (var handler in delegates.Cast<Action<T>>().ToList())
                {
                    try
                    {
                        handler?.Invoke(message);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"Error in message handler: {e.Message} [{e.StackTrace}]");
                    }
                }
            }
        }

        public void Subscribe<T>(Action<T> handler) where T : IMessage
        {
            var messageType = typeof(T);

            if (!handlers.ContainsKey(messageType))
            {
                handlers[messageType] = new List<Delegate>();
            }

            if (!handlers[messageType].Contains(handler))
            {
                handlers[messageType].Add(handler);
            }
        }

        public void Unsubscribe<T>(Action<T> handler) where T : IMessage
        {
            var messageType = typeof(T);

            if (handlers.TryGetValue(messageType, out var delegates))
            {
                delegates.Remove(handler);

                if (delegates.Count == 0)
                {
                    handlers.Remove(messageType);
                }
            }
        }

        public void Clear()
        {
            handlers.Clear();
        }
    }
}