// METADATA file_path: Assets/Scripts/Gameplay/CollisionResolver.cs
using UnityEngine;
using RocketBoost.Core;

namespace RocketBoost.Gameplay
{
    public class CollisionResolver : MonoBehaviour
    {
        [Header("Events")]
        [SerializeField] private PlayerCrashedEvent playerCrashedEvent;
        [SerializeField] private LevelCompletedEvent levelCompletedEvent;

        [Header("State")]
        [SerializeField] private GameStateMachine stateMachine;

        bool isCollidable = true;

        private void Update()
        {
            RespondToDebugKeys();
        }

        void RespondToDebugKeys()
        {
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard == null) { return; }

            if (keyboard.lKey.wasPressedThisFrame)
            {
                levelCompletedEvent?.Raise();
            }
            else if (keyboard.cKey.wasPressedThisFrame)
            {
                isCollidable = !isCollidable;
            }
        }

        [Header("Features")]
        [SerializeField] private RocketBoost.Features.Shield.ShieldSystem shieldSystem;

        private void OnCollisionEnter(Collision other)
        {
            if (!enabled) { return; }
            if (stateMachine == null || stateMachine.CurrentState != GameState.Playing) { return; }
            if (!isCollidable) { return; }

            switch (other.gameObject.tag)
            {
                case "Friendly":
                    Debug.Log("Everything is looking good!");
                    break;
                case "Finish":
                    levelCompletedEvent?.Raise();
                    break;
                default:
                    if (shieldSystem != null && shieldSystem.TryAbsorbHit())
                    {
                        Debug.Log("Shield absorbed the hit!");
                        // Optional: Play minor bounce or VFX here if needed, 
                        // but ShieldSystem can also handle VFX via event.
                    }
                    else
                    {
                        playerCrashedEvent?.Raise();
                    }
                    break;
            }
        }
}
}
