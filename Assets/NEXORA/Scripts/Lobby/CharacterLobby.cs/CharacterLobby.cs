using UnityEngine;
using UnityEngine.SceneManagement;
using NEXORA.Player;

namespace NEXORA.UI
{
    public class MobileControls : MonoBehaviour
    {
        public ThirdPersonMover mover;
        public FollowCamera followCamera;
        public WeaponController weapon;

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
    }
}
