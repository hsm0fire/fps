using UnityEngine;

public interface IDamageable
{
    void TakeDamage(float amount);
}

[RequireComponent(typeof(Animator))]
public class EnemyCombat : MonoBehaviour
{
    [Header("Melee Attack Settings")]
    [SerializeField] private float attackDamage = 20f;
    [SerializeField] private float attackCooldown = 1.2f;
    [SerializeField] private float attackRange = 2.1f;
    [SerializeField] private float attackAngleThreshold = 60f;
    [SerializeField] private Transform attackOrigin;

    [Header("Effects & Audio")]
    [SerializeField] private GameObject fleshHitEffectPrefab;
    [SerializeField] private float hitEffectLifetime = 1.5f;

    [Header("Reward & Progression")]
    [SerializeField] private int goldReward = 50;
    [SerializeField] private string goldPrefsKey = "PlayerGold";
    [SerializeField] private float destroyAfterDeathDelay = 4f;

    private Animator _animator;
    private EnemyAI _enemyAI;
    private Collider[] _colliders;
    private float _nextAttackTime;
    private bool _isDead;
    private bool _notifiedWaveManager;

    // أسماء معاملات الـ Animator الشائعة (عدّلها لتطابق Controller الخاص بالزومبي)
    private static readonly int AttackTriggerHash = Animator.StringToHash("Attack");
    private static readonly int AttackIndexHash = Animator.StringToHash("AttackIndex");
    private static readonly int DieTriggerHash = Animator.StringToHash("Die");

    public bool IsDead => _isDead;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _enemyAI = GetComponent<EnemyAI>();
        _colliders = GetComponentsInChildren<Collider>();

        if (attackOrigin == null)
        {
            attackOrigin = transform;
        }
    }

    /// <summary>
    /// يُستدعى من EnemyAI عندما يكون الهدف ضمن نطاق الاشتباك.
    /// </summary>
    public void TryAttackTarget(Transform target)
    {
        if (_isDead || target == null) return;
        if (Time.time < _nextAttackTime) return;

        Vector3 originPos = attackOrigin.position;
        Vector3 toTarget = target.position - originPos;
        toTarget.y = 0f;

        float distance = toTarget.magnitude;
        if (distance > attackRange || toTarget.sqrMagnitude < 0.0001f) return;

        float angle = Vector3.Angle(transform.forward, toTarget.normalized);
        if (angle > attackAngleThreshold) return;

        _nextAttackTime = Time.time + attackCooldown;

        // تنويع أنميشن ضربة الزومبي إذا كان لديك أكثر من ضربة في الـ Animator
        int variant = Random.Range(0, 2);
        _animator.SetInteger(AttackIndexHash, variant);
        _animator.SetTrigger(AttackTriggerHash);

        // يمكنك استدعاء ApplyMeleeDamage مباشرة هنا، أو عبر Animation Event في منتصف الضربة
        ApplyMeleeDamage(target);
    }

    /// <summary>
    /// يمكن ربطها بـ Animation Event في لحظة تلامس يد الزومبي مع الهدف.
    /// </summary>
    public void ApplyMeleeDamage(Transform target)
    {
        if (_isDead || target == null) return;

        float distance = Vector3.Distance(attackOrigin.position, target.position);
        if (distance > attackRange + 0.35f) return;

        IDamageable damageable = target.GetComponentInParent<IDamageable>();
        if (damageable != null)
        {
            damageable.TakeDamage(attackDamage);
        }
        else
        {
            // احتياط إذا كان PlayerHealth لا يطبق IDamageable بعد
            target.SendMessage("TakeDamage", attackDamage, SendMessageOptions.DontRequireReceiver);
        }

        if (fleshHitEffectPrefab != null)
        {
            Vector3 hitPoint = target.position + Vector3.up * 1.2f;
            GameObject fx = Instantiate(fleshHitEffectPrefab, hitPoint, Quaternion.identity);
            Destroy(fx, hitEffectLifetime);
        }
    }

    public void Die()
    {
        if (_isDead) return;
        _isDead = true;

        // 1. إيقاف حركة الذكاء الاصطناعي والـ NavMeshAgent
        if (_enemyAI != null)
        {
            _enemyAI.Die();
        }

        // 2. تعطيل المصادمات حتى لا يعيق الجثة الحركة أو يُصاب مجدداً
        foreach (Collider col in _colliders)
        {
            if (col != null)
            {
                col.enabled = false;
            }
        }

        // 3. تشغيل أنميشن الموت
        if (_animator != null)
        {
            _animator.SetTrigger(DieTriggerHash);
        }

        // 4. إضافة الذهب عبر PlayerPrefs
        AwardGold();

        // 5. إبلاغ مدير الموجات مرة واحدة فقط
        EnemyKilled();

        // 6. إزالة الكائن بعد انتهاء أنميشن الموت
        Destroy(gameObject, destroyAfterDeathDelay);
    }

    private void AwardGold()
    {
        int currentGold = PlayerPrefs.GetInt(goldPrefsKey, 0);
        PlayerPrefs.SetInt(goldPrefsKey, currentGold + goldReward);
        PlayerPrefs.Save();
    }

    private void EnemyKilled()
    {
        if (_notifiedWaveManager) return;
        _notifiedWaveManager = true;

        // إذا كان لديك مرجع مباشر أو Singleton لـ WaveManager يمكنك استدعاؤه هنا
        // مثال: WaveManager.Instance?.OnEnemyKilled(this);
        SendMessageUpwards("OnEnemyKilled", this, SendMessageOptions.DontRequireReceiver);
    }
}
