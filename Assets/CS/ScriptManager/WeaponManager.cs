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
        if (currentWeapon != null)
        {
            Destroy(currentWeapon);
        }

        currentWeapon = Instantiate(weaponData.weaponPrefab, weaponHolder);

        Gun shoot = currentWeapon.GetComponentInChildren<Gun>();

        if (shoot != null)
        {
            // إعدادات الكاميرا والحركة
            shoot.fpsCam = Camera.main;
            shoot.playerMovement = player.GetComponent<PlayerMovement>();
            shoot.gunVisual = currentWeapon.GetComponentInChildren<GunVisual>();
            shoot.gunSound = currentWeapon.GetComponentInChildren<AudioSource>();

            // نقل بيانات الـ Stats
            shoot.damage = weaponData.damage;
            shoot.fireRate = weaponData.fireRate;
            shoot.range = weaponData.range;
            shoot.recoilAmount = weaponData.recoilAmount;

            // ✅ نقل التأثيرات البصرية الجديدة من الـ Scriptable Object إلى السلاح
            shoot.fleshHitEffect = weaponData.fleshHitEffect;
            shoot.generalHitEffect = weaponData.generalHitEffect;
            shoot.muzzleFlashPrefab = weaponData.muzzleFlashPrefab;

            // ملاحظة: الـ Muzzle Flash Point موجودة مسبقاً داخل الـ Prefab 
            // لذا لا نحتاج لنقلها برمجياً، سكريبت الـ Gun سيجدها إذا كانت مربوطة في الـ Inspector الخاص بالـ Prefab.

            if (weaponData.shootSound != null && shoot.gunSound != null)
            {
                shoot.gunSound.clip = weaponData.shootSound;
            }
        }
        else
        {
            Debug.LogError("Gun script NOT FOUND on " + weaponData.WeaponName);
        }
    }
}