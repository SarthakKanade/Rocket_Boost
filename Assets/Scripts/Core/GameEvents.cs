// METADATA file_path: Assets/Scripts/Core/GameEvents.cs
using UnityEngine;

namespace RocketBoost.Core
{
    [CreateAssetMenu(fileName = "PlayerCrashedEvent", menuName = "Rocket Boost/Events/Player Crashed Event")]
    public class PlayerCrashedEvent : ScriptableObject
    {
        public event System.Action OnCrashed;
        public void Raise() => OnCrashed?.Invoke();
    }

    [CreateAssetMenu(fileName = "LevelCompletedEvent", menuName = "Rocket Boost/Events/Level Completed Event")]
    public class LevelCompletedEvent : ScriptableObject
    {
        public event System.Action OnCompleted;
        public void Raise() => OnCompleted?.Invoke();
    }

    [CreateAssetMenu(fileName = "LevelRestartRequestedEvent", menuName = "Rocket Boost/Events/Level Restart Requested Event")]
    public class LevelRestartRequestedEvent : ScriptableObject
    {
        public event System.Action OnRestartRequested;
        public void Raise() => OnRestartRequested?.Invoke();
    }

    [CreateAssetMenu(fileName = "NextLevelRequestedEvent", menuName = "Rocket Boost/Events/Next Level Requested Event")]
    public class NextLevelRequestedEvent : ScriptableObject
    {
        public event System.Action OnNextLevelRequested;
        public void Raise() => OnNextLevelRequested?.Invoke();
    }
}
