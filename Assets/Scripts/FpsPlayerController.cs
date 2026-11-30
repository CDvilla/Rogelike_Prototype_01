using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Minimal first-person controller: WASD movement, mouse look, gravity and
/// CharacterController collisions. The cursor is locked while playing.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public sealed class FpsPlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0f)] private float moveSpeed = 5f;
    [SerializeField] private float gravity = -20f;
    [SerializeField, Min(0f)] private float jumpHeight = 1.2f;

    [Header("Look")]
    [SerializeField, Min(0f)] private float mouseSensitivity = 0.12f;
    [SerializeField, Range(1f, 89f)] private float maxPitch = 85f;
    [SerializeField] private Transform viewpoint;

    private CharacterController characterController;
    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction jumpAction;
    private float yaw;
    private float pitch;
    private float verticalSpeed;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();

        if (viewpoint == null)
        {
            Camera childCamera = GetComponentInChildren<Camera>(true);
            if (childCamera != null && childCamera.transform != transform)
            {
                viewpoint = childCamera.transform;
            }
        }

        if (viewpoint == null)
        {
            Debug.LogWarning("FpsPlayerController: assign a child camera to Viewpoint for mouse pitch.", this);
        }

        yaw = transform.eulerAngles.y;
        pitch = viewpoint != null ? NormalizeAngle(viewpoint.localEulerAngles.x) : 0f;

        moveAction = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        lookAction = new InputAction("Look", InputActionType.Value, "<Mouse>/delta", expectedControlType: "Vector2");
        jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
    }

    private void OnEnable()
    {
        moveAction.Enable();
        lookAction.Enable();
        jumpAction.Enable();
        SetCursorLocked(true);
    }

    private void OnDisable()
    {
        if (moveAction != null)
        {
            moveAction.Disable();
        }

        if (lookAction != null)
        {
            lookAction.Disable();
        }

        if (jumpAction != null)
        {
            jumpAction.Disable();
        }

        SetCursorLocked(false);
    }

    private void OnDestroy()
    {
        moveAction?.Dispose();
        lookAction?.Dispose();
        jumpAction?.Dispose();
    }

    private void Update()
    {
        UpdateCursorState();

        bool isPlaying = Cursor.lockState == CursorLockMode.Locked;
        if (isPlaying)
        {
            UpdateLook();
        }

        Vector2 input = isPlaying ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        bool jumpPressed = isPlaying && jumpAction.WasPressedThisFrame();
        ApplyMotion(input, jumpPressed);
    }

    private void UpdateCursorState()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            SetCursorLocked(false);
            return;
        }

        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
        {
            SetCursorLocked(true);
        }
    }

    private static void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    private void UpdateLook()
    {
        Vector2 delta = lookAction.ReadValue<Vector2>();
        yaw += delta.x * mouseSensitivity;
        pitch = Mathf.Clamp(pitch - delta.y * mouseSensitivity, -maxPitch, maxPitch);

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        if (viewpoint != null)
        {
            viewpoint.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }

    /// <summary>
    /// Moves the character from planar input and applies gravity and ground jump.
    /// </summary>
    private void ApplyMotion(Vector2 input, bool jumpPressed)
    {
        Vector3 direction = transform.right * input.x + transform.forward * input.y;
        if (direction.sqrMagnitude > 1f)
        {
            direction.Normalize();
        }

        if (characterController.isGrounded && verticalSpeed < 0f)
        {
            verticalSpeed = -2f;
        }

        if (jumpPressed && characterController.isGrounded && verticalSpeed <= 0f)
        {
            verticalSpeed = Mathf.Sqrt(2f * jumpHeight * -gravity);
        }

        verticalSpeed += gravity * Time.deltaTime;

        Vector3 velocity = direction * moveSpeed + Vector3.up * verticalSpeed;
        characterController.Move(velocity * Time.deltaTime);
    }

    private static float NormalizeAngle(float angle)
    {
        return angle > 180f ? angle - 360f : angle;
    }
}
