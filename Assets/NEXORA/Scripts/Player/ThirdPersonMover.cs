using UnityEngine;

namespace NEXORA.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class ThirdPersonMover : MonoBehaviour
    {
        public float moveSpeed = 6.5f;
        public float jumpHeight = 1.4f;
        public float gravity = -20f;
        public Vector2 moveInput;
        public bool jumpRequested;

        private CharacterController controller;
        private Vector3 velocity;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        void Update()
        {
            float h = Mathf.Abs(moveInput.x) > 0.01f ? moveInput.x : Input.GetAxis("Horizontal");
            float v = Mathf.Abs(moveInput.y) > 0.01f ? moveInput.y : Input.GetAxis("Vertical");

            Vector3 dir = (transform.right * h + transform.forward * v);
            if (dir.sqrMagnitude > 1f) dir.Normalize();

            if (controller.isGrounded && velocity.y < 0f)
                velocity.y = -2f;

            controller.Move(dir * moveSpeed * Time.deltaTime);

            if ((jumpRequested || Input.GetButtonDown("Jump")) && controller.isGrounded)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
            jumpRequested = false;

            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }
    }
}
