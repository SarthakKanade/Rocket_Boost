// METADATA file_path: Assets/Scripts/UI/ResultPanelController.cs
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using RocketBoost.Core;
using RocketBoost.Features;
using RocketBoost.Features.Medals;

namespace RocketBoost.UI
{
    /// <summary>
    /// Shows the level result panel on success or failure with medal evaluation,
    /// completion time, and retry / next / menu buttons.
    /// </summary>
    [AddComponentMenu("RocketBoost/UI/Result Panel Controller")]
    public class ResultPanelController : MonoBehaviour
    {
        [Header("Events")]
        [SerializeField] private LevelOutcomeEvent levelOutcomeEvent;
        [SerializeField] private LevelRestartRequestedEvent restartRequestedEvent;
        [SerializeField] private NextLevelRequestedEvent nextLevelRequestedEvent;

        [Header("Medal Config")]
        [SerializeField] private LevelMedalConfig medalConfig;

        [Header("Roots")]
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private CanvasGroup panelCanvasGroup;
        [SerializeField] private RectTransform panelRect;

        [Header("Header")]
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private Image headerAccent;

        [Header("Body")]
        [SerializeField] private TextMeshProUGUI timeText;
        [SerializeField] private TextMeshProUGUI bestTimeText;
        [SerializeField] private TextMeshProUGUI medalText;
        [SerializeField] private Image medalIcon;
        [SerializeField] private GameObject medalRow;

        [Header("Buttons")]
        [SerializeField] private Button retryButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button menuButton;

        [Header("Scene Names")]
        [SerializeField] private string mainMenuSceneName = "MainMenu";

        [Header("Visuals")]
        [SerializeField] private Color successColor = new Color(0.25f, 0.85f, 1f, 1f);
        [SerializeField] private Color failureColor = new Color(1f, 0.3f, 0.3f, 1f);
        [SerializeField] private Color goldColor = new Color(1f, 0.84f, 0.0f, 1f);
        [SerializeField] private Color silverColor = new Color(0.78f, 0.78f, 0.82f, 1f);
        [SerializeField] private Color bronzeColor = new Color(0.85f, 0.55f, 0.25f, 1f);
        [SerializeField] private Color noneColor = new Color(0.6f, 0.6f, 0.65f, 1f);

        [Header("Animation")]
        [SerializeField] private float appearDuration = 0.4f;

        private LevelOutcome lastOutcome;

        private void Awake()
        {
            if (retryButton != null) retryButton.onClick.AddListener(OnRetry);
            if (nextButton != null) nextButton.onClick.AddListener(OnNext);
            if (menuButton != null) menuButton.onClick.AddListener(OnMenu);
        }

        private void OnDestroy()
        {
            if (retryButton != null) retryButton.onClick.RemoveListener(OnRetry);
            if (nextButton != null) nextButton.onClick.RemoveListener(OnNext);
            if (menuButton != null) menuButton.onClick.RemoveListener(OnMenu);
        }

        private void OnEnable()
        {
            if (levelOutcomeEvent != null) levelOutcomeEvent.OnOutcome += HandleOutcome;
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        private void OnDisable()
        {
            if (levelOutcomeEvent != null) levelOutcomeEvent.OnOutcome -= HandleOutcome;
        }

        private void HandleOutcome(LevelOutcome outcome, float elapsed)
        {
            lastOutcome = outcome;
            StartCoroutine(ShowRoutine(outcome, elapsed));
        }

        private IEnumerator ShowRoutine(LevelOutcome outcome, float elapsed)
        {
            if (panelRoot == null) yield break;

            // Small delay so crash/success VFX is felt first.
            yield return new WaitForSeconds(0.6f);

            panelRoot.SetActive(true);
            if (panelCanvasGroup != null) panelCanvasGroup.alpha = 0f;
            if (panelRect != null) panelRect.localScale = Vector3.one * 0.85f;

            PopulateContent(outcome, elapsed);

            float t = 0f;
            Vector3 startScale = Vector3.one * 0.85f;
            Vector3 endScale = Vector3.one;
            while (t < appearDuration)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / appearDuration);
                float eased = 1f - Mathf.Pow(1f - p, 3f);
                if (panelCanvasGroup != null) panelCanvasGroup.alpha = eased;
                if (panelRect != null) panelRect.localScale = Vector3.Lerp(startScale, endScale, eased);
                yield return null;
            }
            if (panelCanvasGroup != null) panelCanvasGroup.alpha = 1f;
            if (panelRect != null) panelRect.localScale = endScale;
        }

        private void PopulateContent(LevelOutcome outcome, float elapsed)
        {
            bool success = outcome == LevelOutcome.Success;

            if (titleText != null)
            {
                titleText.text = success ? "LEVEL COMPLETE" : "MISSION FAILED";
                titleText.color = success ? successColor : failureColor;
            }
            if (headerAccent != null)
            {
                headerAccent.color = success ? successColor : failureColor;
            }

            if (timeText != null)
            {
                int m = Mathf.FloorToInt(elapsed / 60f);
                float s = elapsed - m * 60f;
                timeText.text = success ? $"Time: {m:00}:{s:00.00}" : $"Survived: {m:00}:{s:00.00}";
            }

            // Medal evaluation only for success and only if config provided.
            if (success && medalConfig != null)
            {
                if (medalRow != null) medalRow.SetActive(true);

                MedalType medal = medalConfig.GetMedalForTime(elapsed);
                if (medalText != null)
                {
                    medalText.text = $"{medal.ToString().ToUpper()} MEDAL";
                    medalText.color = ColorForMedal(medal);
                }
                if (medalIcon != null)
                {
                    medalIcon.color = ColorForMedal(medal);
                }

                float best = BestTimeStore.GetBestTime(medalConfig.levelId);
                if (bestTimeText != null)
                {
                    if (best > 0f)
                    {
                        int bm = Mathf.FloorToInt(best / 60f);
                        float bs = best - bm * 60f;
                        bestTimeText.text = $"Best: {bm:00}:{bs:00.00}";
                    }
                    else
                    {
                        bestTimeText.text = "Best: --:--.--";
                    }
                }
            }
            else
            {
                if (medalRow != null) medalRow.SetActive(false);
                if (bestTimeText != null) bestTimeText.text = string.Empty;
            }

            if (nextButton != null)
            {
                bool hasNext = SceneManager.GetActiveScene().buildIndex + 1 < SceneManager.sceneCountInBuildSettings;
                nextButton.gameObject.SetActive(success && hasNext);
            }
        }

        private Color ColorForMedal(MedalType medal)
        {
            switch (medal)
            {
                case MedalType.Gold: return goldColor;
                case MedalType.Silver: return silverColor;
                case MedalType.Bronze: return bronzeColor;
                default: return noneColor;
            }
        }

        private void OnRetry()
        {
            if (restartRequestedEvent != null)
            {
                restartRequestedEvent.Raise();
            }
            else
            {
                int idx = SceneManager.GetActiveScene().buildIndex;
                SceneManager.LoadScene(idx);
            }
        }

        private void OnNext()
        {
            if (nextLevelRequestedEvent != null)
            {
                nextLevelRequestedEvent.Raise();
            }
            else
            {
                int idx = SceneManager.GetActiveScene().buildIndex + 1;
                if (idx < SceneManager.sceneCountInBuildSettings)
                {
                    SceneManager.LoadScene(idx);
                }
            }
        }

        private void OnMenu()
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}
