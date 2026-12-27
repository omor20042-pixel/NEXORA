using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonMover : MonoBehaviour
{
    public float moveSpeed = 5f, gravity = -20f, rotationSpeed = 12f;
    CharacterController controller;
    float verticalVelocity;

    void Awake() { controller = GetComponent<CharacterController>(); }

    void Update()
    {
        Vector2 input = MobileControls.Move;
#if UNITY_EDITOR || UNITY_STANDALONE
        if (input.sqrMagnitude < 0.01f)
            input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
        Camera cam = Camera.main;
        Vector3 forward = cam ? cam.transform.forward : Vector3.forward;
        Vector3 right = cam ? cam.transform.right : Vector3.right;
        forward.y = 0f; right.y = 0f;
        forward.Normalize(); right.Normalize();
        Vector3 movement = forward * input.y + right * input.x;
        if (movement.sqrMagnitude > 1f) movement.Normalize();
        if (movement.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(movement), rotationSpeed * Time.deltaTime);
        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        controller.Move((movement * moveSpeed + Vector3.up * verticalVelocity) * Time.deltaTime);
    }
}