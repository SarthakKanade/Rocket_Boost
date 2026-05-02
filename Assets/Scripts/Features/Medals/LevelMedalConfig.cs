using UnityEngine;

namespace RocketBoost.Features.Medals
{
    public enum MedalType
    {
        None,
        Bronze,
        Silver,
        Gold
    }

    [CreateAssetMenu(fileName = "LevelMedalConfig", menuName = "Rocket Boost/Features/Medals/Level Medal Config")]
    public class LevelMedalConfig : ScriptableObject
    {
        public string levelId;
        
        [Header("Time Thresholds (Seconds)")]
        [Tooltip("Time required to earn a Gold medal.")]
        public float goldTime = 30f;
        
        [Tooltip("Time required to earn a Silver medal.")]
        public float silverTime = 45f;
        
        [Tooltip("Time required to earn a Bronze medal.")]
        public float bronzeTime = 60f;

        public MedalType GetMedalForTime(float time)
        {
            if (time <= goldTime) return MedalType.Gold;
            if (time <= silverTime) return MedalType.Silver;
            if (time <= bronzeTime) return MedalType.Bronze;
            return MedalType.None;
        }
    }
}
