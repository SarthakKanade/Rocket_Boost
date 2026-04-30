// METADATA file_path: Assets/Scripts/Player/RocketFeedback.cs
using UnityEngine;

namespace RocketBoost.Player
{
    public class RocketFeedback : MonoBehaviour
    {
        [Header("Audio")]
        [SerializeField] AudioClip mainEngineSFX;
        
        [Header("Particles")]
        [SerializeField] ParticleSystem mainEngineParticles;
        [SerializeField] ParticleSystem rightThrustParticles;
        [SerializeField] ParticleSystem leftThrustParticles;

        AudioSource audioSource;

        private void Start()
        {
            audioSource = GetComponent<AudioSource>();
        }

        public void PlayThrustFeedback()
        {
            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(mainEngineSFX);
            }
            if (!mainEngineParticles.isPlaying)
            {
                mainEngineParticles.Play();
            }
        }

        public void StopThrustFeedback()
        {
            audioSource.Stop();
            mainEngineParticles.Stop();
        }

        public void PlayRotationFeedback(float rotationInput)
        {
            if (rotationInput < 0f)
            {
                // Rotating right
                if (!rightThrustParticles.isPlaying)
                {
                    leftThrustParticles.Stop();
                    rightThrustParticles.Play();
                }
            }
            else if (rotationInput > 0f)
            {
                // Rotating left
                if (!leftThrustParticles.isPlaying)
                {
                    rightThrustParticles.Stop();
                    leftThrustParticles.Play();
                }
            }
            else
            {
                // No rotation input
                rightThrustParticles.Stop();
                leftThrustParticles.Stop();
            }
        }

        public void StopAllFeedback()
        {
            audioSource.Stop();
            mainEngineParticles.Stop();
            rightThrustParticles.Stop();
            leftThrustParticles.Stop();
        }
    }
}
