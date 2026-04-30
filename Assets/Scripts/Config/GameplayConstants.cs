// METADATA file_path: Assets/Scripts/Config/GameplayConstants.cs
using UnityEngine;

namespace RocketBoost.Config
{
    [CreateAssetMenu(fileName = "GameplayConstants", menuName = "Rocket Boost/Config/Gameplay Constants")]
    public class GameplayConstants : ScriptableObject
    {
        [Header("Player Physics")]
        [Tooltip("Thrust force applied to the rocket")]
        [SerializeField] float thrustStrength = 100f;
        [Tooltip("Rotation speed of the rocket")]
        [SerializeField] float rotationStrength = 100f;

        [Header("Timing")]
        [Tooltip("Delay in seconds before loading a new level after crash/success")]
        [SerializeField] float levelLoadDelay = 2f;

        public float ThrustStrength => thrustStrength;
        public float RotationStrength => rotationStrength;
        public float LevelLoadDelay => levelLoadDelay;
    }
}
