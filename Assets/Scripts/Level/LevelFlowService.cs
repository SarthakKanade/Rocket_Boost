// METADATA file_path: Assets/Scripts/Level/LevelFlowService.cs
using UnityEngine;
using UnityEngine.SceneManagement;
using RocketBoost.Core;
using RocketBoost.Player;
using RocketBoost.Config;
using RocketBoost.Features;

namespace RocketBoost.Level
{
    public class LevelFlowService : MonoBehaviour
    {
        [Header("Events")]
        [SerializeField] private PlayerCrashedEvent playerCrashedEvent;
        [SerializeField] private LevelCompletedEvent levelCompletedEvent;
        [SerializeField] private LevelRestartRequestedEvent levelRestartEvent;
        [SerializeField] private NextLevelRequestedEvent nextLevelEvent;

        [Header("State")]
        [SerializeField] private GameStateMachine stateMachine;

        [Header("Config")]
        [SerializeField] private GameplayConstants gameplayConstants;

        [Header("Player")]
        [SerializeField] private RocketController rocketController;

        [Header("Audio")]
        [SerializeField] private AudioClip successSFX;
        [SerializeField] private AudioClip crashSFX;
        [SerializeField] private AudioSource audioSource;

        [Header("Particles")]
        [SerializeField] private ParticleSystem successParticles;
        [SerializeField] private ParticleSystem crashParticles;

        float levelLoadDelay = 2f;

        [Header("Feature Events")]
        [SerializeField] private LevelStartedEvent levelStartedEvent;
        [SerializeField] private LevelOutcomeEvent levelOutcomeEvent;

        [Header("Flow")]
        [Tooltip("If true, the result UI controls retry/next via button events. If false, falls back to auto-reload after delay.")]
        [SerializeField] private bool useResultPanelFlow = true;

        private float levelStartTime;

        private void Start()
        {
            if (gameplayConstants != null)
            {
                levelLoadDelay = gameplayConstants.LevelLoadDelay;
            }

            if (playerCrashedEvent != null) playerCrashedEvent.OnCrashed += OnPlayerCrashed;
            if (levelCompletedEvent != null) levelCompletedEvent.OnCompleted += OnLevelCompleted;
            if (levelRestartEvent != null) levelRestartEvent.OnRestartRequested += OnRestartRequested;
            if (nextLevelEvent != null) nextLevelEvent.OnNextLevelRequested += OnNextLevelRequested;

            levelStartTime = Time.time;

            if (levelStartedEvent != null)
            {
                levelStartedEvent.Raise();
            }
        }

        private void OnDestroy()
        {
            if (playerCrashedEvent != null) playerCrashedEvent.OnCrashed -= OnPlayerCrashed;
            if (levelCompletedEvent != null) levelCompletedEvent.OnCompleted -= OnLevelCompleted;
            if (levelRestartEvent != null) levelRestartEvent.OnRestartRequested -= OnRestartRequested;
            if (nextLevelEvent != null) nextLevelEvent.OnNextLevelRequested -= OnNextLevelRequested;
        }

        void OnPlayerCrashed()
        {
            if (stateMachine != null) stateMachine.TryTransition(GameState.Dying);

            if (audioSource != null)
            {
                audioSource.Stop();
                if (crashSFX != null) audioSource.PlayOneShot(crashSFX);
            }
            if (crashParticles != null) crashParticles.Play();
            if (rocketController != null) rocketController.DisableControl();

            float elapsed = Time.time - levelStartTime;
            if (levelOutcomeEvent != null)
            {
                levelOutcomeEvent.Raise(LevelOutcome.Failure, elapsed);
            }

            if (!useResultPanelFlow)
            {
                Invoke(nameof(ReloadLevel), levelLoadDelay);
            }
        }

        void OnLevelCompleted()
        {
            if (stateMachine != null) stateMachine.TryTransition(GameState.CompletingLevel);

            if (audioSource != null)
            {
                audioSource.Stop();
                if (successSFX != null) audioSource.PlayOneShot(successSFX);
            }
            if (successParticles != null) successParticles.Play();
            if (rocketController != null) rocketController.DisableControl();

            float elapsed = Time.time - levelStartTime;
            if (levelOutcomeEvent != null)
            {
                levelOutcomeEvent.Raise(LevelOutcome.Success, elapsed);
            }

            if (!useResultPanelFlow)
            {
                Invoke(nameof(LoadNextLevel), levelLoadDelay);
            }
        }

        void OnRestartRequested()
        {
            ReloadLevel();
        }

        void OnNextLevelRequested()
        {
            LoadNextLevel();
        }

        void LoadNextLevel()
        {
            stateMachine.TryTransition(GameState.Loading);
            int currentScene = SceneManager.GetActiveScene().buildIndex;
            int nextScene = currentScene + 1;

            if (nextScene == SceneManager.sceneCountInBuildSettings)
            {
                nextScene = 0;
            }

            SceneManager.LoadScene(nextScene);
        }

        void ReloadLevel()
        {
            stateMachine.TryTransition(GameState.Loading);
            int currentScene = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentScene);
        }
    }
}
