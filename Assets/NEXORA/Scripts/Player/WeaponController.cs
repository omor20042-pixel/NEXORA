using UnityEngine;
using NEXORA.Core;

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

        public int CurrentAmmo { get; private set; }
        private float nextShotTime;

        void Awake()
        {
            CurrentAmmo = magazineSize;
            if (aimCamera == null) aimCamera = Camera.main;
        }

        public void Reload()
        {
            CurrentAmmo = magazineSize;
        }

        public void TryFire()
        {
            if (Time.time < nextShotTime) return;
            if (CurrentAmmo <= 0)
            {
                Reload();
                return;
            }

            nextShotTime = Time.time + fireCooldown;
            CurrentAmmo--;

            if (aimCamera == null) return;
            Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            RaycastHit[] hits = Physics.RaycastAll(ray, range, hitMask, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (var hit in hits)
            {
                if (hit.transform.root == transform.root) continue;

                TargetDummy dummy = hit.collider.GetComponentInParent<TargetDummy>();
                if (dummy != null)
                {
                    if (dummy.TakeDamage(damage) && MatchManager.Instance != null)
                        MatchManager.Instance.AddKill();
                    break;
                }

                PlayerHealth hp = hit.collider.GetComponentInParent<PlayerHealth>();
                if (hp != null)
                {
                    hp.TakeDamage(damage);
                    break;
                }

                break;
            }
        }
    }
}
