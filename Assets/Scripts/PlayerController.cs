using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public Transform playerCamera;
    public float walkSpeed = 4f;
    public float runSpeed = 7f;
    public float jumpHeight = 1.5f;
    public float mouseSensitivity = 0.12f;

    private CharacterController controller;
    private float verticalSpeed;
    private float cameraPitch;
    private float airborneSpeed;
    private const float Gravity = -20f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        airborneSpeed = walkSpeed;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;

        if (keyboard == null || mouse == null)
            return;

        // Escape releases the mouse; clicking resumes control.
        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (mouse.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        // Turn the player sideways and the camera up or down.
        Vector2 look = mouse.delta.ReadValue() * mouseSensitivity;
        transform.Rotate(0f, look.x, 0f);
        cameraPitch = Mathf.Clamp(cameraPitch - look.y, -85f, 85f);
        playerCamera.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);

        // Read both WASD and the arrow keys.
        float horizontal = 0f;
        float forward = 0f;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            horizontal -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            horizontal += 1f;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
            forward += 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
            forward -= 1f;

        // Prevent faster diagonal movement.
        Vector3 direction = transform.right * horizontal
                          + transform.forward * forward;
        direction = Vector3.ClampMagnitude(direction, 1f);

        bool running = keyboard.leftShiftKey.isPressed
                    || keyboard.rightShiftKey.isPressed;

        bool grounded = controller.isGrounded;

        // Only update walking/running speed while on the ground.
        if (grounded)
        {
            airborneSpeed = running ? runSpeed : walkSpeed;

            if (verticalSpeed < 0f)
                verticalSpeed = -2f;

            if (keyboard.spaceKey.wasPressedThisFrame)
                verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * Gravity);
        }

        // Keep the last grounded speed throughout the jump or fall.
        verticalSpeed += Gravity * Time.deltaTime;
        Vector3 velocity = direction * airborneSpeed;
        velocity.y = verticalSpeed;

        CollisionFlags collisions =
            controller.Move(velocity * Time.deltaTime);

        // Stop upward movement when hitting a ceiling.
        if ((collisions & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
            verticalSpeed = 0f;
    }
}