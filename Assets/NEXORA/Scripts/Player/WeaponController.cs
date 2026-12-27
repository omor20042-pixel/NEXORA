using UnityEngine;

public class WeaponController : MonoBehaviour
{
    public Camera aimCamera;
    public float range = 120f, damage = 25f, fireRate = 0.22f;
    public int magazineSize = 30, ammoInMagazine = 30, reserveAmmo = 120;
    public float reloadDuration = 1.55f;
    float nextShot, reloadEndsAt, normalFov = 65f;
    bool reloading;
    public bool IsScoped { get; private set; }
    public int AmmoInMagazine => ammoInMagazine;
    public int ReserveAmmo => reserveAmmo;

    void Update()
    {
        if (!aimCamera) aimCamera = Camera.main;
        bool wantsScope = MobileControls.Scope;
#if UNITY_EDITOR || UNITY_STANDALONE
        wantsScope |= Input.GetMouseButton(1);
        if (Input.GetKeyDown(KeyCode.R)) StartReload();
#endif
        IsScoped = wantsScope;
        if (aimCamera) aimCamera.fieldOfView = Mathf.Lerp(aimCamera.fieldOfView, IsScoped ?  thirtyFov : normalFov, 12f * Time.deltaTime);

        if (MobileControls.ConsumeReload()) StartReload();
        if (reloading && Time.time >= reloadEndsAt) FinishReload();

        bool fire = MobileControls.Fire;
#if UNITY_EDITOR || UNITY_STANDALONE
        fire |= Input.GetButton("Fire1");
#endif
        if (fire && !reloading && ammoInMagazine > 0 && Time.time >= nextShot)
        {
            nextShot = Time.time + fireRate;
            ammoInMagazine--;
            Shoot();
        }
        else if (fire && ammoInMagazine <= 0 && reserveAmmo > 0 && !reloading) StartReload();
    }

    const float thirtyFov = 38f;

    public void AddAmmo(int amount) { reserveAmmo = Mathf.Min(240, reserveAmmo + Mathf.Max(0, amount)); }
    public void StartReload()
    {
        if (reloading || ammoInMagazine >= magazineSize || reserveAmmo <= 0) return;
        reloading = true;
        reloadEndsAt = Time.time + reloadDuration;
    }
    void FinishReload()
    {
        int needed = magazineSize - ammoInMagazine;
        int loaded = Mathf.Min(needed, reserveAmmo);
        ammoInMagazine += loaded;
        reserveAmmo -= loaded;
        reloading = false;
    }
    void Shoot()
    {
        if (!aimCamera) return;
        RaycastHit[] hits = Physics.RaycastAll(aimCamera.transform.position, aimCamera.transform.forward, range);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        foreach (RaycastHit hit in hits)
        {
            Transform hitTransform = hit.collider.transform;
            if (hitTransform == transform || hitTransform.IsChildOf(transform)) continue;
            PlayerHealth health = hit.collider.GetComponentInParent<PlayerHealth>();
            if (health != null && health != GetComponent<PlayerHealth>()) health.TakeDamage(damage);
            Debug.DrawLine(aimCamera.transform.position, hit.point, Color.red, 0.35f);
            break;
        }
    }
}