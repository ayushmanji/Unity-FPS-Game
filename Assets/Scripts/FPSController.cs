using UnityEngine;  // Import Unity Engine features

/// <summary>
/// FPS Controller using CharacterController.
/// - WASD movement relative to camera
/// - Smooth accel/decel
/// - Jumping with coyote + buffer
/// - Slow walk (Shift), crouch (Ctrl)
/// - Air control, gravity, slope handling
/// Attach to Player with CharacterController, assign Camera.
/// </summary>
[RequireComponent(typeof(CharacterController))] // Ensure there’s a CharacterController
public class FPSController : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera; // Reference to player’s camera (child object)

    [Header("Speeds")]
    public float moveSpeed = 6f;                 // Normal walk/run speed
    public float slowWalkMultiplier = 0.5f;      // Reduced speed when holding Shift
    public float crouchMultiplier = 0.45f;       // Reduced speed when crouched

    [Header("Acceleration")]
    public float accelTimeGrounded = 0.06f;      // How quickly we reach top speed on ground
    public float accelTimeAirborne = 0.2f;       // Slower control in air
    float velocityXSmooth;                       // Internal smoothing helper (X axis)
    float velocityZSmooth;                       // Internal smoothing helper (Z axis)

    [Header("Jumping")]
    public float jumpHeight = 1.6f;              // How high to jump
    public float gravityMultiplier = 1f;         // Multiplies Unity’s gravity
    public float coyoteTime = 0.12f;             // Extra time allowed after leaving ground
    public float jumpBufferTime = 0.12f;         // Accept jump input just before landing
    float gravity;                               // Calculated gravity force
    float verticalVelocity;                      // Y velocity
    float lastGroundedTime = -999f;              // Last time on ground
    float lastJumpPressTime = -999f;             // Last time jump button pressed

    [Header("Crouch")]
    public float standingHeight = 1.8f;          // Character standing height
    public float crouchedHeight = 1.0f;          // Character crouched height
    public float crouchTransitionSpeed = 8f;     // Smooth crouch speed
    public Vector3 cameraStandingLocalPos = new Vector3(0, 0.9f, 0);  // Camera pos standing
    public Vector3 cameraCrouchLocalPos = new Vector3(0, 0.45f, 0);   // Camera pos crouched
    public LayerMask headCheckLayers = ~0;       // What layers block standing up

    [Header("Air Control")]
    [Range(0f, 1f)]
    public float airControlPercent = 0.6f;       // How much control while in air

    [Header("Ground & Slope")]
    public float groundCheckDistance = 0.05f;    // Ground detection offset
    public float skinWidth = 0.02f;              // Small buffer for CharacterController

    CharacterController cc;                      // Reference to CharacterController

    // Internal state
    float currentHeight;                         // Current capsule height
    Vector3 currentCameraLocalPos;               // Current local camera position
    Vector3 velocity;                            // Full velocity (x, y, z)
    Transform camTransform;                      // Camera transform

    void Awake()
    {
        cc = GetComponent<CharacterController>(); // Get CharacterController
        if (playerCamera == null)
        {
            playerCamera = Camera.main;           // Auto-assign main camera if missing
        }
        camTransform = playerCamera.transform;    // Cache camera transform

        gravity = Physics.gravity.y * gravityMultiplier; // Custom gravity (negative)
        verticalVelocity = 0f;
        currentHeight = standingHeight;           // Start standing
        cc.height = standingHeight;               // Set collider height
        cc.center = new Vector3(0, standingHeight / 2f, 0); // Set collider center
        currentCameraLocalPos = cameraStandingLocalPos;      // Start cam pos
        camTransform.localPosition = currentCameraLocalPos;
    }

    void Update()
    {
        HandleInput();     // Check inputs (jump buffer, etc.)
        HandleMovement();  // Move the player
        HandleCrouch();    // Handle crouch transitions
    }

    void HandleInput()
    {
        // If Jump pressed → save the time (for buffering)
        if (Input.GetButtonDown("Jump"))
        {
            lastJumpPressTime = Time.time;
        }
    }

    void HandleMovement()
    {
        // Check if grounded (with CC built-in check)
        bool grounded = cc.isGrounded;
        if (grounded)
        {
            lastGroundedTime = Time.time;  // Remember last time on ground

            // Keep small downward force to stick to slopes
            if (verticalVelocity < 0f) verticalVelocity = -2f;
        }

        // WASD input
        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        input = Vector2.ClampMagnitude(input, 1f); // Prevent faster diagonal speed

        // Get camera’s forward & right (ignoring Y so movement stays flat)
        Transform referenceT = camTransform;
        Vector3 forward = referenceT.forward;
        Vector3 right = referenceT.right;
        forward.y = 0f; right.y = 0f;
        forward.Normalize(); right.Normalize();

        // Desired move direction
        Vector3 desiredMove = (right * input.x + forward * input.y).normalized;

        // Speed modifiers
        bool isCrouching = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
        bool slowWalk = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        float targetSpeed = moveSpeed;
        if (isCrouching) targetSpeed *= crouchMultiplier;
        else if (slowWalk) targetSpeed *= slowWalkMultiplier;

        // Acceleration smoothing (ground vs air)
        float accelTime = grounded ? accelTimeGrounded : accelTimeAirborne;
        float smoothTime = accelTime;
        if (!grounded) smoothTime = Mathf.Lerp(accelTime, accelTimeAirborne, 1f - airControlPercent);

        // Current horizontal velocity
        Vector3 horizontalVel = new Vector3(velocity.x, 0f, velocity.z);
        Vector3 targetHorizontal = desiredMove * targetSpeed;

        // Smoothly adjust velocity (per axis)
        float newX = Mathf.SmoothDamp(horizontalVel.x, targetHorizontal.x, ref velocityXSmooth, smoothTime);
        float newZ = Mathf.SmoothDamp(horizontalVel.z, targetHorizontal.z, ref velocityZSmooth, smoothTime);

        horizontalVel = new Vector3(newX, 0f, newZ);
        velocity.x = horizontalVel.x;
        velocity.z = horizontalVel.z;

        // Jump check (coyote time + jump buffer)
        bool tryJump = (Time.time - lastJumpPressTime) <= jumpBufferTime;
        bool canUseCoyote = (Time.time - lastGroundedTime) <= coyoteTime;

        if (tryJump && (grounded || canUseCoyote))
        {
            // Jump velocity formula: v = sqrt(2 * -gravity * height)
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            lastJumpPressTime = -999f; // Reset buffer
        }

        // Apply gravity every frame
        verticalVelocity += gravity * Time.deltaTime;

        // Apply vertical velocity
        velocity.y = verticalVelocity;

        // Move character
        Vector3 move = velocity * Time.deltaTime;
        CollisionFlags flags = cc.Move(move);

        // Stop upward velocity if we hit ceiling
        if ((flags & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
        {
            verticalVelocity = 0f;
        }
    }

    void HandleCrouch()
    {
        bool wantCrouch = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);

        float targetHeight = wantCrouch ? crouchedHeight : standingHeight;

        // If trying to stand → check headroom
        if (!wantCrouch && cc.height < standingHeight - 0.01f)
        {
            float radius = cc.radius * 0.9f;
            Vector3 headWorld = transform.position + Vector3.up * cc.height + Vector3.up * 0.05f;
            float checkDistance = standingHeight - cc.height;

            // SphereCast upwards to check for obstacles
            if (Physics.SphereCast(transform.position + Vector3.up * (cc.height / 2f),
                                   radius, Vector3.up, out RaycastHit hit,
                                   checkDistance + 0.01f, headCheckLayers,
                                   QueryTriggerInteraction.Ignore))
            {
                // Blocked → force crouch
                targetHeight = crouchedHeight;
            }
        }

        // Smoothly adjust controller height
        cc.height = Mathf.Lerp(cc.height, targetHeight, Time.deltaTime * crouchTransitionSpeed);
        cc.center = new Vector3(0f, cc.height / 2f, 0f);

        // Smoothly adjust camera position
        Vector3 targetCam = (cc.height <= (standingHeight + crouchedHeight) * 0.5f)
            ? cameraCrouchLocalPos
            : cameraStandingLocalPos;
        currentCameraLocalPos = Vector3.Lerp(currentCameraLocalPos, targetCam, Time.deltaTime * crouchTransitionSpeed);
        camTransform.localPosition = currentCameraLocalPos;
    }

    // Visual helper in Scene view
    void OnDrawGizmosSelected()
    {
        if (cc != null)
        {
            Gizmos.color = Color.cyan;
            Vector3 bottom = transform.position + Vector3.up * (cc.radius + skinWidth);
            Gizmos.DrawWireSphere(bottom, cc.radius); // Show ground check sphere
        }
    }
}
