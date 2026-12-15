using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    public EnemyGun enemyGun;
    public Transform player;
    public float attackRange = 15f;

    void Start()
    {
        // 1. البحث عن اللاعب تلقائياً عبر الـ Tag
        if (player == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) player = p.transform;
        }

        // 2. البحث عن سكريبت EnemyGun تلقائياً في الأبناء (Children)
        if (enemyGun == null)
        {
            enemyGun = GetComponentInChildren<EnemyGun>();

            if (enemyGun != null)
            {
                Debug.Log("<color=cyan>Automaticly find the script </color>" + enemyGun.name);
            }
            else
            {
                Debug.LogError("Couldn't find the script in EnemyGun childs " + gameObject.name);
            }
        }
    }

    public void EnemyShoot()
    {
        if (player == null || enemyGun == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            enemyGun.Shoot(player);
            // اللون الأحمر في الكونسول يساعدك في التمييز أثناء الاختبار
            Debug.Log("<color=red>Enemy Fired!</color>");
        }
    }
}