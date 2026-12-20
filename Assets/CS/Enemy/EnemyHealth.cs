using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;

    public float headshotMultiplier = 3f;

    public EnemyAI enemyAI;

    private bool isDead;

    void Start()
    {
        currentHealth = maxHealth;

        if (enemyAI == null)
            enemyAI = GetComponent<EnemyAI>();
    }

    // يعمل على السيرفر فقط (الإصابات تصله عبر PlayerNetwork)
    public void TakeDamage(float damage, bool isHeadshot)
    {
        if (!NetUtil.IsServer || isDead)
            return;

        float finalDamage = damage;

        if (isHeadshot)
        {
            finalDamage *= headshotMultiplier;
            Debug.Log("HEADSHOT! Damage: " + finalDamage);
        }

        currentHealth -= finalDamage;

        if (currentHealth <= 0f)
        {
            isDead = true;

            if (enemyAI != null)
                enemyAI.Die();
            else
                Destroy(gameObject);
        }
        else
        {
            if (enemyAI != null)
                enemyAI.PlayHit();
        }
    }
}
