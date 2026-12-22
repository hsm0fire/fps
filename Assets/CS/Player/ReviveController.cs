
using Unity.Netcode;
using UnityEngine;

public class ReviveController : NetworkBehaviour
{
    private PlayerHealth targetPlayer;

    private void Update()
    {
        if (!IsOwner)
            return;

        // بدأ الضغط على E
        if (Input.GetKeyDown(KeyCode.E))
        {
            targetPlayer = FindNearestDownedPlayer();

            if (targetPlayer != null)
            {
                targetPlayer.RequestStartReviveRpc();
            }
        }

        // ترك زر E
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
            if (player == null || player == GetComponent<PlayerHealth>())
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
    }

    private void OnDisable()
    {
        StopReviving();
    }
}
