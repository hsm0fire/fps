
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GraphicsSettingsUI : MonoBehaviour
{
    [Header("Dropdowns")]
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private TMP_Dropdown resolutionDropdown;

    private readonly List<Resolution> availableResolutions =
        new List<Resolution>();

    private const string QualityKey = "GraphicsQuality";
    private const string WidthKey = "ScreenWidth";
    private const string HeightKey = "ScreenHeight";

    private void Start()
    {
        SetupQualityOptions();
        SetupResolutionOptions();
        LoadSavedSettings();
    }

    private void SetupQualityOptions()
    {
        qualityDropdown.ClearOptions();

        List<string> options = new List<string>
        {
            "Low",
            "Medium",
            "High"
        };

        qualityDropdown.AddOptions(options);
    }

    private void SetupResolutionOptions()
    {
        resolutionDropdown.ClearOptions();
        availableResolutions.Clear();

        Resolution[] screenResolutions = Screen.resolutions;

        foreach (Resolution resolution in screenResolutions)
        {
            bool alreadyExists = availableResolutions.Exists(r =>
                r.width == resolution.width &&
                r.height == resolution.height);

            if (!alreadyExists)
                availableResolutions.Add(resolution);
        }

        if (availableResolutions.Count == 0)
            availableResolutions.Add(Screen.currentResolution);

        List<string> options = new List<string>();

        foreach (Resolution resolution in availableResolutions)
        {
            options.Add(
                resolution.width + " x " + resolution.height
            );
        }

        resolutionDropdown.AddOptions(options);
    }

    private void LoadSavedSettings()
    {
        int savedQuality = PlayerPrefs.GetInt(QualityKey, 1);

        savedQuality = Mathf.Clamp(savedQuality, 0, 2);
        qualityDropdown.value = savedQuality;

        int savedWidth = PlayerPrefs.GetInt(
            WidthKey, Screen.currentResolution.width);

        int savedHeight = PlayerPrefs.GetInt(
            HeightKey, Screen.currentResolution.height);

        int selectedResolution = 0;

        for (int i = 0; i < availableResolutions.Count; i++)
        {
            if (availableResolutions[i].width == savedWidth &&
                availableResolutions[i].height == savedHeight)
            {
                selectedResolution = i;
                break;
            }
        }

        resolutionDropdown.value = selectedResolution;

        ApplySettings();
    }

    public void ApplySettings()
    {
        int qualityIndex = qualityDropdown.value;

        // تأكد أن Quality Levels مرتبة:
        // 0 = Low, 1 = Medium, 2 = High
        QualitySettings.SetQualityLevel(qualityIndex, true);

        if (availableResolutions.Count > 0)
        {
            Resolution selected =
                availableResolutions[resolutionDropdown.value];

            Screen.SetResolution(
                selected.width,
                selected.height,
                Screen.fullScreen
            );

            PlayerPrefs.SetInt(WidthKey, selected.width);
            PlayerPrefs.SetInt(HeightKey, selected.height);
        }

        PlayerPrefs.SetInt(QualityKey, qualityIndex);
        PlayerPrefs.Save();

        Debug.Log("Graphics settings applied and saved.");
    }
}