using UnityEngine;

namespace RocketBoost.Features.Heat
{
    [CreateAssetMenu(fileName = "HeatConfig", menuName = "Rocket Boost/Features/Heat/Heat Config")]
    public class HeatConfig : ScriptableObject
    {
        public float heatGainPerSecond = 20f;
        public float heatCoolPerSecond = 15f;
        public float overdriveThreshold = 70f;
        public float overheatThreshold = 100f;
        public float overheatLockDuration = 1.5f;
public float overdriveThrustMultiplier = 1.1f;
    }
}
