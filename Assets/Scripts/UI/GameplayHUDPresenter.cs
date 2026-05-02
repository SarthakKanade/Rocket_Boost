using UnityEngine;
using TMPro;
using UnityEngine.UI;
using RocketBoost.Features.Heat;
using RocketBoost.Features.Shield;
using RocketBoost.Features.Medals;
using RocketBoost.Features;

namespace RocketBoost.UI
{
    public class GameplayHUDPresenter : MonoBehaviour
    {
        [Header("Toggles")]
        [SerializeField] private FeatureToggles featureToggles;

        [Header("Components")]
        [SerializeField] private HeatSystem heatSystem;
        [SerializeField] private ShieldSystem shieldSystem;
        [SerializeField] private LevelTimer levelTimer;

        [Header("Heat UI")]
        [SerializeField] private GameObject heatRoot;
        [SerializeField] private Slider heatSlider;
        [SerializeField] private Image heatFillImage;
        [SerializeField] private Color normalHeatColor = Color.cyan;
        [SerializeField] private Color overdriveHeatColor = Color.yellow;
        [SerializeField] private Color overheatColor = Color.red;

        [Header("Shield UI")]
        [SerializeField] private GameObject shieldRoot;
        [SerializeField] private Image shieldIcon;
        [SerializeField] private Color shieldActiveColor = Color.white;
        [SerializeField] private Color shieldUsedColor = new Color(1, 1, 1, 0.2f);

        [Header("Timer UI")]
        [SerializeField] private GameObject timerRoot;
        [SerializeField] private TextMeshProUGUI timerText;

        private void Start()
        {
            if (heatRoot != null) heatRoot.SetActive(featureToggles != null && featureToggles.enableHeatOverdrive);
            if (shieldRoot != null) shieldRoot.SetActive(featureToggles != null && featureToggles.enableOneChargeShield);
            if (timerRoot != null) timerRoot.SetActive(featureToggles != null && featureToggles.enableTimeMedals);
        }

        private void Update()
        {
            UpdateHeatUI();
            UpdateShieldUI();
            UpdateTimerUI();
        }

        private void UpdateHeatUI()
        {
            if (heatSystem == null || heatSlider == null) return;

            heatSlider.value = heatSystem.CurrentHeat / 100f; // Assuming 0-100 range

            if (heatSystem.IsOverheated)
            {
                heatFillImage.color = overheatColor;
            }
            else if (heatSystem.IsInOverdrive)
            {
                heatFillImage.color = overdriveHeatColor;
            }
            else
            {
                heatFillImage.color = normalHeatColor;
            }
        }

        private void UpdateShieldUI()
        {
            if (shieldSystem == null || shieldIcon == null) return;
            shieldIcon.color = shieldSystem.HasShield ? shieldActiveColor : shieldUsedColor;
        }

        private void UpdateTimerUI()
        {
            if (levelTimer == null || timerText == null) return;
            timerText.text = levelTimer.GetCurrentTime().ToString("F2");
        }
    }
}
