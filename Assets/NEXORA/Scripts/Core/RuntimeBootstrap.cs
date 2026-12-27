using UnityEngine;
using NEXORA.Player;
using NEXORA.UI;

namespace NEXORA.Core
{
    public class RuntimeBootstrap : MonoBehaviour
    {
        public ThirdPersonMover mover;
        public FollowCamera followCamera;
        public WeaponController weapon;
        public MobileControls mobileControls;
        public PlayerHealth playerHealth;

        void Awake()
        {
            if (FindFirstObjectByType<MatchManager>() == null)
            {
                GameObject go = new GameObject("MatchManager");
                go.AddComponent<MatchManager>();
            }

            if (mobileControls != null)
            {
                if (mobileControls.mover == null) mobileControls.mover = mover;
                if (mobileControls.followCamera == null) mobileControls.followCamera = followCamera;
                if (mobileControls.weapon == null) mobileControls.weapon = weapon;
            }

            if (followCamera != null && mover != null && followCamera.target == null)
            {
                followCamera.target = mover.transform;
            }

            if (weapon != null && weapon.aimCamera == null && followCamera != null)
            {
                weapon.aimCamera = followCamera.GetComponent<Camera>();
            }

            if (playerHealth == null && mover != null)
            {
                playerHealth = mover.GetComponent<PlayerHealth>();
            }
        }
    }
}
