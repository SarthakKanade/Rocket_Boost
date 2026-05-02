// METADATA file_path: Assets/Scripts/UI/SplashScreenController.cs
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace RocketBoost.UI
{
    /// <summary>
    /// Drives the splash screen: animated entrance, title pulsing,
    /// and "Start" button that loads the main menu.
    /// </summary>
    [AddComponentMenu("RocketBoost/UI/Splash Screen Controller")]
    public class SplashScreenController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CanvasGroup rootCanvasGroup;
        [SerializeField] private RectTransform titleRect;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI subtitleText;
        [SerializeField] private RectTransform startButtonRect;
        [SerializeField] private Button startButton;

        [Header("Scene Names")]
        [SerializeField] private string mainMenuSceneName = "MainMenu";

        [Header("Animation")]
        [SerializeField] private float fadeInDuration = 0.6f;
        [SerializeField] private float titleSlideDuration = 0.7f;
        [SerializeField] private float buttonAppearDelay = 0.9f;
        [SerializeField] private float titlePulseAmount = 0.04f;
        [SerializeField] private float titlePulseSpeed = 1.5f;

        private Vector3 titleStartScale;
        private bool transitioning;

        private void Awake()
        {
            if (startButton != null)
            {
                startButton.onClick.AddListener(OnStartClicked);
            }
        }

        private void OnDestroy()
        {
            if (startButton != null)
            {
                startButton.onClick.RemoveListener(OnStartClicked);
            }
        }

        private IEnumerator Start()
        {
            if (rootCanvasGroup != null)
            {
                rootCanvasGroup.alpha = 0f;
            }
            if (titleRect != null)
            {
                titleStartScale = titleRect.localScale;
                titleRect.localScale = titleStartScale * 0.7f;
                titleRect.anchoredPosition += new Vector2(0, 80f);
            }
            if (startButtonRect != null)
            {
                var cg = startButtonRect.GetComponent<CanvasGroup>();
                if (cg != null) cg.alpha = 0f;
                startButtonRect.localScale = Vector3.one * 0.8f;
            }

            yield return Fade(rootCanvasGroup, 0f, 1f, fadeInDuration);
            yield return AnimateTitleEntrance();
            yield return new WaitForSeconds(buttonAppearDelay - titleSlideDuration);
            yield return AnimateButtonAppear();
        }

        private void Update()
        {
            // Subtle title pulsing
            if (titleRect != null && !transitioning)
            {
                float pulse = 1f + Mathf.Sin(Time.time * titlePulseSpeed) * titlePulseAmount;
                titleRect.localScale = titleStartScale * pulse;
            }
        }

        private IEnumerator AnimateTitleEntrance()
        {
            if (titleRect == null) yield break;

            Vector2 endPos = titleRect.anchoredPosition - new Vector2(0, 80f);
            Vector2 startPos = titleRect.anchoredPosition;
            Vector3 endScale = titleStartScale;
            Vector3 startScale = titleRect.localScale;

            float t = 0f;
            while (t < titleSlideDuration)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / titleSlideDuration);
                float eased = 1f - Mathf.Pow(1f - p, 3f); // ease-out cubic
                titleRect.anchoredPosition = Vector2.Lerp(startPos, endPos, eased);
                titleRect.localScale = Vector3.Lerp(startScale, endScale, eased);
                yield return null;
            }
            titleRect.anchoredPosition = endPos;
            titleRect.localScale = endScale;
        }

        private IEnumerator AnimateButtonAppear()
        {
            if (startButtonRect == null) yield break;
            var cg = startButtonRect.GetComponent<CanvasGroup>();
            float duration = 0.35f;
            float t = 0f;
            Vector3 endScale = Vector3.one;
            Vector3 startScale = Vector3.one * 0.8f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / duration);
                float eased = 1f - Mathf.Pow(1f - p, 2f);
                if (cg != null) cg.alpha = eased;
                startButtonRect.localScale = Vector3.Lerp(startScale, endScale, eased);
                yield return null;
            }
            if (cg != null) cg.alpha = 1f;
            startButtonRect.localScale = endScale;
        }

        private static IEnumerator Fade(CanvasGroup cg, float from, float to, float duration)
        {
            if (cg == null) yield break;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                cg.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(t / duration));
                yield return null;
            }
            cg.alpha = to;
        }

        private void OnStartClicked()
        {
            if (transitioning) return;
            transitioning = true;
            StartCoroutine(LoadMenuRoutine());
        }

        private IEnumerator LoadMenuRoutine()
        {
            yield return Fade(rootCanvasGroup, 1f, 0f, 0.4f);
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}
