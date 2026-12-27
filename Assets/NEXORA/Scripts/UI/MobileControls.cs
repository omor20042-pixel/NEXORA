using UnityEngine;
using NEXORA.Player;

namespace NEXORA.UI
{
    public class MobileControls : MonoBehaviour
    {
        public ThirdPersonMover mover;
        public FollowCamera followCamera;
        public WeaponController weapon;
        public bool isFiringHeld;

        void Update()
        {
            if (isFiringHeld && weapon != null)
                weapon.TryFire();
        }

        public void SetMoveInput(Vector2 input)
        {
            if (mover != null) mover.moveInput = input;
        }

        public void DragCamera(Vector2 delta)
        {
            if (followCamera != null) followCamera.AddLookDelta(delta);
        }

        public void PressJump()
        {
            if (mover != null) mover.jumpRequested = true;
        }

        public void PressFire()
        {
            if (weapon != null) weapon.TryFire();
        }

        public void SetFiringHeld(bool held)
        {
            isFiringHeld = held;
        }

        public void PressReload()
        {
            if (weapon != null) weapon.Reload();
        }
    }
}
