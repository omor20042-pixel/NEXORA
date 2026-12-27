using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class NEXORASafeZone : MonoBehaviour
{
    public Transform target;
    public float startRadius = 44f;
    public float endRadius = 10f;
    public float shrinkDelay = 18f;
    public float shrinkDuration = 180f;
    public float damagePerTick = 5f;
    public float damageInterval = 1f;
    public float CurrentRadius { get; private set; }

    LineRenderer ring;
    float elapsed;
    float nextDamage;

    void Awake()
    {
        ring = GetComponent<LineRenderer>();
        ring.useWorldSpace = true;
        ring.loop = true;
        ring.positionCount = 65;
        ring.startWidth = 0.22f;
        ring.endWidth = 0.22f;
        Shader shader = Shader.Find("Sprites/Default");
        if (shader != null) ring.material = new Material(shader);
        ring.startColor = new Color(0.15f, 0.72f, 1f, 0.9f);
        ring.endColor = ring.startColor;
        CurrentRadius = startRadius;
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01((elapsed - shrinkDelay) / Mathf.Max(1f, shrinkDuration));
        CurrentRadius = Mathf.Lerp(startRadius, endRadius, progress);
        DrawRing();

        if (target == null || Time.time < nextDamage) return;
        Vector3 flatTarget = target.position;
        flatTarget.y = 0f;
        if (flatTarget.magnitude > CurrentRadius)
        {
            PlayerHealth health = target.GetComponent<PlayerHealth>();
            if (health != null) health.TakeDamage(damagePerTick);
            nextDamage = Time.time + damageInterval;
        }
    }

    void DrawRing()
    {
        for (int i = 0; i < ring.positionCount; i++)
        {
            float angle = (i / 64f) * Mathf.PI * 2f;
            ring.SetPosition(i, new Vector3(Mathf.Cos(angle) * CurrentRadius, 0.12f, Mathf.Sin(angle) * CurrentRadius));
        }
    }
}