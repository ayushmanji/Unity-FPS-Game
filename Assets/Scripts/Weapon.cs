using UnityEngine;
using System.Collections;

public class Weapon : MonoBehaviour
{
    public enum WeaponType { Melee, Gun }

    [Header("Weapon Type")]
    public WeaponType weaponType = WeaponType.Gun;

    [Header("Weapon Settings")]
    public int maxAmmo = 30;
    public int currentAmmo;
    public float fireRate = 0.1f;
    public float reloadTime = 2f;
    public float damage = 25f;
    public float range = 100f;
    public float recoilForce = 2f;

    [Header("References")]
    public Camera fpsCamera;
    public Animator animator;
    public ParticleSystem muzzleFlash;
    public GameObject impactEffect;
    public Transform shootPoint;

    [Header("Sounds")]
    public AudioSource audioSource;
    public AudioClip shootClip;
    public AudioClip reloadClip;
    public AudioClip meleeClip;
    public AudioSource walkSound;

    private float nextFireTime = 0f;
    private bool isReloading = false;

    void Start()
    {
        if (weaponType == WeaponType.Gun)
            currentAmmo = maxAmmo;

        if (!animator)
            animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (isReloading) return;

        HandleWalkingSound();

        if (weaponType == WeaponType.Melee)
        {
            HandleMelee();
            return;
        }

        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
            Shoot();

        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < maxAmmo)
            StartCoroutine(Reload());
    }

    void Shoot()
    {
        if (currentAmmo <= 0)
        {
            Debug.Log("Out of ammo! Press R to reload.");
            return;
        }

        currentAmmo--;
        nextFireTime = Time.time + fireRate;

        animator.SetTrigger("Attack");
        if (muzzleFlash) muzzleFlash.Play();
        if (audioSource && shootClip) audioSource.PlayOneShot(shootClip);

        // Recoil (camera punch)
        fpsCamera.transform.localRotation *= Quaternion.Euler(-recoilForce, 0, 0);

        // Raycast from camera center
        Ray ray = fpsCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            Debug.Log("Hit: " + hit.collider.name);

            // Apply damage
            var enemy = hit.collider.GetComponent<EnemyHealth>();
            if (enemy != null)
                enemy.TakeDamage(damage);

            if (impactEffect)
                Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
        }
    }

    IEnumerator Reload()
    {
        isReloading = true;
        animator.SetTrigger("Reload");
        if (audioSource && reloadClip) audioSource.PlayOneShot(reloadClip);

        yield return new WaitForSeconds(reloadTime);

        currentAmmo = maxAmmo;
        isReloading = false;
    }

    void HandleMelee()
    {
        if (Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger("Attack");
            if (audioSource && meleeClip) audioSource.PlayOneShot(meleeClip);

            // Perform melee hit detection after a short delay (to sync with animation)
            StartCoroutine(MeleeHit());
        }
    }

    IEnumerator MeleeHit()
    {
        // small delay so hit syncs with animation impact (adjust as needed)
        yield return new WaitForSeconds(0.2f);

        Ray ray = fpsCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        if (Physics.Raycast(ray, out RaycastHit hit, 2f)) // 2f = melee range
        {
            Debug.Log("Melee Hit: " + hit.collider.name);

            // Try to damage enemy
            var enemy = hit.collider.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Debug.Log("Enemy took " + damage + " damage");
            }

            // Impact effect (optional)
            if (impactEffect)
                Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
        }
    }


    void HandleWalkingSound()
    {
        bool moving = Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0;
        if (!walkSound) return;

        if (moving && !walkSound.isPlaying)
        {
            walkSound.loop = true;
            walkSound.Play();
        }
        else if (!moving && walkSound.isPlaying)
        {
            walkSound.Stop();
        }
    }
}
