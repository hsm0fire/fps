
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class ReviveUI : MonoBehaviour
{
    [Header("Downed Timer")]
    [SerializeField] private GameObject downedTimerRoot;
    [SerializeField] private TMP_Text downedTimerText;

    [Header("Revive Prompt")]
    [SerializeField] private GameObject revivePromptRoot;
    [SerializeField] private TMP_Text revivePromptText;

    [Header("Revive Progress")]
    [SerializeField] private GameObject reviveProgressRoot;
    [SerializeField] private TMP_Text reviveProgressText;
    [SerializeField] private Image reviveProgressFill;

    private void Start()
    {
        HideAll();
    }

    private void Update()
    {
        PlayerNetwork localPlayer = PlayerNetwork.Local;

        if (localPlayer == null || NetworkManager.Singleton == null)
        {
            HideAll();
            return;
        }

        PlayerHealth localHealth =
            localPlayer.GetComponent<PlayerHealth>();

        ReviveController controller =
            localPlayer.GetComponent<ReviveController>();

        if (localHealth == null)
        {
            HideAll();
            return;
        }

        UpdateDownedTimer(localHealth);

        UpdateReviveUI(localHealth, controller);
    }

    private void UpdateDownedTimer(PlayerHealth health)
    {
        bool isDowned = health.IsDowned;

        if (downedTimerRoot != null)
            downedTimerRoot.SetActive(isDowned);

        if (!isDowned || downedTimerText == null)
            return;

        double remaining =
            health.downedEndTime.Value -
            NetworkManager.Singleton.ServerTime.Time;

        remaining = System.Math.Max(0, remaining);

        downedTimerText.text =
            "BLEED OUT: " + remaining.ToString("0.0") + "s";
    }

    private void UpdateReviveUI(
        PlayerHealth localHealth,
        ReviveController controller)
    {
        PlayerHealth target = null;

        if (controller != null)
            target = controller.CurrentTarget;

        bool validTarget =
            localHealth.IsAlive &&
            target != null &&
            target.IsSpawned &&
            target.IsDowned;

        if (!validTarget)
        {
            SetPrompt(false);
            SetProgress(false);
            return;
        }

        bool reviveStarted = target.reviveInProgress.Value;

        bool isMyRevive =
            reviveStarted &&
            target.reviveReviverClientId.Value ==
            NetworkManager.Singleton.LocalClientId;

        // Show prompt only if nobody is reviving this player
        SetPrompt(!reviveStarted);

        // Show progress only to the player performing the revive
        SetProgress(isMyRevive);

        if (isMyRevive)
        {
            UpdateProgress(target);
        }
    }

    private void UpdateProgress(PlayerHealth target)
    {
        double now = NetworkManager.Singleton.ServerTime.Time;

        double start = target.reviveStartTime.Value;
        double end = target.reviveEndTime.Value;

        double duration = end - start;

        if (duration <= 0)
            return;

        float progress = Mathf.Clamp01(
            (float)((now - start) / duration)
        );

        if (reviveProgressFill != null)
            reviveProgressFill.fillAmount = progress;

        if (reviveProgressText != null)
        {
            reviveProgressText.text =
                "REVIVING... " +
                Mathf.RoundToInt(progress * 100f) + "%";
        }
    }

    private void SetPrompt(bool visible)
    {
        if (revivePromptRoot != null)
            revivePromptRoot.SetActive(visible);

        if (visible && revivePromptText != null)
            revivePromptText.text = "HOLD E TO REVIVE";
    }

    private void SetProgress(bool visible)
    {
        if (reviveProgressRoot != null)
            reviveProgressRoot.SetActive(visible);

        if (!visible && reviveProgressFill != null)
            reviveProgressFill.fillAmount = 0f;
    }

    private void HideAll()
    {
        if (downedTimerRoot != null)
            downedTimerRoot.SetActive(false);

        if (revivePromptRoot != null)
            revivePromptRoot.SetActive(false);

        if (reviveProgressRoot != null)
            reviveProgressRoot.SetActive(false);
    }
}
