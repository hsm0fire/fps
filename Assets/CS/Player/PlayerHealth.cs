
using Unity.Netcode;
using UnityEngine;

public enum PlayerLifeState : byte
{
    Alive,
    Downed,
    Dead
}

public class PlayerHealth : NetworkBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;
    [Range(0.1f, 1f)]
    public float reviveHealthPercent = 0.4f;

    public NetworkVariable<float> currentHealth =
        new NetworkVariable<float>(100f);

    public NetworkVariable<PlayerLifeState> lifeState =
        new NetworkVariable<PlayerLifeState>(PlayerLifeState.Alive);

    public NetworkVariable<double> downedEndTime =
        new NetworkVariable<double>(0);

    public bool IsDead => lifeState.Value == PlayerLifeState.Dead;
    public bool IsDowned => lifeState.Value == PlayerLifeState.Downed;
    public bool IsAlive => lifeState.Value == PlayerLifeState.Alive;

    private const float DownedDuration = 15f;
    private const float ReviveDuration = 3f;
    private const float ReviveDistance = 3f;

   private bool isBeingRevived;
private ulong reviverClientId;
private double reviveCompleteTime;

// Network data for Revive UI
public NetworkVariable<bool> reviveInProgress =
    new NetworkVariable<bool>(false);

public NetworkVariable<ulong> reviveReviverClientId =
    new NetworkVariable<ulong>(ulong.MaxValue);

public NetworkVariable<double> reviveStartTime =
    new NetworkVariable<double>(0);

public NetworkVariable<double> reviveEndTime =
    new NetworkVariable<double>(0);

    private static bool serverMatchEnded;
    private static bool serverRestarting;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            if (OwnerClientId == NetworkManager.ServerClientId)
{
    serverMatchEnded = false;
    serverRestarting = false;
}

            currentHealth.Value = maxHealth;
            lifeState.Value = PlayerLifeState.Alive;
            downedEndTime.Value = 0;
        }

        lifeState.OnValueChanged += OnLifeStateChanged;
        ApplyLifeState(lifeState.Value);
    }

    public override void OnNetworkDespawn()
    {
        lifeState.OnValueChanged -= OnLifeStateChanged;
    }

    private void Update()
    {
        if (!IsServer || serverMatchEnded)
            return;

        if (IsDowned)
        {
            // انتهت مهلة الإنقاذ
            if (NetworkManager.Singleton.ServerTime.Time >= downedEndTime.Value)
            {
                BecomeDead();
                CheckTeamWipe();
                return;
            }

            // التحقق من اللاعب الذي يحاول الإنعاش
            if (isBeingRevived)
            {
                if (!IsReviverValid())
                {
                    CancelRevive();
                    return;
                }

                if (NetworkManager.Singleton.ServerTime.Time >= reviveCompleteTime)
                {
                    RevivePlayer();
                }
            }
        }
    }

    
public void TakeDamage(float amount)
{
    if (!IsServer || !IsAlive || amount <= 0f)
        return;

    float previousHealth = currentHealth.Value;

    float newHealth = Mathf.Max(
        0f,
        previousHealth - amount
    );

    currentHealth.Value = newHealth;

    // Show blood effect only for the player who was hit
    if (newHealth < previousHealth)
    {
        ShowDamageEffectRpc();
    }

    Debug.Log("Player " + OwnerClientId +
              " Health: " + currentHealth.Value);

    if (currentHealth.Value <= 0f)
    {
        int playerCount = GetConnectedPlayerCount();

        if (playerCount <= 1)
        {
            // Solo: Immediate death
            BecomeDeadImmediately();
            EndMatch();
        }
        else
        {
            // Multiplayer: Knockdown
            BecomeDowned();
            CheckTeamWipe();
        }
    }
}

