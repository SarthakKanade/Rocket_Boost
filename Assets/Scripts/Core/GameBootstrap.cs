// METADATA file_path: Assets/Scripts/Core/GameBootstrap.cs
using UnityEngine;

namespace RocketBoost.Core
{
    /// <summary>Bootstraps the game session and transitions to Playing on load.</summary>
    [AddComponentMenu("RocketBoost/Game Bootstrap")]
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("Reference to the GameStateMachine. If null, will attempt to find it in the scene. Should be placed on a 'GameBootstrap' GameObject in every gameplay scene.")]
        private GameStateMachine stateMachine;

        private void Awake()
        {
            if (stateMachine == null)
            {
                stateMachine = FindObjectOfType<GameStateMachine>();
            }
        }

        private void Start()
        {
            if (stateMachine != null)
            {
                stateMachine.TryTransition(GameState.Playing);
            }
        }
    }
}
