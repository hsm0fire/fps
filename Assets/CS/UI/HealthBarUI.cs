
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarUI : MonoBehaviour
{
    [Header("UI References")]
    public Slider healthSlider;
    public Image fillImage;
    public TextMeshProUGUI healthText;

    [Header("Health Colors")]
    public Color highHealthColor = Color.green;
    public Color mediumHealthColor = Color.yellow;
    public Color lowHealthColor = Color.red;

    private PlayerHealth localPlayerHealth;

    private void Update()
    {
        FindLocalPlayer();

        if (localPlayerHealth == null || healthSlider == null)
            return;

        UpdateHealthBar();
    }

    private void FindLocalPlayer()
    {
        if (PlayerNetwork.Local == null)
        {
            localPlayerHealth = null;
            return;
        }

        PlayerHealth playerHealth =
            PlayerNetwork.Local.GetComponent<PlayerHealth>();

        if (playerHealth != localPlayerHealth)
        {
            localPlayerHealth = playerHealth;
        }
    }

    private void UpdateHealthBar()
    {
        float maxHealth = Mathf.Max(1f, localPlayerHealth.maxHealth);
        float currentHealth = localPlayerHealth.currentHealth.Value;

        healthSlider.minValue = 0f;
        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth;

        float healthPercent = currentHealth / maxHealth;

        if (fillImage != null)
        {
            if (healthPercent > 0.5f)
            {
                fillImage.color = Color.Lerp(
                    mediumHealthColor,
                    highHealthColor,
                    (healthPercent - 0.5f) * 2f
                );
            }
            else
            {
                fillImage.color = Color.Lerp(
                    lowHealthColor,
                    mediumHealthColor,
                    healthPercent * 2f
                );
            }
        }

        if (healthText != null)
        {
            healthText.text =
                Mathf.CeilToInt(currentHealth) + " / " +
                Mathf.CeilToInt(maxHealth);
        }
    }
}
