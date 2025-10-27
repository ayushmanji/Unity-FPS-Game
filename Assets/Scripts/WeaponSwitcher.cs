using UnityEngine;

public class WeaponSwitcher : MonoBehaviour
{
    public int selectedWeapon = 0;
    public CharacterController playerController;
    private Animator currentAnimator;

    void Start()
    {
        SelectWeapon();
    }

    void Update()
    {
        int prevSelected = selectedWeapon;

        // Scroll or number key switch
        if (Input.GetAxis("Mouse ScrollWheel") > 0f)
            selectedWeapon++;
        if (Input.GetAxis("Mouse ScrollWheel") < 0f)
            selectedWeapon--;
        if (Input.GetKeyDown(KeyCode.Alpha1)) selectedWeapon = 0;
        if (Input.GetKeyDown(KeyCode.Alpha2)) selectedWeapon = 1;
        if (Input.GetKeyDown(KeyCode.Alpha3)) selectedWeapon = 2;

        if (selectedWeapon < 0) selectedWeapon = transform.childCount - 1;
        if (selectedWeapon >= transform.childCount) selectedWeapon = 0;

        if (prevSelected != selectedWeapon)
            SelectWeapon();

        // Update movement animation
        if (currentAnimator != null)
        {
            float speed = new Vector3(playerController.velocity.x, 0, playerController.velocity.z).magnitude;
            currentAnimator.SetFloat("Speed", speed);
        }
    }

    void SelectWeapon()
    {
        int i = 0;
        foreach (Transform weapon in transform)
        {
            bool active = (i == selectedWeapon);
            weapon.gameObject.SetActive(active);

            if (active)
                currentAnimator = weapon.GetComponent<Animator>();

            i++;
        }
    }
}
