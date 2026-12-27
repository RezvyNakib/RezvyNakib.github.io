using UnityEngine;

namespace TruckSim
{
    /// <summary>
    /// Calculates collision damage from impact speed and reduces engine power accordingly.
    /// </summary>
    public class TruckDamage : MonoBehaviour
    {
        [Header("Damage")]
        public float maxHealth = 100f;
        public float currentHealth = 100f;
        [Tooltip("Impact speed (m/s) below which no damage is taken.")]
        public float safeImpactSpeed = 3f;
        public float damageMultiplier = 1.6f;

        public float PowerFactor => Mathf.Clamp(currentHealth / maxHealth, 0.35f, 1f);
        public float HealthPercent => currentHealth / Mathf.Max(1f, maxHealth);

        void OnCollisionEnter(Collision collision)
        {
            if (collision.relativeVelocity.magnitude < safeImpactSpeed) return;
            if (collision.collider.CompareTag("Road") || collision.collider.CompareTag("Ground")) return;

            float impact = (collision.relativeVelocity.magnitude - safeImpactSpeed) * damageMultiplier;
            currentHealth = Mathf.Max(0f, currentHealth - impact);
            Debug.Log($"[TruckDamage] Impact! -{impact:F1} health. Remaining: {currentHealth:F0}/{maxHealth}");
        }

        public void Repair(float amount)
        {
            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        }
    }
}
