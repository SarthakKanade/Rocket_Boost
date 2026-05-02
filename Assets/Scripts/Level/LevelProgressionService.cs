// METADATA file_path: Assets/Scripts/Level/LevelProgressionService.cs
using UnityEngine;

namespace RocketBoost.Level
{
    /// <summary>
    /// Tracks which levels the player has unlocked.
    /// Persisted in PlayerPrefs (single int = highest unlocked index, 0-based).
    /// Level 0 (first level) is always unlocked.
    /// </summary>
    public static class LevelProgressionService
    {
        private const string HighestUnlockedKey = "RocketBoost_HighestUnlockedLevel";

        public static int HighestUnlockedIndex
        {
            get => Mathf.Max(0, PlayerPrefs.GetInt(HighestUnlockedKey, 0));
        }

        public static bool IsUnlocked(int levelIndex)
        {
            return levelIndex <= HighestUnlockedIndex;
        }

        /// <summary>
        /// Mark the level <paramref name="completedLevelIndex"/> as completed,
        /// which unlocks the next one (if any).
        /// </summary>
        public static void MarkCompleted(int completedLevelIndex)
        {
            int nextUnlocked = completedLevelIndex + 1;
            if (nextUnlocked > HighestUnlockedIndex)
            {
                PlayerPrefs.SetInt(HighestUnlockedKey, nextUnlocked);
                PlayerPrefs.Save();
            }
        }

        public static void ResetProgress()
        {
            PlayerPrefs.DeleteKey(HighestUnlockedKey);
            PlayerPrefs.Save();
        }
    }
}
