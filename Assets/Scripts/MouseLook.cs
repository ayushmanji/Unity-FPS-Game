using UnityEngine;  // Import Unity's core engine features

/// <summary>
/// Simple, configurable mouse look for FPS camera.
/// Attach to the Player's Camera (local rotation only).
/// Locks and hides cursor by default.
/// </summary>
[RequireComponent(typeof(Camera))] // Makes sure this script is only attached if there's a Camera component
public class MouseLook : MonoBehaviour
{
    [Header("Mouse Look")] // Shows a nice header in the Inspector
    public float mouseSensitivity = 50f;   // Controls how fast the camera rotates with mouse
    public float verticalSmooth = 0.02f;   // Smoothness for vertical (pitch) rotation
    public float minPitch = -89f;          // Minimum angle to look down (prevents full flips)
    public float maxPitch = 89f;           // Maximum angle to look up

    float yaw;            // Rotation around Y axis (left/right)
    float pitch;          // Rotation around X axis (up/down)
    float pitchVelocity;  // Used for smoothing the pitch movement

    void Start()
    {
        // Get the starting rotation of the camera
        Vector3 rot = transform.localEulerAngles;
        yaw = rot.y;    // Initialize yaw (left/right) from current rotation
        pitch = rot.x;  // Initialize pitch (up/down) from current rotation

        // Lock and hide the cursor in the center of the screen (FPS style)
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Get raw mouse movement values (ignores smoothing Unity applies by default)
        float mouseX = Input.GetAxisRaw("Mouse X"); // Horizontal mouse movement
        float mouseY = Input.GetAxisRaw("Mouse Y"); // Vertical mouse movement

        // Adjust yaw based on horizontal mouse input
        yaw += mouseX * mouseSensitivity * Time.unscaledDeltaTime;

        // Adjust pitch based on vertical mouse input (inverted so moving mouse up = look up)
        pitch -= mouseY * mouseSensitivity * Time.unscaledDeltaTime;

        // Clamp pitch so you can’t rotate beyond straight up/down
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // Smooth the pitch movement to reduce jitter/stuttering
        float smoothPitch = Mathf.SmoothDampAngle(
            transform.localEulerAngles.x,  // Current X rotation
            pitch,                         // Target pitch
            ref pitchVelocity,             // Reference for smooth velocity
            verticalSmooth                 // How fast it smooths
        );

        // Apply final rotation to the camera
        transform.localEulerAngles = new Vector3(smoothPitch, yaw, 0f);
    }
}
