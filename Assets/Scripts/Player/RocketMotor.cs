// METADATA file_path: Assets/Scripts/Player/RocketMotor.cs
using UnityEngine;
using RocketBoost.Config;

namespace RocketBoost.Player
{
    public class RocketMotor : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private GameplayConstants gameplayConstants;

        [Header("Physics (fallback if no config)")]
        [SerializeField] float thrustStrength = 100f;
        [SerializeField] float rotationStrength = 100f;

        public float RotationStrength => rotationStrength;

        Rigidbody rb;

        private void Start()
        {
            rb = GetComponent<Rigidbody>();
            if (gameplayConstants != null)
            {
                thrustStrength = gameplayConstants.ThrustStrength;
                rotationStrength = gameplayConstants.RotationStrength;
            }
        }

        public void ApplyThrust()
        {
            rb.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);
        }

        public void ApplyRotation(float rotationThisFrame)
        {
            rb.freezeRotation = true;
            transform.Rotate(Vector3.forward * rotationThisFrame * Time.fixedDeltaTime);
            rb.freezeRotation = false;
        }
    }
}
