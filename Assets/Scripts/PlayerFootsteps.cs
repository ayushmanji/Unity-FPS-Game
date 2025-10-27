using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerFootsteps : MonoBehaviour
{
    public CharacterController controller;   // your player controller
    public AudioClip walkSound;
    public AudioClip runSound;

    [Range(0f, 1f)] public float volume = 0.6f;
    public float stepInterval = 0.5f;        // time between steps while walking
    public float runStepInterval = 0.35f;    // time between steps while running

    private AudioSource audioSource;
    private float stepTimer = 0f;

    void Start()
    {
        if (controller == null)
            controller = GetComponent<CharacterController>();

        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 2D sound
    }

    void Update()
    {
        if (!controller.isGrounded || controller.velocity.magnitude < 0.2f)
            return; // no sound if idle or airborne

        stepTimer -= Time.deltaTime;

        if (stepTimer <= 0f)
        {
            bool isRunning = Input.GetKey(KeyCode.LeftShift);
            AudioClip clip = isRunning ? runSound : walkSound;

            if (clip != null)
            {
                audioSource.PlayOneShot(clip, volume);
            }

            stepTimer = isRunning ? runStepInterval : stepInterval;
        }
    }
}
