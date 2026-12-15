using UnityEngine;
using UnityEngine.UI; // نحتاج هذا للتحكم في نصوص الأزرار إذا أردت
using System.Collections.Generic;
using TMPro;

public class WeaponUI : MonoBehaviour
{
    public WaveManager waveManager;
    public WeaponManager weaponManager;

    [Header("Weapon Name")]
    public TextMeshProUGUI button1Text;
    public TextMeshProUGUI button2Text;

    [Header("Weapon Image")]
    public Image icon1;
    public Image icon2;

    [Header("All Possible Weapons")]
    public List<WeaponData> allWeapons; // ضع هنا كل الـ Scriptable Objects الخاصة بالأسلحة

    [HideInInspector] public WeaponData weapon1;
    [HideInInspector] public WeaponData weapon2;

    // هذه الدالة سيتم استدعاؤها من الـ WaveManager قبل إظهار القائمة
    public void SetupRandomWeapons()
    {
        if (allWeapons.Count < 2) return;

        int index1 = Random.Range(0, allWeapons.Count);
        weapon1 = allWeapons[index1];

        int index2 = Random.Range(0, allWeapons.Count);
        while (index2 == index1)
        {
            index2 = Random.Range(0, allWeapons.Count);
        }
        weapon2 = allWeapons[index2];



        // Weapon Image & Weapon Name
        button1Text.text = weapon1.WeaponName;
        button2Text.text = weapon2.WeaponName;
        icon1.sprite = weapon1.weaponImage;
        icon2.sprite = weapon2.weaponImage;

    }

    public void ChooseWeapon1()
    {
        weaponManager.EquipWeapon(weapon1);
        waveManager.WeaponChosen();
    }

    public void ChooseWeapon2()
    {
        weaponManager.EquipWeapon(weapon2);
        waveManager.WeaponChosen();
    }
}