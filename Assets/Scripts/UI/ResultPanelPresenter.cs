using UnityEngine;
using TMPro;
using UnityEngine.UI;
using RocketBoost.Features.Medals;
using RocketBoost.Features;

namespace RocketBoost.UI
{
    public class ResultPanelPresenter : MonoBehaviour
    {
        [Header("Toggles")]
        [SerializeField] private FeatureToggles featureToggles;

        [Header("Events")]
        [SerializeField] private LevelCompletedWithTimeEvent levelCompletedWithTimeEvent;

        [Header("UI Elements")]
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private TextMeshProUGUI currentTimeText;
        [SerializeField] private TextMeshProUGUI bestTimeText;
        [SerializeField] private TextMeshProUGUI medalText;
        [SerializeField] private Image medalImage;

        [Header("Config")]
        [SerializeField] private LevelMedalConfig medalConfig;

        [Header("Medal Visuals")]
        [SerializeField] private Color goldColor = new Color(1f, 0.84f, 0f);
        [SerializeField] private Color silverColor = new Color(0.75f, 0.75f, 0.75f);
        [SerializeField] private Color bronzeColor = new Color(0.8f, 0.5f, 0.2f);
        [SerializeField] private Color noneColor = Color.white;

        private void OnEnable()
        {
            if (levelCompletedWithTimeEvent != null)
            {
                levelCompletedWithTimeEvent.OnCompleted += ShowResult;
            }
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        private void OnDisable()
        {
            if (levelCompletedWithTimeEvent != null)
            {
                levelCompletedWithTimeEvent.OnCompleted -= ShowResult;
            }
        }

        private void ShowResult(float time)
        {
            if (featureToggles != null && !featureToggles.enableTimeMedals) return;
            if (panelRoot == null) return;

            panelRoot.SetActive(true);

            if (currentTimeText != null)
                currentTimeText.text = $"Time: {time:F2}s";

            if (medalConfig != null)
            {
                MedalType medal = medalConfig.GetMedalForTime(time);
                if (medalText != null)
                {
                    medalText.text = $"Medal: {medal}";
                    medalText.color = GetMedalColor(medal);
                }
                
                if (medalImage != null)
                {
                    medalImage.color = GetMedalColor(medal);
                }

                float bestTime = BestTimeStore.GetBestTime(medalConfig.levelId);
                if (bestTimeText != null)
                {
                    bestTimeText.text = $"Best: {bestTime:F2}s";
                }
            }
        }

        private Color GetMedalColor(MedalType medal)
        {
            return medal switch
            {
                MedalType.Gold => goldColor,
                MedalType.Silver => silverColor,
                MedalType.Bronze => bronzeColor,
                _ => noneColor
            };
        }
    }
}
