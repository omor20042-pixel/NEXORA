using UnityEngine;

namespace NEXORA.Player
{
    public class TargetDummy : MonoBehaviour
    {
        public float maxHealth = 100f;
        public float respawnDelay = 2.5f;

        private float currentHealth;
        private Renderer[] renderers;
        private Collider[] colliders;

        void Awake()
        {
            currentHealth = maxHealth;
            renderers = GetComponentsInChildren<Renderer>();
            colliders = GetComponentsInChildren<Collider>();
        }

        public bool TakeDamage(float amount)
        {
            if (currentHealth <= 0f || amount <= 0f) return false;
            currentHealth -= amount;
            if (currentHealth <= 0f)
            {
                SetVisible(false);
                Invoke(nameof(Respawn), respawnDelay);
                return true;
            }
            return false;
        }

        void Respawn()
        {
            currentHealth = maxHealth;
            SetVisible(true);
        }

        void SetVisible(bool visible)
        {
            foreach (var r in renderers) r.enabled = visible;
            foreach (var c in colliders) c.enabled = visible;
        }
    }
}
