using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(Collider))]
public class AmmoPickup : NetworkBehaviour
{
    private int ammoAmount;
    private bool collected;

    // Called by the server before NetworkObject.Spawn().
    public void Initialize(int amount)
    {
        if (!IsServer && NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
            return;

        ammoAmount = Mathf.Max(1, amount);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only the server can award ammo or despawn the shared pickup.
        if (!IsServer || collected)
            return;

        PlayerNetwork player = other.GetComponentInParent<PlayerNetwork>();

        if (player == null || !player.IsSpawned)
            return;

        collected = true;

        // The ammo is applied to the weapon currently equipped by this player.
        player.GrantAmmoToOwner(ammoAmount);

        if (NetworkObject != null && NetworkObject.IsSpawned)
            NetworkObject.Despawn(true);
    }
}
