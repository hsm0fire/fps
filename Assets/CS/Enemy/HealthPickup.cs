
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(Collider))]
public class HealthPickup : NetworkBehaviour
{
    private float healAmount = 25f;
    private bool collected;

    // يتم استدعاؤها من EnemyHealth قبل Spawn
    public void Initialize(float amount)
    {
        healAmount = Mathf.Max(1f, amount);
    }

    private void OnTriggerEnter(Collider other)
    {
        // السيرفر فقط يعالج اللاعب ويحذف العنصر
        if (!IsServer || collected)
            return;

        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null || !playerHealth.IsSpawned)
            return;

        // إذا كانت صحة اللاعب كاملة أو كان Downed
        // لن يتم استهلاك العنصر
        if (!playerHealth.Heal(healAmount))
            return;

        collected = true;

        if (NetworkObject != null && NetworkObject.IsSpawned)
            NetworkObject.Despawn(true);
    }
}
