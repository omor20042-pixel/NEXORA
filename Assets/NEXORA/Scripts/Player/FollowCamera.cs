using UnityEngine;

namespace NEXORA.Player
{
    public class FollowCamera : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 2.2f, -4.5f);
        public float sensitivity = 0.25f;
        public float minPitch = -35f;
        public float maxPitch = 65f;

        private float yaw;
        private float pitch = 12f;

        public void AddLookDelta(Vector2 delta)
        {
            yaw += delta.x * sensitivity;
            pitch = Mathf.Clamp(pitch - delta.y * sensitivity, minPitch, maxPitch);
        }

        void LateUpdate()
        {
            if (target == null) return;

            target.rotation = Quaternion.Euler(0f, yaw, 0f);
            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 desiredPos = target.position + rot * offset;

            transform.position = Vector3.Lerp(transform.position, desiredPos, 15f * Time.deltaTime);
            transform.LookAt(target.position + Vector3.up * 1.4f);
        }
    }
}
