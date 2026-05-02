using UnityEngine;

namespace RocketBoost.Features.Medals
{
    public class MedalEvaluator : MonoBehaviour
    {
        [SerializeField] private FeatureToggles featureToggles;
        [SerializeField] private LevelCompletedWithTimeEvent levelCompletedWithTimeEvent;
        [SerializeField] private LevelMedalConfig medalConfig;

        private void OnEnable()
        {
            if (levelCompletedWithTimeEvent != null)
            {
                levelCompletedWithTimeEvent.OnCompleted += HandleLevelCompleted;
            }
        }

        private void OnDisable()
        {
            if (levelCompletedWithTimeEvent != null)
            {
                levelCompletedWithTimeEvent.OnCompleted -= HandleLevelCompleted;
            }
        }

        private void HandleLevelCompleted(float time)
        {
            if (featureToggles != null && !featureToggles.enableTimeMedals) return;
            if (medalConfig == null) return;

            MedalType earnedMedal = medalConfig.GetMedalForTime(time);
            BestTimeStore.SaveBestResult(medalConfig.levelId, time, earnedMedal);
            
            Debug.Log($"Level Completed! Time: {time:F2}s, Medal: {earnedMedal}");
        }
    }
}
