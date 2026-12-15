using UnityEngine;

// Moves the player: walking, sprinting, gravity and footsteps
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour {
    [Header("Movement")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 7f;
    public float gravity = -20f;

    [Header("Footsteps")]
    [SerializeField] private float walkFootstepInterval = 0.55f;
    [SerializeField] private float sprintFootstepInterval = 0.35f;

    [Header("Sprint View")]
    [SerializeField] private float sprintFovBoost = 8f;
    [SerializeField] private float fovChangeSpeed = 8f;

    [Header("Head Bob")]
    [SerializeField] private float walkBobHeight = 0.035f;
    [SerializeField] private float sprintBobHeight = 0.06f;

    private Vector3 cameraStartPosition;
    private float bobTimer;
    private Camera playerCamera;
    private float normalFov;
    private CharacterController controller;
    private Vector3 verticalVelocity;
    private float footstepTimer;

    // Cache components and remember the camera's starting view
    private void Awake() {
        controller = GetComponent<CharacterController>();
        playerCamera = GetComponentInChildren<Camera>();

        if (playerCamera != null) {
            normalFov = playerCamera.fieldOfView;
            cameraStartPosition = playerCamera.transform.localPosition;
        }
    }

    // Read input and move the player every frame
    private void Update() {
        float horizontalInput =
            Input.GetAxisRaw("Horizontal");

        float verticalInput =
            Input.GetAxisRaw("Vertical");

        Vector3 inputDirection =
            new Vector3(
                horizontalInput,
                0f,
                verticalInput
            );

        inputDirection =
            Vector3.ClampMagnitude(
                inputDirection,
                1f
            );

        Vector3 movement =
            transform.right * inputDirection.x +
            transform.forward * inputDirection.z;

        bool isMoving =
            inputDirection.sqrMagnitude > 0.01f;

        bool isSprinting =
            Input.GetKey(KeyCode.LeftShift);

        float currentSpeed =
            isSprinting ? sprintSpeed : walkSpeed;

        controller.Move(
            movement *
            currentSpeed *
            Time.deltaTime
        );

        if (controller.isGrounded &&
            verticalVelocity.y < 0f) {
            verticalVelocity.y = -2f;
        }

        verticalVelocity.y +=
            gravity *
            Time.deltaTime;

        controller.Move(
            verticalVelocity *
            Time.deltaTime
        );

        HandleFootsteps(
            isMoving,
            isSprinting
        );

        UpdateSprintFov(isMoving && isSprinting);
        UpdateHeadBob(isMoving, isSprinting);
    }

    // Gentle camera bob in time with the footsteps (visual only)
    private void UpdateHeadBob(bool isMoving, bool isSprinting) {
        if (playerCamera == null) {
            return;
        }

        Vector3 targetPosition = cameraStartPosition;

        if (isMoving && controller.isGrounded) {
            float stepInterval = isSprinting ? sprintFootstepInterval : walkFootstepInterval;
            float bobHeight = isSprinting ? sprintBobHeight : walkBobHeight;

            bobTimer += Time.deltaTime * Mathf.PI / stepInterval;
            targetPosition.y += Mathf.Sin(bobTimer * 2f) * bobHeight * 0.5f;
        } else {
            bobTimer = 0f;
        }

        playerCamera.transform.localPosition = Vector3.Lerp(
            playerCamera.transform.localPosition,
            targetPosition,
            12f * Time.deltaTime
        );
    }

    // Widens the view a little while sprinting (visual only)
    private void UpdateSprintFov(bool sprinting) {
        if (playerCamera == null) {
            return;
        }

        float targetFov = sprinting ? normalFov + sprintFovBoost : normalFov;

        playerCamera.fieldOfView = Mathf.Lerp(
            playerCamera.fieldOfView,
            targetFov,
            fovChangeSpeed * Time.deltaTime
        );
    }

    // Play a footstep sound at a steady rhythm while moving
    private void HandleFootsteps(
        bool isMoving,
        bool isSprinting
    ) {
        if (!isMoving ||
            !controller.isGrounded) {
            footstepTimer = 0f;
            return;
        }

        float interval =
            isSprinting
                ? sprintFootstepInterval
                : walkFootstepInterval;

        footstepTimer += Time.deltaTime;

        if (footstepTimer < interval) {
            return;
        }

        footstepTimer = 0f;

        if (Audio.Instance != null) {
            Audio.Instance.PlayPlayerFootstep(
                transform
            );
        }
    }
}