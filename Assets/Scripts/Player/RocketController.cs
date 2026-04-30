// METADATA file_path: Assets/Scripts/Player/RocketController.cs
using UnityEngine;
using RocketBoost.Input;

namespace RocketBoost.Player
{
    public class RocketController : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private MonoBehaviour inputReaderBehaviour;
        private IPlayerInput inputReader;

        [Header("Components")]
        [SerializeField] private RocketMotor motor;
        [SerializeField] private RocketFeedback feedback;

        private void Awake()
        {
            inputReader = (IPlayerInput)inputReaderBehaviour;
        }

        private void FixedUpdate()
        {
            ProcessThrust();
            ProcessRotation();
        }

        private void ProcessThrust()
        {
            if (inputReader.IsThrusting)
            {
                motor.ApplyThrust();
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
            feedback.StopAllFeedback();
        }
    }
}
