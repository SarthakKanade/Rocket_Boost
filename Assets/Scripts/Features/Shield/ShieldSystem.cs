using UnityEngine;
using RocketBoost.Features;

namespace RocketBoost.Features.Shield
{
    public class ShieldSystem : MonoBehaviour
    {
        [SerializeField] private FeatureToggles featureToggles;
        [SerializeField] private ShieldConsumedEvent shieldConsumedEvent;
        [SerializeField] private LevelStartedEvent levelStartedEvent;

        [SerializeField] private int maxCharges = 1;
        private int currentCharges;

        private void OnEnable()
        {
            if (levelStartedEvent != null) levelStartedEvent.OnStarted += ResetShield;
        }

        private void OnDisable()
        {
            if (levelStartedEvent != null) levelStartedEvent.OnStarted -= ResetShield;
        }

        private void Start()
        {
            ResetShield();
        }

        private void ResetShield()
        {
            if (featureToggles != null && !featureToggles.enableOneChargeShield)
            {
                currentCharges = 0;
                return;
            }
            currentCharges = maxCharges;
        }

        [SerializeField] private ParticleSystem shieldBreakVFX;

        public bool TryAbsorbHit()
        {
            if (featureToggles != null && !featureToggles.enableOneChargeShield) return false;

            if (currentCharges > 0)
            {
                currentCharges--;
                if (shieldConsumedEvent != null) shieldConsumedEvent.Raise();
                if (shieldBreakVFX != null) shieldBreakVFX.Play();
                return true;
            }
            return false;
        }

        public bool HasShield => currentCharges > 0;
    }
}
