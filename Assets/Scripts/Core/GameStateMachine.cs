// METADATA file_path: Assets/Scripts/Core/GameStateMachine.cs
using UnityEngine;

namespace RocketBoost.Core
{
    public class GameStateMachine : MonoBehaviour
    {
        private GameState currentState = GameState.Boot;

        public event System.Action<GameState, GameState> OnStateChanged;

        public GameState CurrentState
        {
            get { return currentState; }
            private set { currentState = value; }
        }

        private void Awake()
        {
            if (FindObjectsOfType<GameStateMachine>().Length > 1)
            {
                Destroy(gameObject);
                return;
            }
            DontDestroyOnLoad(gameObject);
            CurrentState = GameState.Boot;
        }

        public bool TryTransition(GameState newState)
        {
            // Check if transition is valid
            bool isValid = IsValidTransition(currentState, newState);

            if (!isValid)
            {
                Debug.LogWarning($"Invalid state transition: {currentState} -> {newState}");
                return false;
            }

            // Perform transition
            GameState oldState = currentState;
            CurrentState = newState;
            OnStateChanged?.Invoke(oldState, newState);

            return true;
        }

        private bool IsValidTransition(GameState from, GameState to)
        {
            switch (from)
            {
                case GameState.Boot:
                    return to == GameState.Playing;

                case GameState.Playing:
                    return to == GameState.Dying || to == GameState.CompletingLevel || to == GameState.Paused;

                case GameState.Dying:
                    return to == GameState.Loading;

                case GameState.CompletingLevel:
                    return to == GameState.Loading;

                case GameState.Loading:
                    return to == GameState.Playing;

                case GameState.Paused:
                    return to == GameState.Playing;

                default:
                    return false;
            }
        }
    }
}
