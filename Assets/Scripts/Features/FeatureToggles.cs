using UnityEngine;

namespace RocketBoost.Features
{
    [CreateAssetMenu(fileName = "FeatureToggles", menuName = "Rocket Boost/Features/Feature Toggles")]
    public class FeatureToggles : ScriptableObject
    {
        [Header("Toggles")]
        [Tooltip("Enables the Heat/Overdrive mechanic for the thrusters.")]
        public bool enableHeatOverdrive = true;
        
        [Tooltip("Enables the Time Medal system (Bronze/Silver/Gold).")]
        public bool enableTimeMedals = true;
        
        [Tooltip("Enables the One-Charge Shield mechanic.")]
        public bool enableOneChargeShield = true;
        
        [Tooltip("Enables Gravity Pulse Zones in levels.")]
        public bool enableGravityZones = true;
    }
}
