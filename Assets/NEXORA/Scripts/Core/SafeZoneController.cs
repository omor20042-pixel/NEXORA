using UnityEngine;

namespace NEXORA.Core
{
    public class SafeZoneController : MonoBehaviour
    {
        public float currentRadius = 80f;
        public float minRadius = 12f;
        public float shrinkSpeed = 1.5f;
        public float damagePerSecond = 5f;

        void Update()
        {
            if (currentRadius > minRadius)
            {
                currentRadius = Mathf.Max(minRadius, currentRadius - shrinkSpeed * Time.deltaTime);
            }
        }

        public bool IsInsideZone(Vector3 worldPos)
        {
            Vector2 a = new Vector2(transform.position.x, transform.position.z);
            Vector2 b = new Vector2(worldPos.x, worldPos.z);
            return Vector2.Distance(a, b) <= currentRadius;
        }
    }
}
