// METADATA file_path: Assets/Scripts/UI/GameplayHUDController.cs
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RocketBoost.Features;
using RocketBoost.Features.Heat;
using RocketBoost.Features.Shield;
using RocketBoost.Features.Medals;

namespace RocketBoost.UI
{
    /// <summary>
    /// Polished in-game HUD: heat bar with overheat warning, shield status, level timer.
    /// Auto-finds in-scene systems if not wired explicitly.
    /// </summary>
    [AddComponentMenu("RocketBoost/UI/Gameplay HUD Controller")]
    public class GameplayHUDController : MonoBehaviour
    {
        [Header("Toggles")]
        [SerializeField] private FeatureToggles featureToggles;

        [Header("Systems (auto-found if null)")]
        [SerializeField] private HeatSystem heatSystem;
        [SerializeField] private ShieldSystem shieldSystem;
        [SerializeField] private LevelTimer levelTimer;
        [SerializeField] private OverheatEvent overheatEvent;
        [SerializeField] private ShieldConsumedEvent shieldConsumedEvent;

        [Header("Roots")]
        [SerializeField] private CanvasGroup rootGroup;
        [SerializeField] private GameObject heatRoot;
        [SerializeField] private GameObject shieldRoot;
        [SerializeField] private GameObject timerRoot;

        [Header("Heat UI")]
        [SerializeField] private Slider heatSlider;
        [SerializeField] private Image heatFillImage;
        [SerializeField] private TextMeshProUGUI heatLabel;
        [SerializeField] private GameObject overheatWarning;
        [SerializeField] private CanvasGroup overheatWarningGroup;

        [SerializeField] private Color heatNormalColor = new Color(0.25f, 0.85f, 1f, 1f);
        [SerializeField] private Color heatOverdriveColor = new Color(1f, 0.75f, 0.1f, 1f);
        [SerializeField] private Color heatOverheatColor = new Color(1f, 0.25f, 0.25f, 1f);

        [Header("Shield UI")]
        [SerializeField] private Image shieldIcon;
        [SerializeField] private TextMeshProUGUI shieldLabel;
        [SerializeField] private Color shieldActiveColor = new Color(0.3f, 0.8f, 1f, 1f);
        [SerializeField] private Color shieldUsedColor = new Color(0.5f, 0.5f, 0.55f, 0.6f);

        [Header("Timer UI")]
        [SerializeField] private TextMeshProUGUI timerText;

        [Header("Animation")]
        [SerializeField] private float entranceDuration = 0.4f;

        private float warningPulseT;

        private void Awake()
        {
            // Auto-discover scene systems if not wired
            if (heatSystem == null) heatSystem = FindObjectOfType<HeatSystem>();
            if (shieldSystem == null) shieldSystem = FindObjectOfType<ShieldSystem>();
            if (levelTimer == null) levelTimer = FindObjectOfType<LevelTimer>();
        }

        private void OnEnable()
        {
            if (overheatEvent != null) overheatEvent.OnOverheatChanged += HandleOverheatChanged;
            if (shieldConsumedEvent != null) shieldConsumedEvent.OnConsumed += HandleShieldConsumed;
        }

        private void OnDisable()
        {
            if (overheatEvent != null) overheatEvent.OnOverheatChanged -= HandleOverheatChanged;
            if (shieldConsumedEvent != null) shieldConsumedEvent.OnConsumed -= HandleShieldConsumed;
        }

        private IEnumerator Start()
        {
            ApplyToggles();
            if (overheatWarning != null) overheatWarning.SetActive(false);
            if (rootGroup != null) rootGroup.alpha = 0f;

            float t = 0f;
            while (t < entranceDuration)
            {
                t += Time.deltaTime;
                if (rootGroup != null) rootGroup.alpha = Mathf.Clamp01(t / entranceDuration);
                yield return null;
            }
            if (rootGroup != null) rootGroup.alpha = 1f;
        }

        private void ApplyToggles()
        {
            bool heat = featureToggles == null || featureToggles.enableHeatOverdrive;
            bool shield = featureToggles == null || featureToggles.enableOneChargeShield;
            bool medals = featureToggles == null || featureToggles.enableTimeMedals;

            if (heatRoot != null) heatRoot.SetActive(heat && heatSystem != null);
            if (shieldRoot != null) shieldRoot.SetActive(shield && shieldSystem != null);
            if (timerRoot != null) timerRoot.SetActive(medals && levelTimer != null);
        }

        private void Update()
        {
            UpdateHeat();
            UpdateShield();
            UpdateTimer();
            UpdateWarningPulse();
        }

        private void UpdateHeat()
        {
            if (heatSystem == null || heatSlider == null) return;

            float t = Mathf.Clamp01(heatSystem.CurrentHeat / 100f);
            heatSlider.value = t;

            Color c;
            if (heatSystem.IsOverheated) c = heatOverheatColor;
            else if (heatSystem.IsInOverdrive) c = heatOverdriveColor;
            else c = heatNormalColor;

            if (heatFillImage != null) heatFillImage.color = c;
            if (heatLabel != null)
            {
                heatLabel.text = heatSystem.IsOverheated ? "OVERHEATED" : $"HEAT {Mathf.RoundToInt(t * 100)}%";
                heatLabel.color = c;
            }
        }

        private void UpdateShield()
        {
            if (shieldSystem == null) return;
            bool has = shieldSystem.HasShield;
            if (shieldIcon != null) shieldIcon.color = has ? shieldActiveColor : shieldUsedColor;
            if (shieldLabel != null) shieldLabel.text = has ? "SHIELD READY" : "SHIELD DOWN";
        }

        private void UpdateTimer()
        {
            if (levelTimer == null || timerText == null) return;
            float t = levelTimer.GetCurrentTime();
            int m = Mathf.FloorToInt(t / 60f);
            float s = t - m * 60f;
            timerText.text = $"{m:00}:{s:00.00}";
        }

        private void UpdateWarningPulse()
        {
            if (overheatWarning == null || !overheatWarning.activeSelf) return;
            warningPulseT += Time.deltaTime * 6f;
            if (overheatWarningGroup != null)
            {
                overheatWarningGroup.alpha = 0.4f + 0.6f * Mathf.Abs(Mathf.Sin(warningPulseT));
            }
        }

        private void HandleOverheatChanged(bool isOverheated)
        {
            if (overheatWarning != null) overheatWarning.SetActive(isOverheated);
            warningPulseT = 0f;
        }

        private void HandleShieldConsumed()
        {
            if (shieldIcon != null)
            {
                StopAllCoroutines();
                StartCoroutine(FlashShield());
            }
        }

        private IEnumerator FlashShield()
        {
            if (shieldIcon == null) yield break;
            Color start = shieldIcon.color;
            float t = 0f;
            while (t < 0.5f)
            {
                t += Time.deltaTime;
                float p = Mathf.PingPong(t * 6f, 1f);
                shieldIcon.color = Color.Lerp(start, Color.white, p);
                yield return null;
            }
            shieldIcon.color = shieldUsedColor;
        }
    }
}
