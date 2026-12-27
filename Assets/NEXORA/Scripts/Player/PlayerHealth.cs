using UnityEngine;

namespace NEXORA.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        public float maxHealth = 100f;
        public float currentHealth;
        public Transform respawnPoint;

        void Awake()
        {
            currentHealth = maxHealth;
        }

        public void TakeDamage(float amount)
        {
            if (amount <= 0f || currentHealth <= 0f) return;
            currentHealth = Mathf.Max(0f, currentHealth - amount);
            if (currentHealth <= 0f)
            {
                Respawn();
            }
        }

        public void Respawn()
        {
            currentHealth = maxHealth;
            if (respawnPoint != null)
            {
                CharacterController cc = GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;
                transform.position = respawnPoint.position;
                if (cc != null) cc.enabled = true;
            }
        }
    }
}
