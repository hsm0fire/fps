
using Unity.Netcode;
using UnityEngine;

public class ReviveController : NetworkBehaviour
{
    private PlayerHealth targetPlayer;
    private bool isHoldingReviveKey;

    public PlayerHealth CurrentTarget => targetPlayer;
    public bool IsHoldingReviveKey => isHoldingReviveKey;

    private void Update()
    {
        if (!IsOwner)
            return;

        // Search for a downed teammate continuously
        if (!isHoldingReviveKey)
        {
            targetPlayer = FindNearestDownedPlayer();
        }

        // Start reviving
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (targetPlayer != null && targetPlayer.IsSpawned)
            {
                isHoldingReviveKey = true;
                targetPlayer.RequestStartReviveRpc();
            }
        }

        // Stop reviving when E is released
        if (Input.GetKeyUp(KeyCode.E))
        {
            StopReviving();
        }
    }

    private PlayerHealth FindNearestDownedPlayer()
    {
        PlayerHealth[] players =
            FindObjectsByType<PlayerHealth>(FindObjectsSortMode.None);

        PlayerHealth nearest = null;
        float nearestDistance = 3f;

        foreach (PlayerHealth player in players)
        {
            if (player == null ||
                player == GetComponent<PlayerHealth>())
                continue;

            if (!player.IsDowned)
                continue;

            float distance = Vector3.Distance(
                transform.position,
                player.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = player;
            }
        }

        return nearest;
    }

    private void StopReviving()
    {
        if (targetPlayer != null && targetPlayer.IsSpawned)
        {
            targetPlayer.RequestStopReviveRpc();
        }

        targetPlayer = null;
        isHoldingReviveKey = false;
    }

    private void OnDisable()
    {
        StopReviving();
    }
}
