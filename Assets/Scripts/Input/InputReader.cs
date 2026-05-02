// METADATA file_path: Assets/Scripts/Input/InputReader.cs
using UnityEngine;
using UnityEngine.InputSystem;

namespace RocketBoost.Input
{
    public class InputReader : MonoBehaviour, IPlayerInput
    {
        [SerializeField] private InputActionAsset actionAsset;
        
        private InputAction thrustAction;
        private InputAction rotationAction;

        public bool IsThrusting => thrustAction != null && thrustAction.IsPressed();
public float RotationValue => rotationAction != null ? rotationAction.ReadValue<float>() : 0f;

        private void Awake()
        {
            if (actionAsset != null)
            {
                thrustAction = actionAsset.FindAction("Thrust");
                rotationAction = actionAsset.FindAction("Rotation");
            }
        }

        private void OnEnable()
        {
            thrustAction?.Enable();
            rotationAction?.Enable();
        }

        private void OnDisable()
        {
            thrustAction?.Disable();
            rotationAction?.Disable();
        }
    }
}
