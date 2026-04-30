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
            if (UnityEngine.InputSystem.Keyboard.current.lKey.wasPressedThisFrame)
            {
                levelCompletedEvent?.Raise();
            }
            else if (UnityEngine.InputSystem.Keyboard.current.cKey.wasPressedThisFrame)
            {
                isCollidable = !isCollidable;
            }
        }

        private void OnCollisionEnter(Collision other)
        {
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
                    playerCrashedEvent?.Raise();
                    break;
            }
        }
    }
}
