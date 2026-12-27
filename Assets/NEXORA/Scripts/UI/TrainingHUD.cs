using UnityEngine;
using UnityEngine.UI;
using NEXORA.Core;
using NEXORA.Player;

namespace NEXORA.UI
{
    public class TrainingHUD : MonoBehaviour
    {
        public PlayerHealth playerHealth;
        public WeaponController weapon;
        public SafeZoneController safeZone;
        public Text statusText;

        void Update()
        {
            if (statusText == null) return;

            float hp = playerHealth != null ? playerHealth.currentHealth : 0f;
            int ammo = weapon != null ? weapon.CurrentAmmo : 0;
            int mag = weapon != null ? weapon.magazineSize : 30;
            float time = MatchManager.Instance != null ? MatchManager.Instance.remainingTime : 0f;
            int kills = MatchManager.Instance != null ? MatchManager.Instance.kills : 0;
            float zone = safeZone != null ? safeZone.currentRadius : 0f;

            statusText.text = $"HP: {hp:0} | Ammo: {ammo}/{mag} | Kills: {kills} | Zone: {zone:0}m | Time: {time:0}s";
        }
    }
}
