using UnityEngine;

namespace RocketBoost.Features.Medals
{
    public static class BestTimeStore
    {
        private const string TimePrefix = "BestTime_";
        private const string MedalPrefix = "BestMedal_";

        public static void SaveBestResult(string levelId, float time, MedalType medal)
        {
            float currentBestTime = GetBestTime(levelId);
            if (time < currentBestTime || currentBestTime <= 0)
            {
                PlayerPrefs.SetFloat(TimePrefix + levelId, time);
            }

            MedalType currentBestMedal = GetBestMedal(levelId);
            if (medal > currentBestMedal)
            {
                PlayerPrefs.SetInt(MedalPrefix + levelId, (int)medal);
            }
            
            PlayerPrefs.Save();
        }

        public static float GetBestTime(string levelId)
        {
            return PlayerPrefs.GetFloat(TimePrefix + levelId, -1f);
        }

        public static MedalType GetBestMedal(string levelId)
        {
            return (MedalType)PlayerPrefs.GetInt(MedalPrefix + levelId, (int)MedalType.None);
        }
    }
}
