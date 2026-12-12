using System;
using UnityEngine;

namespace MutationSurvivor.App
{
    /// <summary>
    /// Minimal typed event channel. The owner holds the channel and exposes it read-only;
    /// listeners subscribe without knowing who raises. Subscribe/unsubscribe copy the listener array
    /// (rare), so Raise is allocation-free and safe if listeners (un)subscribe during a raise.
    /// A throwing listener is logged and does not stop other listeners.
    /// </summary>
    public sealed class EventChannel<T>
    {
        private Action<T>[] _listeners = Array.Empty<Action<T>>();

        public int ListenerCount => _listeners.Length;

        public void Subscribe(Action<T> listener)
        {
            if (listener == null) throw new ArgumentNullException(nameof(listener));
            var next = new Action<T>[_listeners.Length + 1];
            Array.Copy(_listeners, next, _listeners.Length);
            next[next.Length - 1] = listener;
            _listeners = next;
        }

        public void Unsubscribe(Action<T> listener)
        {
            int index = Array.IndexOf(_listeners, listener);
            if (index < 0) return;
            var next = new Action<T>[_listeners.Length - 1];
            Array.Copy(_listeners, 0, next, 0, index);
            Array.Copy(_listeners, index + 1, next, index, _listeners.Length - index - 1);
            _listeners = next;
        }

        public void Raise(T value)
        {
            var snapshot = _listeners;
            for (int i = 0; i < snapshot.Length; i++)
            {
                try
                {
                    snapshot[i](value);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }
        }
    }
}
