using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float health = 100f;
    public bool IsDead => health <= 0f;

    public void TakeDamage(float amount)
    {
        if (IsDead) return;
        health = Mathf.Max(0f, health - Mathf.Max(0f, amount));
        if (IsDead) Debug.Log("NEXORA: " + gameObject.name + " eliminated.");
    }

    public void Heal(float amount)
    {
        if (IsDead) return;
        health = Mathf.Min(maxHealth, health + Mathf.Max(0f, amount));
    }
}