using UnityEngine;
using TMPro;

public class AmmoUI : MonoBehaviour
{
    public TextMeshProUGUI ammoText;
    public WeaponSwitcher weaponSwitcher;

    void Update()
    {
        // Get active weapon
        Transform activeWeapon = weaponSwitcher.transform.GetChild(weaponSwitcher.selectedWeapon);
        Weapon weapon = activeWeapon.GetComponent<Weapon>();

        // Display ammo depending on weapon type
        if (weapon.weaponType == Weapon.WeaponType.Melee)
        {
            ammoText.text = ""; // Hide ammo for melee
        }
        else
        {
            ammoText.text = "Ammo: " + weapon.currentAmmo + " / " + weapon.maxAmmo;
        }
    }
}