public bool Heal(float amount)
{
    // السيرفر فقط يغيّر صحة اللاعبين
    if (!IsServer || !IsAlive || amount <= 0f)
        return false;

    float oldHealth = currentHealth.Value;

    // لا نسمح بتجاوز الحد الأقصى للصحة
    float newHealth = Mathf.Min(maxHealth, oldHealth + amount);

    if (newHealth <= oldHealth)
        return false;

    currentHealth.Value = newHealth;

    Debug.Log("Player " + OwnerClientId +
              " healed: " + oldHealth + " -> " + newHealth);

    return true;
}

    [Rpc(SendTo.Owner)]
private void ShowDamageEffectRpc()
{
    if (DamageScreenEffect.Instance != null)
    {
        DamageScreenEffect.Instance.ShowDamageEffect();
    }
}

    private void BecomeDowned()
    {
        if (!IsServer || !IsAlive)
            return;

        currentHealth.Value = 0f;
        lifeState.Value = PlayerLifeState.Downed;

        downedEndTime.Value =
            NetworkManager.Singleton.ServerTime.Time + DownedDuration;

        Debug.Log("Player " + OwnerClientId + " is DOWNED!");
    }

    private void BecomeDead()
    {
        if (!IsServer || !IsDowned)
            return;

        CancelRevive();

        lifeState.Value = PlayerLifeState.Dead;

        Debug.Log("Player " + OwnerClientId + " is DEAD!");
    }

    // يستدعيه اللاعب الذي يريد إنعاش زميله
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
public void RequestStartReviveRpc(RpcParams rpcParams = default)
{
    if (!IsServer || !IsDowned || isBeingRevived || serverMatchEnded)
        return;

    ulong senderId = rpcParams.Receive.SenderClientId;

    if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(
        senderId, out NetworkClient client))
        return;

    if (client.PlayerObject == null)
        return;

    PlayerHealth rescuer =
        client.PlayerObject.GetComponent<PlayerHealth>();

    if (rescuer == null || !rescuer.IsAlive || rescuer == this)
        return;

    float distance = Vector3.Distance(
        rescuer.transform.position,
        transform.position
    );

    if (distance > ReviveDistance)
        return;

    isBeingRevived = true;
reviverClientId = senderId;

double serverTime = NetworkManager.Singleton.ServerTime.Time;

reviveCompleteTime = serverTime + ReviveDuration;

// Sync revive progress with all clients
reviveInProgress.Value = true;
reviveReviverClientId.Value = senderId;
reviveStartTime.Value = serverTime;
reviveEndTime.Value = reviveCompleteTime;

    Debug.Log("Player " + senderId +
              " started reviving " + OwnerClientId);
}

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
public void RequestStopReviveRpc(RpcParams rpcParams = default)
{
    if (!IsServer || !isBeingRevived)
        return;

    ulong senderId = rpcParams.Receive.SenderClientId;

    if (senderId == reviverClientId)
        CancelRevive();
}

    private bool IsReviverValid()
    {
        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(
            reviverClientId, out NetworkClient client))
            return false;

        if (client.PlayerObject == null)
            return false;

        PlayerHealth rescuer =
            client.PlayerObject.GetComponent<PlayerHealth>();

        if (rescuer == null || !rescuer.IsAlive)
            return false;

        return Vector3.Distance(
            rescuer.transform.position,
            transform.position
        ) <= ReviveDistance;
    }

    private void RevivePlayer()
    {
        if (!IsServer || !IsDowned)
            return;

        CancelRevive();

        currentHealth.Value = maxHealth * reviveHealthPercent;
        downedEndTime.Value = 0;

        lifeState.Value = PlayerLifeState.Alive;

        Debug.Log("Player " + OwnerClientId + " REVIVED!");
    }

    private void CancelRevive()
{
    isBeingRevived = false;
    reviverClientId = 0;
    reviveCompleteTime = 0;

    if (IsServer)
    {
        reviveInProgress.Value = false;
        reviveReviverClientId.Value = ulong.MaxValue;
        reviveStartTime.Value = 0;
        reviveEndTime.Value = 0;
    }
}

    private void CheckTeamWipe()
{
    if (!IsServer || serverMatchEnded)
        return;

    int playerCount = 0;
    bool allPlayersDown = true;

    foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
    {
        if (client.PlayerObject == null)
            continue;

        PlayerHealth hp =
            client.PlayerObject.GetComponent<PlayerHealth>();

        if (hp == null)
            continue;

        playerCount++;

        if (hp.IsAlive)
            allPlayersDown = false;
    }

    if (playerCount >= 2 && allPlayersDown)
    {
        Debug.Log("TEAM WIPE - All players are down or dead!");
        EndMatch();
    }
}

