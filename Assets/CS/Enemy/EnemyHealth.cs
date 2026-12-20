using UnityEngine;
using Unity.Netcode;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;

    public float headshotMultiplier = 3f;

    public EnemyAI enemyAI;

    [Header("Ammo Drop")]
    [Tooltip("Network prefab spawned when this zombie dies.")]
    public GameObject ammoPickupPrefab;

    [Range(0f, 100f)]
    [Tooltip("Chance (percentage) that this zombie drops ammo.")]
    public float ammoDropChance = 30f;

    [Min(1)]
    public int minAmmoDropAmount = 10;

    [Min(1)]
    public int maxAmmoDropAmount = 20;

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

            // قرار السقوط وإنشاء العنصر يحدثان على السيرفر فقط.
            TryDropAmmo();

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

    private void TryDropAmmo()
    {
        if (!NetUtil.IsServer || ammoPickupPrefab == null)
            return;

        if (Random.Range(0f, 100f) >= ammoDropChance)
            return;

        int minAmount = Mathf.Max(1, minAmmoDropAmount);
        int maxAmount = Mathf.Max(minAmount, maxAmmoDropAmount);
        int amount = Random.Range(minAmount, maxAmount + 1);

        Vector3 dropPosition = transform.position + Vector3.up * 0.35f;
        GameObject drop = Instantiate(ammoPickupPrefab, dropPosition, Quaternion.identity);

        AmmoPickup pickup = drop.GetComponent<AmmoPickup>();
        NetworkObject networkObject = drop.GetComponent<NetworkObject>();

        if (pickup == null || networkObject == null)
        {
            Debug.LogError("Ammo Pickup Prefab must have AmmoPickup and NetworkObject on its root.");
            Destroy(drop);
            return;
        }

        pickup.Initialize(amount);
        networkObject.Spawn(true);
    }
}
