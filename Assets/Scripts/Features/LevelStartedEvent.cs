using UnityEngine;
using System;

namespace RocketBoost.Features
{
    [CreateAssetMenu(fileName = "LevelStartedEvent", menuName = "Rocket Boost/Events/Level Started Event")]
    public class LevelStartedEvent : ScriptableObject
    {
        public event Action OnStarted;
        public void Raise() => OnStarted?.Invoke();
    }
}
