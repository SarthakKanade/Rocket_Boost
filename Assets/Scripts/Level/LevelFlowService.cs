// METADATA file_path: Assets/Scripts/Level/LevelFlowService.cs
using UnityEngine;
using UnityEngine.SceneManagement;
using RocketBoost.Core;
using RocketBoost.Player;
using RocketBoost.Config;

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

        private void Start()
        {
            if (gameplayConstants != null)
            {
                levelLoadDelay = gameplayConstants.LevelLoadDelay;
            }

            playerCrashedEvent.OnCrashed += OnPlayerCrashed;
            levelCompletedEvent.OnCompleted += OnLevelCompleted;
            levelRestartEvent.OnRestartRequested += OnRestartRequested;
            nextLevelEvent.OnNextLevelRequested += OnNextLevelRequested;
        }

        private void OnDestroy()
        {
            playerCrashedEvent.OnCrashed -= OnPlayerCrashed;
            levelCompletedEvent.OnCompleted -= OnLevelCompleted;
            levelRestartEvent.OnRestartRequested -= OnRestartRequested;
            nextLevelEvent.OnNextLevelRequested -= OnNextLevelRequested;
        }

        void OnPlayerCrashed()
        {
            stateMachine.TryTransition(GameState.Dying);
            audioSource.Stop();
            audioSource.PlayOneShot(crashSFX);
            crashParticles.Play();
            rocketController.DisableControl();
            Invoke(nameof(ReloadLevel), levelLoadDelay);
        }

        void OnLevelCompleted()
        {
            stateMachine.TryTransition(GameState.CompletingLevel);
            audioSource.Stop();
            audioSource.PlayOneShot(successSFX);
            successParticles.Play();
            rocketController.DisableControl();
            Invoke(nameof(LoadNextLevel), levelLoadDelay);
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
