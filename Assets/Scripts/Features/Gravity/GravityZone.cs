using UnityEngine;
using RocketBoost.Features;

namespace RocketBoost.Features.Gravity
{
    public enum GravityMode
    {
        Push,
        Pull,
        Pulse
    }

    public class GravityZone : MonoBehaviour
    {
        [SerializeField] private FeatureToggles featureToggles;

        [Header("Settings")]
        public GravityMode mode = GravityMode.Push;
        public float forceMagnitude = 500f;
        public Vector3 direction = Vector3.up;
        public Transform targetTransform;
        public float pulseInterval = 2f;
        public float maxInfluenceSpeed = 50f;

        private float pulseTimer = 0f;

        private void OnTriggerStay(Collider other)
        {
            if (featureToggles != null && !featureToggles.enableGravityZones) return;

            Rigidbody rb = other.attachedRigidbody;
            if (rb == null) return;

            // Optional: Limit influence to player only if desired
            // if (!other.CompareTag("Player")) return;

            Vector3 force = Vector3.zero;

            switch (mode)
            {
                case GravityMode.Push:
                    force = direction.normalized * forceMagnitude;
                    break;
                case GravityMode.Pull:
                    if (targetTransform != null)
                    {
                        Vector3 dirToTarget = (targetTransform.position - rb.position).normalized;
                        force = dirToTarget * forceMagnitude;
                    }
                    break;
                case GravityMode.Pulse:
                    pulseTimer += Time.deltaTime;
                    if (pulseTimer >= pulseInterval)
                    {
                        pulseTimer = 0f;
                        force = direction.normalized * forceMagnitude * 10f; // Stronger impulse
                        rb.AddForce(force, ForceMode.Impulse);
                        return; // Pulse uses impulse, no need for constant force this frame
                    }
                    break;
            }

            if (force != Vector3.zero)
            {
                if (rb.linearVelocity.magnitude < maxInfluenceSpeed)
                {
                    rb.AddForce(force * Time.deltaTime, ForceMode.Force);
                }
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = mode switch
            {
                GravityMode.Push => Color.yellow,
                GravityMode.Pull => Color.magenta,
                GravityMode.Pulse => Color.cyan,
                _ => Color.white
            };

            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                if (col is BoxCollider box)
                {
                    Gizmos.matrix = transform.localToWorldMatrix;
                    Gizmos.DrawWireCube(box.center, box.size);
                }
                else if (col is SphereCollider sphere)
                {
                    Gizmos.matrix = transform.localToWorldMatrix;
                    Gizmos.DrawWireSphere(sphere.center, sphere.radius);
                }
            }

            // Draw direction or target
            if (mode == GravityMode.Push || mode == GravityMode.Pulse)
            {
                Gizmos.DrawRay(transform.position, direction.normalized * 2f);
            }
            else if (mode == GravityMode.Pull && targetTransform != null)
            {
                Gizmos.DrawLine(transform.position, targetTransform.position);
            }
        }
    }
}
