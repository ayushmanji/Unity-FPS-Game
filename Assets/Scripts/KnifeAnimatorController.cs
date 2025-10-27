using UnityEngine;

public class KnifeAnimatorController : MonoBehaviour
{
    public Animator animator;                // Drag Knife's Animator here
    public CharacterController controller;   // Drag Player's CharacterController here

    void Update()
    {
        // Get movement speed (ignore vertical velocity)
        float speed = new Vector3(controller.velocity.x, 0, controller.velocity.z).magnitude;
        animator.SetFloat("Speed", speed);

        // Play attack animation on left click
        if (Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger("Attack");
        }
    }
}
