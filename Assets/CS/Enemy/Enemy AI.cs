
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator anim;
    private PlayerHealth playerHealth;

    [Header("References")]
    public WaveManager waveManager;
    public Transform player;

    [Header("Zombie Settings")]
    public float attackRange = 1.8f;
    public float attackDamage = 15f;
    public float attackCooldown = 1.5f;
    public float pathUpdateDelay = 0.2f;

    [Header("Animation Durations")]
    public float attackAnimationDuration = 1.0f;
    public float hitAnimationDuration = 0.45f;
    public float deathAnimationDuration = 3f;

    private float nextAttackTime;
    private float nextPathUpdateTime;

    private bool isDead;
    private bool isActionLocked;

    private Coroutine actionCoroutine;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();

        if (anim != null)
            anim.applyRootMotion = false;

        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        if (player != null)
            playerHealth = player.GetComponentInParent<PlayerHealth>();

        if (waveManager == null)
            waveManager = FindObjectOfType<WaveManager>();

        if (agent != null)
            agent.stoppingDistance = attackRange * 0.8f;
    }

    void Update()
    {
        if (isDead || player == null || agent == null || anim == null)
            return;

        if (!agent.isActiveAndEnabled || !agent.isOnNavMesh)
            return;

        // منع أي حركة أثناء تنفيذ Attack أو Hit
        if (isActionLocked)
        {
            StopAgentCompletely();
            anim.SetFloat("Speed", 0f);
            FacePlayer();
            return;
        }

        float distance =
            Vector3.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            StopAgentCompletely();

            anim.SetFloat("Speed", 0f);

            FacePlayer();

            if (Time.time >= nextAttackTime)
                AttackPlayer();
        }
        else
        {
            agent.isStopped = false;

            if (Time.time >= nextPathUpdateTime)
            {
                nextPathUpdateTime = Time.time + pathUpdateDelay;
                agent.SetDestination(player.position);
            }

            anim.SetFloat("Speed", agent.velocity.magnitude);
        }
    }

    // إيقاف الـ NavMeshAgent وإلغاء مساره الحالي
    void StopAgentCompletely()
    {
        if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh)
            return;

        agent.isStopped = true;
        agent.ResetPath();
        agent.velocity = Vector3.zero;
    }

    void AttackPlayer()
    {
        nextAttackTime = Time.time + attackCooldown;

        if (playerHealth != null)
            playerHealth.TakeDamage(attackDamage);

        BeginAction("Attack", attackAnimationDuration);
    }

    public void PlayHit()
    {
        if (isDead || isActionLocked || anim == null)
            return;

        BeginAction("Hit", hitAnimationDuration);
    }

    // بدء حركة تتطلب توقف الزومبي
    void BeginAction(string triggerName, float duration)
    {
        if (isDead || isActionLocked)
            return;

        isActionLocked = true;

        StopAgentCompletely();

        anim.SetFloat("Speed", 0f);
        anim.ResetTrigger("Attack");
        anim.ResetTrigger("Hit");
        anim.SetTrigger(triggerName);

        if (actionCoroutine != null)
            StopCoroutine(actionCoroutine);

        actionCoroutine = StartCoroutine(
            ActionLockRoutine(duration)
        );
    }

    IEnumerator ActionLockRoutine(float duration)
    {
        yield return new WaitForSeconds(duration);

        isActionLocked = false;
        actionCoroutine = null;

        if (!isDead && agent != null && agent.isActiveAndEnabled)
        {
            agent.isStopped = false;
            nextPathUpdateTime = 0f;
        }
    }

    void FacePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * 10f
        );
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;
        isActionLocked = true;

        if (actionCoroutine != null)
            StopCoroutine(actionCoroutine);

        if (agent != null)
            agent.enabled = false;

        CapsuleCollider capsule = GetComponent<CapsuleCollider>();

        if (capsule != null)
            capsule.enabled = false;

        if (anim != null)
        {
            anim.ResetTrigger("Attack");
            anim.ResetTrigger("Hit");
            anim.SetTrigger("Die");
        }

        if (waveManager != null)
            waveManager.EnemyKilled();

        Destroy(gameObject, deathAnimationDuration);
    }
}
