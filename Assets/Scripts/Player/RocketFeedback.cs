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
            if (audioSource != null && !audioSource.isPlaying)
            {
                if (mainEngineSFX != null)
                {
                    audioSource.PlayOneShot(mainEngineSFX);
                }
            }
            if (mainEngineParticles != null && !mainEngineParticles.isPlaying)
            {
                mainEngineParticles.Play();
            }
        }

        public void StopThrustFeedback()
        {
            if (audioSource != null) { audioSource.Stop(); }
            if (mainEngineParticles != null) { mainEngineParticles.Stop(); }
        }

        public void PlayRotationFeedback(float rotationInput)
        {
            if (rotationInput < 0f)
            {
                // Rotating right
                if (rightThrustParticles != null && !rightThrustParticles.isPlaying)
                {
                    if (leftThrustParticles != null) { leftThrustParticles.Stop(); }
                    if (rightThrustParticles != null) { rightThrustParticles.Play(); }
                }
            }
            else if (rotationInput > 0f)
            {
                // Rotating left
                if (leftThrustParticles != null && !leftThrustParticles.isPlaying)
                {
                    if (rightThrustParticles != null) { rightThrustParticles.Stop(); }
                    if (leftThrustParticles != null) { leftThrustParticles.Play(); }
                }
            }
            else
            {
                // No rotation input
                if (rightThrustParticles != null) { rightThrustParticles.Stop(); }
                if (leftThrustParticles != null) { leftThrustParticles.Stop(); }
            }
        }

        public void StopAllFeedback()
        {
            if (audioSource != null) { audioSource.Stop(); }
            if (mainEngineParticles != null) { mainEngineParticles.Stop(); }
            if (rightThrustParticles != null) { rightThrustParticles.Stop(); }
            if (leftThrustParticles != null) { leftThrustParticles.Stop(); }
        }
    }
}
