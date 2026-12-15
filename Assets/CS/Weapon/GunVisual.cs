using UnityEngine;

public class GunVisual : MonoBehaviour
{
    [Header("Aim Positions")]
    public Vector3 hipPosition;
    public Vector3 aimPosition;
    public bool isAiming;
    public float aimSpeed = 10f;

    [Header("Recoil Settings")]
    public Vector3 recoilOffset;
    public Vector3 recoilRotation;
    public float recoilSpeed = 20f;
    public float returnSpeed = 10f;

    private Vector3 currentRecoilPos;
    private Vector3 currentRecoilRot;

    // سنستخدم LateUpdate لحل مشكلة الاهتزاز أثناء الحركة
    void LateUpdate()
    {
        // 1. حساب موقع الارتداد (Recoil) والرجوع للصفر تدريجياً
        currentRecoilPos = Vector3.Lerp(currentRecoilPos, Vector3.zero, Time.deltaTime * returnSpeed);
        currentRecoilRot = Vector3.Lerp(currentRecoilRot, Vector3.zero, Time.deltaTime * returnSpeed);

        // 2. تحديد الموقع المستهدف (Hip or Aim)
        Vector3 targetStatePos = isAiming ? aimPosition : hipPosition;

        // 3. دمج التنشين مع الارتداد
        Vector3 finalPosition = targetStatePos + currentRecoilPos;

        // 4. تطبيق الحركة النهائية بسلاسة
        transform.localPosition = Vector3.Lerp(transform.localPosition, finalPosition, Time.deltaTime * aimSpeed);

        // 5. تطبيق الدوران (Recoil Rotation)
        transform.localRotation = Quaternion.Lerp(transform.localRotation, Quaternion.Euler(currentRecoilRot), Time.deltaTime * recoilSpeed);
    }

    public void PlayRecoil()
    {
        // إضافة قوة الارتداد فوق القيمة الحالية
        currentRecoilPos += recoilOffset;
        currentRecoilRot += recoilRotation;
    }

    public void PlayRecoil(float multiplier = 1f)
    {
        currentRecoilPos += recoilOffset * multiplier;
        currentRecoilRot += recoilRotation * multiplier;
    }
}