using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] GameObject audioPanel;
    [SerializeField] GameObject graphicPanel;

    [Header("Audio")]
    [SerializeField] Slider masterSlider;
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;

    [Header("Graphic")]
    [SerializeField] TMP_Dropdown windowModeDropdown;
    [SerializeField] TMP_Dropdown refreshRateDropdown;
    [SerializeField] Toggle vsyncToggle;

    [Header("Tabs")]
    [SerializeField] Button audioTabButton;
    [SerializeField] TMP_Text audioTabText;
    [SerializeField] Button graphicTabButton;
    [SerializeField] TMP_Text graphicTabText;
    [SerializeField] Color selectedTextColor = Color.white;
    [SerializeField] Color unselectedTextColor = Color.black;

    SettingsData data;

    void Awake()
    {
        data = SettingStorage.Data;

        PopulateRefreshRates();

        masterSlider.SetValueWithoutNotify(data.master);
        musicSlider.SetValueWithoutNotify(data.music);
        sfxSlider.SetValueWithoutNotify(data.sfx);

        windowModeDropdown.SetValueWithoutNotify(Mathf.Clamp(data.windowMode, 0, windowModeDropdown.options.Count - 1));
        refreshRateDropdown.SetValueWithoutNotify(FindRefreshIndex(data.refreshRate));
        vsyncToggle.SetIsOnWithoutNotify(data.vsync);

        OpenAudio();
    }

    void OnDisable()
    {
        SettingStorage.Save();
    }

    public void OpenAudio()
    {
        audioPanel.SetActive(true);
        graphicPanel.SetActive(false);
        RefreshTabs(true);
    }

    public void OpenGraphic()
    {
        audioPanel.SetActive(false);
        graphicPanel.SetActive(true);
        RefreshTabs(false);
    }

    public void Exit()
    {
        SettingStorage.Save();
        SceneFader.Transition(() => SceneManager.UnloadSceneAsync(gameObject.scene));
    }

    void RefreshTabs(bool audioSelected)
    {
        audioTabButton.interactable = !audioSelected;
        graphicTabButton.interactable = audioSelected;

        audioTabText.color = audioSelected ? selectedTextColor : unselectedTextColor;
        graphicTabText.color = audioSelected ? unselectedTextColor : selectedTextColor;
    }

    void PopulateRefreshRates()
    {
        var rates = new SortedSet<int> { 30, 60 };

        foreach (var r in Screen.resolutions)
            rates.Add(Mathf.RoundToInt((float)r.refreshRateRatio.value));

        var options = new List<string>();
        foreach (int hz in rates) options.Add(hz + " Hz");

        refreshRateDropdown.ClearOptions();
        refreshRateDropdown.AddOptions(options);
    }

    int FindRefreshIndex(int hz)
    {
        int best = 0;
        int bestDiff = int.MaxValue;

        for (int i = 0; i < refreshRateDropdown.options.Count; i++)
        {
            int diff = Mathf.Abs(ParseHz(refreshRateDropdown.options[i].text) - hz);
            if (diff < bestDiff)
            {
                bestDiff = diff;
                best = i;
            }
        }

        return best;
    }

    int ParseHz(string text)
    {
        int result = 0;
        foreach (char c in text)
        {
            if (c >= '0' && c <= '9') result = result * 10 + (c - '0');
            else if (result > 0) break;
        }
        return result;
    }

    public void OnMaster(float value)
    {
        data.master = value;
        SettingStorage.ApplyAudio(data);
    }

    public void OnMusic(float value)
    {
        data.music = value;
        SettingStorage.ApplyAudio(data);
    }

    public void OnSfx(float value)
    {
        data.sfx = value;
        SettingStorage.ApplyAudio(data);
    }

    public void OnWindowMode(int index)
    {
        data.windowMode = index;
        SettingStorage.ApplyGraphics(data);
    }

    public void OnRefreshRate(int index)
    {
        if (index < 0 || index >= refreshRateDropdown.options.Count) return;
        data.refreshRate = ParseHz(refreshRateDropdown.options[index].text);
        SettingStorage.ApplyGraphics(data);
    }

    public void OnVsync(bool on)
    {
        data.vsync = on;
        SettingStorage.ApplyGraphics(data);
    }


}