// METADATA file_path: Assets/Scripts/Features/LevelOutcomeEvent.cs
using System;
using UnityEngine;

namespace RocketBoost.Features
{
    public enum LevelOutcome
    {
        Success,
        Failure
    }

    /// <summary>
    /// Raised when a level reaches an end-state (success or failure).
    /// UI listens to this to show the result panel; gameplay listens to it
    /// to halt input and physics. Decouples flow service from UI.
    /// </summary>
    [CreateAssetMenu(fileName = "LevelOutcomeEvent", menuName = "Rocket Boost/Events/Level Outcome Event")]
    public class LevelOutcomeEvent : ScriptableObject
    {
        public event Action<LevelOutcome, float> OnOutcome;

        public void Raise(LevelOutcome outcome, float elapsedTime)
        {
            OnOutcome?.Invoke(outcome, elapsedTime);
        }
    }
}
