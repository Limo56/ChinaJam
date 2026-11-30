using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -19.62f;

    [Header("Camera Look")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float maxLookAngle = 85f;
    [SerializeField] private float lookSmoothTime = 0.03f; // Время сглаживания (0.02 - 0.05 оптимально)

    private PlayerInputActions inputActions;
    private CharacterController controller;

    private Vector3 velocity;
    private float xRotation = 0f;

    private Vector2 currentLookInput;
    private Vector2 lookInputVelocity;

    public float TotalHorizontalDistanceMoved { get; private set; }

    private void Awake()
    {
        inputActions = new PlayerInputActions();
        controller = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
        inputActions.Player.Jump.performed += OnJump;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        inputActions.Player.Jump.performed -= OnJump;
        inputActions.Player.Disable();
    }

    private void Update()
    {
        HandleMovement();
    }

    private void LateUpdate()
    {
        HandleLook();
    }

    private void HandleLook()
    {
        Vector2 targetLookInput = inputActions.Player.Look.ReadValue<Vector2>();

        // Плавное сглаживание входящего вектора мыши без зависимости от FPS
        currentLookInput = Vector2.SmoothDamp(
            currentLookInput,
            targetLookInput,
            ref lookInputVelocity,
            lookSmoothTime
        );

        float sens = mouseSensitivity * SettingsStore.Current.mouseSensitivity;
        float mouseX = currentLookInput.x * sens;
        float mouseY = currentLookInput.y * sens;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);
        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        transform.Rotate(Vector3.up * mouseX);
    }

    private void HandleMovement()
    {
        if (controller.isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }

        Vector2 moveInput = inputActions.Player.Move.ReadValue<Vector2>();
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        Vector3 positionBeforeMove = transform.position;
        controller.Move(move * (moveSpeed * Time.deltaTime));
        Vector3 horizontalMovement = transform.position - positionBeforeMove;
        horizontalMovement.y = 0f;
        TotalHorizontalDistanceMoved += horizontalMovement.magnitude;

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (GameFlow.Phase == GamePhase.Combat) return;

        if (controller.isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }
}
