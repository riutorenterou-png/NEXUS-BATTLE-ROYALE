using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class NexusPlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float sprintSpeed = 8f;
    public float jumpHeight = 1.5f;
    public float gravity = -20f;
    public Transform cameraTransform;
    CharacterController controller;
    Vector3 velocity;

    void Awake() { controller = GetComponent<CharacterController>(); }
    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 forward = cameraTransform ? cameraTransform.forward : transform.forward;
        Vector3 right = cameraTransform ? cameraTransform.right : transform.right;
        forward.y = 0; right.y = 0; forward.Normalize(); right.Normalize();
        Vector3 move = (forward * v + right * h).normalized;
        float speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : moveSpeed;
        controller.Move(move * speed * Time.deltaTime);
        if (move.sqrMagnitude > 0.01f) transform.forward = Vector3.Slerp(transform.forward, move, 12f * Time.deltaTime);
        if (controller.isGrounded && velocity.y < 0) velocity.y = -2f;
        if (controller.isGrounded && Input.GetButtonDown("Jump")) velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
