using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class AmmoUI : MonoBehaviour
{

    [Header("Ammo")]
    public TextMeshProUGUI ammoText;

    [Header("Image")]
    public Image WeaponIcon;

    public void UpdateAmmo(int current, int reserve)
    {
        ammoText.text = current + "/" + reserve;
    }

    public void SetWeaponIcon(Sprite icon)
    {
        WeaponIcon.sprite = icon;
    }
}
