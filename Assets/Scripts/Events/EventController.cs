using System;

namespace ChestSystem.Events
{
    // For events that carry data (e.g., int, ChestSlot, etc.)
    public class GameEventController<T>
    {
        public event Action<T> baseEvent;

        public void InvokeEvent(T type) => baseEvent?.Invoke(type);
        public void AddListener(Action<T> listener) => baseEvent += listener;
        public void RemoveListener(Action<T> listener) => baseEvent -= listener;
    }

    // For events with no arguments (e.g., OnGameStart)
    public class GameEventController
    {
        public event Action baseEvent;

        public void InvokeEvent() => baseEvent?.Invoke();
        public void AddListener(Action listener) => baseEvent += listener;
        public void RemoveListener(Action listener) => baseEvent -= listener;
    }
    
    
    // Helper for 2-argument events
    public class GameEventController<T, U>
    {
        public event System.Action<T, U> baseEvent;
        public void InvokeEvent(T arg1, U arg2) => baseEvent?.Invoke(arg1, arg2);
        public void AddListener(System.Action<T, U> listener) => baseEvent += listener;
        public void RemoveListener(System.Action<T, U> listener) => baseEvent -= listener;
    }
    
}