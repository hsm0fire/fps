using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator anim;

    [Header("References")]
    public WaveManager waveManager;

    [Header("Target")]
    public Transform player;

    [Header("Settings")]
    public float shootingDistance = 15f; // المسافة التي يبدأ عندها الإطلاق
    public float stopDistance = 12f;     // المسافة التي يتوقف عندها عن المشي ويبدأ التركيز
    public float pathUpdateDelay = 0.2f;
    private float pathUpdateDeadline;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();

        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;

        if (waveManager == null)
            waveManager = FindObjectOfType<WaveManager>();

        // ضبط مسافة التوقف في الـ NavMesh لتكون متناسقة
        agent.stoppingDistance = stopDistance;
    }

    void Update()
    {
        if (player == null) return;

        if (agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            float distance = Vector3.Distance(transform.position, player.position);

            // 1. تحديث أنميشن الحركة (Speed) بناءً على سرعة الـ Agent
            float speed = agent.velocity.magnitude;
            anim.SetFloat("Speed", speed);

            // 2. منطق الهجوم والمطاردة
            if (distance <= shootingDistance)
            {
                // إذا كان في مدى الرماية: فعل الأنميشن وتوقف عن اللحاق المباشر
                anim.SetBool("Attack", true);

                // تدوير العدو لمواجهة اللاعب طالما يطلق النار
                FacePlayer();

                if (distance <= agent.stoppingDistance)
                {
                    agent.isStopped = true; // توقف تماماً للمبارزة
                }
            }
            else
            {
                // إذا كان اللاعب بعيداً: توقف عن الإطلاق وتحرك نحوه
                anim.SetBool("Attack", false);
                agent.isStopped = false;

                if (Time.time >= pathUpdateDeadline)
                {
                    pathUpdateDeadline = Time.time + pathUpdateDelay;
                    agent.SetDestination(player.position);
                }
            }
        }
    }

    // دالة لضمان توجيه وجه العدو نحو اللاعب أثناء الإطلاق
    void FacePlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 10f);
    }

    public void Die()
    {
        if (waveManager != null) waveManager.EnemyKilled();
        Destroy(gameObject);
    }
}