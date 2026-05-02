// METADATA file_path: Assets/Scripts/Level/LevelCompletionRecorder.cs
using UnityEngine;
using UnityEngine.SceneManagement;
using RocketBoost.Features;

namespace RocketBoost.Level
{
    /// <summary>
    /// Listens for a successful LevelOutcomeEvent and unlocks the next level
    /// via LevelProgressionService. Place one of these in every gameplay scene.
    /// </summary>
    [AddComponentMenu("RocketBoost/Level Completion Recorder")]
    public class LevelCompletionRecorder : MonoBehaviour
    {
        [SerializeField] private LevelOutcomeEvent levelOutcomeEvent;

        [Tooltip("Optional explicit level index. If -1, the current scene's build index is used.")]
        [SerializeField] private int explicitLevelIndex = -1;

        [Tooltip("Offset subtracted from the build index when the level scenes do not start at index 0 in build settings (e.g. Splash=0, MainMenu=1, Tunnel=2 -> set to 2).")]
        [SerializeField] private int firstLevelBuildIndex = 2;

        private void OnEnable()
        {
            if (levelOutcomeEvent != null)
            {
                levelOutcomeEvent.OnOutcome += HandleOutcome;
            }
        }

        private void OnDisable()
        {
            if (levelOutcomeEvent != null)
            {
                levelOutcomeEvent.OnOutcome -= HandleOutcome;
            }
        }

        private void HandleOutcome(LevelOutcome outcome, float elapsed)
        {
            if (outcome != LevelOutcome.Success) return;

            int idx = explicitLevelIndex >= 0
                ? explicitLevelIndex
                : Mathf.Max(0, SceneManager.GetActiveScene().buildIndex - firstLevelBuildIndex);

            LevelProgressionService.MarkCompleted(idx);
        }
    }
}
