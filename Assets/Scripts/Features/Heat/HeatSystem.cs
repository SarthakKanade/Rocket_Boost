using UnityEngine;
using RocketBoost.Features;

namespace RocketBoost.Features.Heat
{
    public class HeatSystem : MonoBehaviour
    {
        [SerializeField] private FeatureToggles featureToggles;
        [SerializeField] private HeatConfig config;
        [SerializeField] private OverheatEvent overheatEvent;

        private float currentHeat = 0f;
        private bool isOverheated = false;
        private float overheatTimer = 0f;

        public float CurrentHeat => currentHeat;
        public bool IsOverheated => isOverheated;
        public bool IsInOverdrive => config != null && currentHeat >= config.overdriveThreshold;

        public float ThrustMultiplier
        {
            get
            {
                if (isOverheated) return 0f;
                if (IsInOverdrive) return config.overdriveThrustMultiplier;
                return 1f;
            }
        }

        private void Update()
        {
            if (featureToggles != null && !featureToggles.enableHeatOverdrive)
            {
                currentHeat = 0f;
                isOverheated = false;
                return;
            }

            if (isOverheated)
            {
                overheatTimer -= Time.deltaTime;
                if (overheatTimer <= 0)
                {
                    isOverheated = false;
                    overheatEvent?.Raise(false);
                }
                // Continue cooling while overheated? Usually yes, or stay at max.
                currentHeat = Mathf.Max(0, currentHeat - config.heatCoolPerSecond * Time.deltaTime);
                return;
            }

            // Passive cooling if not thrusting (this will be called from RocketMotor or we check input here)
            // Better to have RocketMotor notify us or we check the input reader.
        }

        public void ProcessHeat(bool isThrusting)
        {
            if (featureToggles != null && !featureToggles.enableHeatOverdrive) return;
            if (isOverheated) return;

            if (isThrusting)
            {
                currentHeat += config.heatGainPerSecond * Time.deltaTime;
                if (currentHeat >= config.overheatThreshold)
                {
                    currentHeat = config.overheatThreshold;
                    isOverheated = true;
                    overheatTimer = config.overheatLockDuration;
                    overheatEvent?.Raise(true);
                }
            }
            else
            {
                currentHeat = Mathf.Max(0, currentHeat - config.heatCoolPerSecond * Time.deltaTime);
            }
        }
    }
}
