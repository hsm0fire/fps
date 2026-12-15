using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;

    // مضاعف ضرر الرأس (مثلاً 3 أضعاف)
    public float headshotMultiplier = 3f;

    public EnemyAI enemyAI; // مرجع لسكريبت الذكاء الاصطناعي

    void Start()
    {
        currentHealth = maxHealth;
        if (enemyAI == null) enemyAI = GetComponent<EnemyAI>();
    }

    // ✅ تعديل الميثود لتقبل Boolean (isHeadshot)
    public void TakeDamage(float damage, bool isHeadshot)
    {
        // حساب الضرر النهائي
        float finalDamage = damage;
        if (isHeadshot)
        {
            finalDamage *= headshotMultiplier;
            Debug.Log("<color=red>HEADSHOT!</color> Damage: " + finalDamage);

            // ✅ إضافة تأثير بصري اختياري (مثل دم أحمر كثيف)
            // PlayHeadshotEffect(); 
        }

        currentHealth -= finalDamage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // استدعاء دالة الموت في سكريبت AI (لتحديث عدد الموجة والأنميشن)
        if (enemyAI != null)
        {
            enemyAI.Die();
        }
        else
        {
            // إذا لم يكن الـ AI موجوداً، قم بتدمير العدو مباشرة (للاحتياط)
            Destroy(gameObject);
        }
    }
}