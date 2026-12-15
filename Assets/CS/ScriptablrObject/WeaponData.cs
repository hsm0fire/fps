using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "New Weapon", menuName = "FPS/Weapon")]
public class WeaponData : ScriptableObject
{
    public string WeaponName;

    [Header("UI")]
    public Sprite weaponIcon;
    public Sprite weaponImage;

    [Header("Gun Stats")]
    public float damage;
    public float fireRate;
    public float range;

    [Header("Ammo")]
    public int magazineSize;
    public int maxAmmo;

    [Header("Recoil")]
    public float recoilAmount;

    [Header("Effects & Sounds")]
    public AudioClip shootSound;
    // تم الفصل بين تأثير اللحم وتأثير الحوائط ليعمل نظام الـ Tags الذي برمجناه
    public GameObject fleshHitEffect;
    public GameObject generalHitEffect;
    public GameObject muzzleFlashPrefab;

    [Header("Prefab")]
    public GameObject weaponPrefab;
}