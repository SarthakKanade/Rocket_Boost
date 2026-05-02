using UnityEngine;
using System;

namespace RocketBoost.Features
{
    [CreateAssetMenu(fileName = "OverheatEvent", menuName = "Rocket Boost/Events/Overheat Event")]
    public class OverheatEvent : ScriptableObject
    {
        public event Action<bool> OnOverheatChanged; // true for started, false for ended
        public void Raise(bool isOverheating) => OnOverheatChanged?.Invoke(isOverheating);
    }
}
