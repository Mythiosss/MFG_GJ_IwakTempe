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

    SettingsData data;

    void Awake()
    {
        data = SettingStorage.Data;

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
    }

    public void OpenGraphic()
    {
        audioPanel.SetActive(false);
        graphicPanel.SetActive(true);
    }

    public void Exit()
    {
        SettingStorage.Save();
        SceneManager.UnloadSceneAsync(gameObject.scene);
    }

    int FindRefreshIndex(int hz)
    {
        for (int i = 0; i < refreshRateDropdown.options.Count; i++)
        {
            if (ParseHz(refreshRateDropdown.options[i].text) == hz) return i;
        }
        return refreshRateDropdown.value;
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