using UnityEngine;

public class EnemyGun : MonoBehaviour
{
   
    [Header("Settings")]
    public float damage = 10f;
    public float range = 50f;
    public Transform shootPoint;

    [Header("Visuals & Sound")]
    public GameObject muzzleFlashPrefab;
    public GameObject hitEffectPrefab;
    public AudioSource shootSound;

    [Header("Targeting")]
    public LayerMask obstacleMask;

    public void Shoot(Transform target)
    {
        if (shootSound != null) shootSound.PlayOneShot(shootSound.clip);

        if (muzzleFlashPrefab != null && shootPoint != null)
        {
            GameObject flash = Instantiate(muzzleFlashPrefab, shootPoint.position, shootPoint.rotation, shootPoint);
            Destroy(flash, 0.1f);
        }

        // ✅ الحل: إضافة إزاحة للأعلى (1.5 متر) للتصويب على الصدر بدلاً من الأقدام
        Vector3 aimPoint = target.position + Vector3.up * 1.5f;
        Vector3 direction = (aimPoint - shootPoint.position).normalized;

        RaycastHit hit;

        // إطلاق الشعاع مع تجاهل الـ Triggers لضمان دقة الإصابة
        if (Physics.Raycast(shootPoint.position, direction, out hit, range, ~0, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.CompareTag("Player"))
            {
                // التأكد من استدعاء سكريبت الصحة (تأكد من اسم السكريبت لديك)
                PlayerHealth health = hit.collider.GetComponent<PlayerHealth>();
                if (health != null)
                {
                    health.TakeDamage(damage);
                    Debug.Log("<color=green>Direct Hit on Player!</color>");
                }

                if (hitEffectPrefab != null)
                {
                    GameObject impact = Instantiate(hitEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
                    Destroy(impact, 2f);
                }
            }
            else
            {
                // إذا ضرب أي شيء آخر (جدار مثلاً)
                Debug.Log("Enemy hit: " + hit.collider.name);
            }
        }
    }
}