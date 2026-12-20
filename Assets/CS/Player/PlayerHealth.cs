using Unity.Netcode;
using UnityEngine;

public class PlayerHealth : NetworkBehaviour
{
    public float maxHealth = 100f;

    public NetworkVariable<float> currentHealth = new NetworkVariable<float>(100f);

    public bool IsDead => currentHealth.Value <= 0f;

    public override void OnNetworkSpawn()
    {
        if (IsServer) currentHealth.Value = maxHealth;
    }

    // يُستدعى من الزومبي على السيرفر فقط
    public void TakeDamage(float amount)
    {
        if (!IsServer || IsDead) return;

        currentHealth.Value = Mathf.Max(0f, currentHealth.Value - amount);
        Debug.Log("Player " + OwnerClientId + " Health: " + currentHealth.Value);

        if (currentHealth.Value <= 0f)
            Debug.Log("Player " + OwnerClientId + " died");
    }
}
