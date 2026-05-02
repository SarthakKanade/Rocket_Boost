// METADATA file_path: Assets/Scripts/Player/RocketController.cs
using UnityEngine;
using RocketBoost.Input;

namespace RocketBoost.Player
{
    [RequireComponent(typeof(RocketMotor))]
    [RequireComponent(typeof(RocketFeedback))]
    public class RocketController : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private MonoBehaviour inputReaderBehaviour;
        private IPlayerInput inputReader;

        [Header("Components")]
        [SerializeField] private RocketMotor motor;
        [SerializeField] private RocketFeedback feedback;

        [Header("Features")]
        [SerializeField] private RocketBoost.Features.Heat.HeatSystem heatSystem;

        private void FixedUpdate()
        {
            if (inputReader == null || motor == null || feedback == null)
            {
                return;
            }

            if (heatSystem != null)
            {
                heatSystem.ProcessHeat(inputReader.IsThrusting);
            }
            ProcessThrust();
            ProcessRotation();
        }

        private void ProcessThrust()
        {
            if (inputReader.IsThrusting && (heatSystem == null || !heatSystem.IsOverheated))
            {
                motor.ApplyThrust(heatSystem != null ? heatSystem.ThrustMultiplier : 1f);
                feedback.PlayThrustFeedback();
            }
            else
            {
                feedback.StopThrustFeedback();
            }
        }

        private void ProcessRotation()
        {
            float rotationInput = inputReader.RotationValue;
            if (rotationInput < 0f)
            {
                motor.ApplyRotation(motor.RotationStrength);
            }
            else if (rotationInput > 0f)
            {
                motor.ApplyRotation(-motor.RotationStrength);
            }
            feedback.PlayRotationFeedback(rotationInput);
        }

        public void DisableControl()
        {
            enabled = false;
            if (feedback != null)
            {
                feedback.StopAllFeedback();
            }

            // Stop the rocket dead so it cannot continue to "float" or react to input/collisions.
            var rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = true;
            }

            // Disable any collider so further collision callbacks do not fire.
            foreach (var col in GetComponentsInChildren<Collider>())
            {
                col.enabled = false;
            }

            // Disable input so post-crash key presses don't register anywhere.
            var input = GetComponent<RocketBoost.Input.InputReader>();
            if (input != null)
            {
                input.enabled = false;
            }

            // Disable collision resolver explicitly to be defensive.
            var resolver = GetComponent<RocketBoost.Gameplay.CollisionResolver>();
            if (resolver != null)
            {
                resolver.enabled = false;
            }
        }

        private void OnValidate()
        {
            if (motor == null)
            {
                motor = GetComponent<RocketMotor>();
            }

            if (feedback == null)
            {
                feedback = GetComponent<RocketFeedback>();
            }
        }

        private void Reset()
        {
            inputReaderBehaviour = GetComponent<RocketBoost.Input.InputReader>();
            OnValidate();
        }

        private void Awake()
        {
            if (inputReaderBehaviour == null)
            {
                inputReaderBehaviour = GetComponent<RocketBoost.Input.InputReader>();
            }

            inputReader = inputReaderBehaviour as IPlayerInput;
            if (inputReader == null)
            {
                var fallback = GetComponent<RocketBoost.Input.InputReader>();
                if (fallback != null)
                {
                    inputReaderBehaviour = fallback;
                    inputReader = fallback;
                }
            }

            if (motor == null)
            {
                motor = GetComponent<RocketMotor>();
            }
            if (feedback == null)
            {
                feedback = GetComponent<RocketFeedback>();
            }
        }
    }
}
