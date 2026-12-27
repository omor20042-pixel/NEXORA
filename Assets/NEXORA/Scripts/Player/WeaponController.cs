using UnityEngine;
using NEXORA.Player;

namespace NEXORA.Player
{
    public class WeaponController : MonoBehaviour
    {
        public Camera aimCamera;
        public float range = 120f;
        public float damage = 25f;
        public float fireCooldown = 0.14f;
        public int magazineSize = 30;
        public LayerMask hitMask = ~0;

        private int ammo;
        private float nextShotTime;

        void Awake()
        {
            ammo = magazineSize;
            if (aimCamera == null) aimCamera = Camera.main;
        }

        public void TryFire()
        {
            if (Time.time < nextShotTime) return;
            if (ammo <= 0)
            {
                ammo = magazineSize;
                return;
            }

            nextShotTime = Time.time + fireCooldown;
            ammo--;

            if (aimCamera == null) return;
            Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            RaycastHit[] hits = Physics.RaycastAll(ray, range, hitMask, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (var hit in hits)
            {
                if (hit.transform.root == transform.root) continue; // নিজের কোলাইডার এড়িয়ে যাবে
                PlayerHealth hp = hit.collider.GetComponentInParent<PlayerHealth>();
                if (hp != null)
                {
                    hp.TakeDamage(damage);
                }
                break;
            }
        }
    }
}
