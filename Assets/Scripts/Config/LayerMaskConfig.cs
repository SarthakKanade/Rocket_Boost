// METADATA file_path: Assets/Scripts/Config/LayerMaskConfig.cs
using UnityEngine;

namespace RocketBoost.Config
{
    [CreateAssetMenu(fileName = "LayerMaskConfig", menuName = "Rocket Boost/Config/Layer Mask Config")]
    public class LayerMaskConfig : ScriptableObject
    {
        [Header("Collision Tags")]
        [Tooltip("Tag for friendly objects (no collision effect)")]
        public string friendlyTag = "Friendly";
        
        [Tooltip("Tag for finish/level-complete objects")]
        public string finishTag = "Finish";
    }
}
