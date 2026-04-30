// METADATA file_path: Assets/Scripts/Input/InputReader.cs
using UnityEngine;
using UnityEngine.InputSystem;

namespace RocketBoost.Input
{
    public class InputReader : MonoBehaviour, IPlayerInput
    {
        [SerializeField] InputAction thrust;
        [SerializeField] InputAction rotation;

        public bool IsThrusting => thrust.IsPressed();
        public float RotationValue => rotation.ReadValue<float>();

        private void OnEnable()
        {
            thrust.Enable();
            rotation.Enable();
        }

        private void OnDisable()
        {
            thrust.Disable();
            rotation.Disable();
        }
    }
}