private void EndMatch()
{
    if (!IsServer || serverMatchEnded)
        return;

    serverMatchEnded = true;

    Debug.Log("GAME OVER - Match Ended!");

    GameOverRpc();
}



    [Rpc(SendTo.ClientsAndHost)]
private void GameOverRpc()
{
    Debug.Log("GameOverRpc received!");

    if (GameOverUI.Instance != null)
    {
        GameOverUI.Instance.ShowGameOver();
    }
    else
    {
        Debug.LogError(
            "GameOverUI is missing from this player's scene!"
        );
    }
}

    private void OnLifeStateChanged(
        PlayerLifeState previous,
        PlayerLifeState current)
    {
        ApplyLifeState(current);
    }

    private void ApplyLifeState(PlayerLifeState state)
    {
        if (!IsOwner)
            return;

        bool canPlay = state == PlayerLifeState.Alive;

        PlayerMovement movement = GetComponent<PlayerMovement>();
        if (movement != null)
            movement.enabled = canPlay;

        WeaponManager weaponManager = GetComponent<WeaponManager>();
        if (weaponManager != null)
            weaponManager.enabled = canPlay;

        Gun[] guns = GetComponentsInChildren<Gun>(true);

        foreach (Gun gun in guns)
            gun.enabled = canPlay;

        ReviveController reviveController =
            GetComponent<ReviveController>();

        if (reviveController != null)
            reviveController.enabled = canPlay;
    }

    private int GetConnectedPlayerCount()
{
    if (!IsServer || NetworkManager.Singleton == null)
        return 0;

    int count = 0;

    foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
    {
        if (client.PlayerObject == null)
            continue;

        PlayerHealth hp =
            client.PlayerObject.GetComponent<PlayerHealth>();

        if (hp != null && hp.IsSpawned)
            count++;
    }

    return count;
}

private void BecomeDeadImmediately()
{
    if (!IsServer || IsDead)
        return;

    CancelRevive();

    currentHealth.Value = 0f;
    lifeState.Value = PlayerLifeState.Dead;

    Debug.Log("Player " + OwnerClientId +
              " died immediately (Solo Mode).");
}


[Rpc(SendTo.Server)]
public void RequestReplayRpc(RpcParams rpcParams = default)
{
    if (!IsServer || !serverMatchEnded || serverRestarting)
        return;

    // Only this player's owner can request a replay
    if (rpcParams.Receive.SenderClientId != OwnerClientId)
        return;

    WaveManager waveManager =
        FindFirstObjectByType<WaveManager>();

    if (waveManager == null)
    {
        Debug.LogError("WaveManager not found! Cannot restart match.");
        return;
    }

    serverRestarting = true;

    Debug.Log("RESTARTING MATCH FOR ALL PLAYERS...");

    // Reset all connected players
    foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
    {
        if (client.PlayerObject == null)
            continue;

        PlayerHealth hp =
            client.PlayerObject.GetComponent<PlayerHealth>();

        if (hp == null)
            continue;

        hp.CancelRevive();

        hp.currentHealth.Value = hp.maxHealth;
        hp.downedEndTime.Value = 0;
        hp.lifeState.Value = PlayerLifeState.Alive;
    }

    // Reset zombie wave system
    waveManager.ResetMatch();

    // Allow the new match to run
    serverMatchEnded = false;
    serverRestarting = false;

    // Hide Game Over UI on every client
    MatchRestartedRpc();

    Debug.Log("MATCH RESTARTED SUCCESSFULLY!");
}

[Rpc(SendTo.ClientsAndHost)]
private void MatchRestartedRpc()
{
    if (GameOverUI.Instance != null)
    {
        GameOverUI.Instance.HideGameOver();
    }
}

}
