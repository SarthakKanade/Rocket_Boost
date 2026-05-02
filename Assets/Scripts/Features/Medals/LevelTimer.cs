using UnityEngine;
using RocketBoost.Core;

namespace RocketBoost.Features.Medals
{
    public class LevelTimer : MonoBehaviour
    {
        [Header("Events")]
        [SerializeField] private LevelStartedEvent levelStartedEvent;
        [SerializeField] private LevelCompletedEvent levelCompletedEvent;
        [SerializeField] private LevelCompletedWithTimeEvent levelCompletedWithTimeEvent;

        private float startTime;
        private bool isRunning;
        private float finalTime;

        private void OnEnable()
        {
            if (levelStartedEvent != null) levelStartedEvent.OnStarted += StartTimer;
            if (levelCompletedEvent != null) levelCompletedEvent.OnCompleted += StopTimer;
        }

        private void OnDisable()
        {
            if (levelStartedEvent != null) levelStartedEvent.OnStarted -= StartTimer;
            if (levelCompletedEvent != null) levelCompletedEvent.OnCompleted -= StopTimer;
        }

        private void StartTimer()
        {
            startTime = Time.time;
            isRunning = true;
        }

        private void StopTimer()
        {
            if (!isRunning) return;
            
            finalTime = Time.time - startTime;
            isRunning = false;
            
            if (levelCompletedWithTimeEvent != null)
            {
                levelCompletedWithTimeEvent.Raise(finalTime);
            }
        }

        public float GetCurrentTime()
        {
            if (isRunning) return Time.time - startTime;
            return finalTime;
        }
    }
}
