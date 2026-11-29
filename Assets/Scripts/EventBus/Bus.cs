namespace GameDevTV.RTS.EventBus
{
    // Global message board, one per event type.
    // Send:   Bus<SomeEvent>.Raise(new SomeEvent(...));
    // Listen: Bus<SomeEvent>.OnEvent += Handler;  (unsubscribe in OnDestroy with -=)
    public static class Bus<T> where T : IEvent
    {
        public delegate void Event(T args);
        public static event  Event OnEvent;
        public static void Raise(T evt)
        {
            OnEvent?.Invoke(evt);
        }
    }
}