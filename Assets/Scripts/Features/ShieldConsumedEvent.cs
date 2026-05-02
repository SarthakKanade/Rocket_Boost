using UnityEngine;
using System;

namespace RocketBoost.Features
{
    [CreateAssetMenu(fileName = "ShieldConsumedEvent", menuName = "Rocket Boost/Events/Shield Consumed Event")]
    public class ShieldConsumedEvent : ScriptableObject
    {
        public event Action OnConsumed;
        public void Raise() => OnConsumed?.Invoke();
    }
}
