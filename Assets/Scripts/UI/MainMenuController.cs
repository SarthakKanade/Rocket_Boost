// METADATA file_path: Assets/Scripts/UI/MainMenuController.cs
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using RocketBoost.Level;

namespace RocketBoost.UI
{
    /// <summary>
    /// Main menu showing all level cards with lock/unlock state and hover animation.
    /// </summary>
    [AddComponentMenu("RocketBoost/UI/Main Menu Controller")]
    public class MainMenuController : MonoBehaviour
    {
        [System.Serializable]
        public class LevelCardBinding
        {
            public string displayName;
            public string sceneName;
            public RectTransform cardRoot;
            public Button cardButton;
            public TextMeshProUGUI titleLabel;
            public TextMeshProUGUI statusLabel;
            public Image lockOverlay;
            public Image accentBar;
            public CanvasGroup canvasGroup;
        }

        [Header("Cards (in order: 0=first level)")]
        [SerializeField] private List<LevelCardBinding> cards = new List<LevelCardBinding>();

        [Header("Header")]
        [SerializeField] private CanvasGroup rootCanvasGroup;
        [SerializeField] private RectTransform titleRect;

        [Header("Buttons")]
        [SerializeField] private Button resetProgressButton;
        [SerializeField] private Button quitButton;

        [Header("Visuals")]
        [SerializeField] private Color unlockedAccent = new Color(0.25f, 0.8f, 1f, 1f);
        [SerializeField] private Color lockedAccent = new Color(0.4f, 0.4f, 0.45f, 1f);
        [SerializeField] private Color unlockedTextColor = Color.white;
        [SerializeField] private Color lockedTextColor = new Color(0.7f, 0.7f, 0.75f, 1f);

        [Header("Animation")]
        [SerializeField] private float entranceDuration = 0.5f;
        [SerializeField] private float perCardStagger = 0.12f;
        [SerializeField] private float hoverScale = 1.06f;
        [SerializeField] private float hoverDuration = 0.15f;

        private bool transitioning;

        private void Awake()
        {
            if (resetProgressButton != null)
                resetProgressButton.onClick.AddListener(OnResetProgressClicked);
            if (quitButton != null)
                quitButton.onClick.AddListener(OnQuitClicked);

            for (int i = 0; i < cards.Count; i++)
            {
                int captured = i;
                var card = cards[i];
                if (card.cardButton != null)
                {
                    card.cardButton.onClick.AddListener(() => OnCardClicked(captured));
                }
                AttachHover(card);
            }
        }

        private void OnDestroy()
        {
            if (resetProgressButton != null)
                resetProgressButton.onClick.RemoveListener(OnResetProgressClicked);
            if (quitButton != null)
                quitButton.onClick.RemoveListener(OnQuitClicked);
        }

        private IEnumerator Start()
        {
            ApplyLockState();

            if (rootCanvasGroup != null) rootCanvasGroup.alpha = 0f;
            yield return Fade(rootCanvasGroup, 0f, 1f, 0.35f);

            for (int i = 0; i < cards.Count; i++)
            {
                StartCoroutine(AnimateCardEntrance(cards[i], i * perCardStagger));
            }
        }

        private void ApplyLockState()
        {
            int highest = LevelProgressionService.HighestUnlockedIndex;

            for (int i = 0; i < cards.Count; i++)
            {
                var card = cards[i];
                bool unlocked = i <= highest;

                if (card.titleLabel != null)
                {
                    card.titleLabel.text = string.IsNullOrEmpty(card.displayName)
                        ? $"Level {i + 1}"
                        : card.displayName;
                    card.titleLabel.color = unlocked ? unlockedTextColor : lockedTextColor;
                }

                if (card.statusLabel != null)
                {
                    card.statusLabel.text = unlocked ? "READY" : "LOCKED";
                    card.statusLabel.color = unlocked ? unlockedAccent : lockedAccent;
                }

                if (card.lockOverlay != null)
                {
                    card.lockOverlay.gameObject.SetActive(!unlocked);
                }

                if (card.accentBar != null)
                {
                    card.accentBar.color = unlocked ? unlockedAccent : lockedAccent;
                }

                if (card.cardButton != null)
                {
                    card.cardButton.interactable = unlocked;
                }
            }
        }

        private void AttachHover(LevelCardBinding card)
        {
            if (card.cardRoot == null) return;

            var trigger = card.cardRoot.gameObject.GetComponent<EventTrigger>();
            if (trigger == null)
            {
                trigger = card.cardRoot.gameObject.AddComponent<EventTrigger>();
            }
            trigger.triggers.Clear();

            AddTrigger(trigger, EventTriggerType.PointerEnter, _ => StartCoroutine(ScaleTo(card.cardRoot, hoverScale, hoverDuration)));
            AddTrigger(trigger, EventTriggerType.PointerExit, _ => StartCoroutine(ScaleTo(card.cardRoot, 1f, hoverDuration)));
        }

        private static void AddTrigger(EventTrigger trigger, EventTriggerType type, System.Action<BaseEventData> callback)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(d => callback(d));
            trigger.triggers.Add(entry);
        }

        private IEnumerator ScaleTo(RectTransform rt, float target, float duration)
        {
            if (rt == null) yield break;
            Vector3 start = rt.localScale;
            Vector3 end = Vector3.one * target;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                rt.localScale = Vector3.Lerp(start, end, Mathf.Clamp01(t / duration));
                yield return null;
            }
            rt.localScale = end;
        }

        private IEnumerator AnimateCardEntrance(LevelCardBinding card, float delay)
        {
            if (card.cardRoot == null) yield break;
            if (card.canvasGroup != null) card.canvasGroup.alpha = 0f;
            Vector2 originalPos = card.cardRoot.anchoredPosition;
            card.cardRoot.anchoredPosition = originalPos + new Vector2(0, -60f);

            yield return new WaitForSeconds(delay);

            float duration = entranceDuration;
            float t = 0f;
            Vector2 startPos = card.cardRoot.anchoredPosition;
            while (t < duration)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / duration);
                float eased = 1f - Mathf.Pow(1f - p, 3f);
                card.cardRoot.anchoredPosition = Vector2.Lerp(startPos, originalPos, eased);
                if (card.canvasGroup != null) card.canvasGroup.alpha = eased;
                yield return null;
            }
            card.cardRoot.anchoredPosition = originalPos;
            if (card.canvasGroup != null) card.canvasGroup.alpha = 1f;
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

        private void OnCardClicked(int index)
        {
            if (transitioning) return;
            if (index < 0 || index >= cards.Count) return;
            if (!LevelProgressionService.IsUnlocked(index)) return;

            var card = cards[index];
            if (string.IsNullOrEmpty(card.sceneName)) return;

            transitioning = true;
            StartCoroutine(LoadSceneRoutine(card.sceneName));
        }

        private IEnumerator LoadSceneRoutine(string sceneName)
        {
            yield return Fade(rootCanvasGroup, 1f, 0f, 0.35f);
            SceneManager.LoadScene(sceneName);
        }

        private void OnResetProgressClicked()
        {
            LevelProgressionService.ResetProgress();
            ApplyLockState();
        }

        private void OnQuitClicked()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
    }
}
