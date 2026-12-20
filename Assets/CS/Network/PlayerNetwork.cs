using Unity.Netcode;
using UnityEngine;

public class PlayerNetwork : NetworkBehaviour
{
    [Header("Show only to the player")]
    public GameObject[] ownerOnlyObjects;      // PlayerCamera, WeaponCamera
    public Behaviour[] ownerOnlyBehaviours;    // PlayerMovement, WeaponManager

    [Header("Show only to other players")]
    public GameObject bodyModel;               // Capsule بسيط بدون Collider

    public static PlayerNetwork Local;

    public override void OnNetworkSpawn()
    {
        foreach (var g in ownerOnlyObjects) if (g != null) g.SetActive(IsOwner);
        foreach (var b in ownerOnlyBehaviours) if (b != null) b.enabled = IsOwner;
        if (bodyModel != null) bodyModel.SetActive(!IsOwner);

        var cc = GetComponent<CharacterController>();

        if (IsOwner)
        {
            Local = this;
            MoveToSpawn(cc);
        }
        else if (cc != null)
        {
            cc.enabled = false; // حتى لا يتعارض مع NetworkTransform
        }
    }

    public override void OnNetworkDespawn()
    {
        if (Local == this) Local = null;
    }

    void MoveToSpawn(CharacterController cc)
    {
        GameObject spawn = GameObject.Find("PlayerSpawn");
        Vector3 pos = spawn != null ? spawn.transform.position : new Vector3(0f, 1f, 0f);
        pos += Vector3.right * 2f * (OwnerClientId % 2);

        if (cc != null) cc.enabled = false;
        transform.position = pos;
        if (spawn != null) transform.rotation = spawn.transform.rotation;
        if (cc != null) cc.enabled = true;
    }

    // Called by Gun when a zombie is hit.
    public void DealDamage(NetworkObject target, float damage, bool headshot)
    {
        if (target == null) return;
        DealDamageRpc(new NetworkObjectReference(target), damage, headshot);
    }

    [Rpc(SendTo.Server)]
    void DealDamageRpc(NetworkObjectReference target, float damage, bool headshot)
    {
        if (!target.TryGet(out NetworkObject no)) return;
        var hp = no.GetComponentInChildren<EnemyHealth>();
        if (hp != null) hp.TakeDamage(damage, headshot);
    }

    // Server-only entry point: award the pickup to this player's owning client.
    public void GrantAmmoToOwner(int amount)
    {
        if (!IsServer || amount <= 0 || !IsSpawned)
            return;

        GrantAmmoRpc(amount, RpcTarget.Single(OwnerClientId, RpcTargetUse.Temp));
    }

    [Rpc(SendTo.SpecifiedInParams)]
    private void GrantAmmoRpc(int amount, RpcParams rpcParams = default)
    {
        if (!IsOwner || amount <= 0)
            return;

        WeaponManager weaponManager = GetComponent<WeaponManager>();

        if (weaponManager == null || !weaponManager.AddAmmoToCurrentWeapon(amount))
            Debug.LogWarning("Ammo pickup reached the player, but no current weapon could receive the ammo.");
    }
}
