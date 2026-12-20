using System.Collections;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [Header("Player Reference")]
    public GameObject player;
    public Transform weaponHolder;

    [Header("Starting Weapon")]
    public WeaponData startWeapon;

    private GameObject currentWeapon;

    void Start()
    {
        if (player == null)
            player = GameObject.FindWithTag("Player");

        EquipWeapon(startWeapon);
    }

    public void EquipWeapon(WeaponData weaponData)
    {
        if (weaponData == null || weaponData.weaponPrefab == null)
        {
            Debug.LogError("WeaponData or its weaponPrefab is missing.");
            return;
        }

        if (currentWeapon != null)
            Destroy(currentWeapon);

        currentWeapon = Instantiate(weaponData.weaponPrefab, weaponHolder);

        Gun shoot = currentWeapon.GetComponentInChildren<Gun>();

        if (shoot != null)
        {
            // Keep the active Gun linked to the WeaponData selected by this manager.
            shoot.weaponData = weaponData;

            // Camera and movement references.
            shoot.fpsCam = Camera.main;
            if (player != null)
                shoot.playerMovement = player.GetComponent<PlayerMovement>();

            shoot.gunVisual = currentWeapon.GetComponentInChildren<GunVisual>();
            shoot.gunSound = currentWeapon.GetComponentInChildren<AudioSource>();

            // Weapon stats.
            shoot.damage = weaponData.damage;
            shoot.fireRate = weaponData.fireRate;
            shoot.range = weaponData.range;
            shoot.recoilAmount = weaponData.recoilAmount;

            // Visual effects.
            shoot.fleshHitEffect = weaponData.fleshHitEffect;
            shoot.generalHitEffect = weaponData.generalHitEffect;
            shoot.muzzleFlashPrefab = weaponData.muzzleFlashPrefab;

            if (weaponData.shootSound != null && shoot.gunSound != null)
                shoot.gunSound.clip = weaponData.shootSound;
        }
        else
        {
            Debug.LogError("Gun script NOT FOUND on " + weaponData.WeaponName);
        }
    }

    // Called only on the owning client after the server confirms a pickup.
    public bool AddAmmoToCurrentWeapon(int amount)
    {
        if (amount <= 0 || currentWeapon == null)
            return false;

        Gun gun = currentWeapon.GetComponentInChildren<Gun>();

        if (gun == null)
            return false;

        return gun.AddReserveAmmo(amount);
    }
}
