using UnityEngine;

public class NEXORALootPickup : MonoBehaviour
{
    public Transform player;
    public WeaponController weapon;
    public bool isMedkit;
    public float pickupDistance = 2.2f;
    bool collected;

    void Update()
    {
        if (collected || player == null) return;
        transform.Rotate(0f, 65f * Time.deltaTime, 0f, Space.World);
        Vector3 a = transform.position; a.y = 0f;
        Vector3 b = player.position; b.y = 0f;
        if (Vector3.Distance(a, b) > pickupDistance) return;

        if (isMedkit)
        {
            PlayerHealth health = player.GetComponent<PlayerHealth>();
            if (health == null || health.IsDead || health.health >= health.maxHealth) return;
            health.Heal(40f);
        }
        else
        {
            if (weapon == null) return;
            weapon.AddAmmo(30);
        }

        collected = true;
        Destroy(gameObject);
    }
}