using System;
using Fusion;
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
            private EventBus()
            {

            }
            public event Action OnSessionJoined;
            public void SessionJoined()
            {
                OnSessionJoined?.Invoke();
            }

            public event Action<string> OnSessionNameInputted;
            public void SessionNameInputted(string sessionName)
            {
                OnSessionNameInputted?.Invoke(sessionName);
            }

            public event Action<string> OnSessionPasswordInputted;

            public void SessionPasswordInputted(string password)
            {
                OnSessionPasswordInputted?.Invoke(password);
            }

            public event Action<GameMode> OnGameStartRequested;

            public void RequestStartGame(GameMode mode)
            {
                OnGameStartRequested?.Invoke(mode);
            }
        }
    }
}
