namespace NetCombat
{
    namespace Core
    {
        public class EventBus
        {
            private static EventBus _inst = null;
            public static EventBus Instance
            {
                get
                {
                    if (_inst == null)
                    {
                        _inst = new EventBus();
                    }
                    return _inst;
                }
            }
            public event System.Action<string> OnSessionJoined;

            public void SessionJoined(string sessionName)
            {
                OnSessionJoined?.Invoke(sessionName);
            }
            public event System.Action<string> OnSessionNameInputted;
            public void SessionNameInputted(string sessionName)
            {
                OnSessionNameInputted?.Invoke(sessionName);
            }
        }
    }
}
