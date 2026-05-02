using UnityEngine;
using System;

namespace RocketBoost.Features
{
    [CreateAssetMenu(fileName = "LevelCompletedWithTimeEvent", menuName = "Rocket Boost/Events/Level Completed With Time Event")]
    public class LevelCompletedWithTimeEvent : ScriptableObject
    {
        public event Action<float> OnCompleted;
        public void Raise(float time) => OnCompleted?.Invoke(time);
    }
}
