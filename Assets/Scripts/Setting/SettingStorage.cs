using System;
using System.IO;
using UnityEngine;
using UnityEngine.Audio;

[Serializable]
public class SettingsData
{
    public float master = 1f;
    public float music = 1f;
    public float sfx = 1f;

    public int windowMode = 1;
    public int refreshRate;
    public bool vsync = true;
}

public static class SettingStorage
{
    const string FileName = "settings.json";
    const string MixerPath = "MainMixer";
    const string MasterParam = "MasterVolume";
    const string MusicParam = "MusicVolume";
    const string SfxParam = "SFXVolume";


    static SettingsData data;
    static AudioMixer mixer;

    public static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

    public static SettingsData Data
    {
        get
        {
            if (data == null) data = Read() ?? new SettingsData();
            return data;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        ApplyAudio(Data);
        ApplyGraphics(Data);
    }

    public static void Save()
    {
        try
        {
            File.WriteAllText(FilePath, JsonUtility.ToJson(Data, true));
        }
        catch (Exception e)
        {
            Debug.LogError("Gagal menyimpan settings: " + e.Message);
        }
    }

    public static void ApplyAudio(SettingsData d)
    {
        if (mixer == null) mixer = Resources.Load<AudioMixer>(MixerPath);
        if (mixer == null)
        {
            Debug.LogError("MainMixer tidak ditemukan di Resources!");
            return;
        }

        bool a = mixer.SetFloat(MasterParam, ToDecibel(d.master));
        bool b = mixer.SetFloat(MusicParam, ToDecibel(d.music));
        bool c = mixer.SetFloat(SfxParam, ToDecibel(d.sfx));

        if (!(a && b && c))
            Debug.LogWarning($"SetFloat gagal: master={a}, music={b}, sfx={c} (cek exposed parameter)");
    }

    public static void ApplyGraphics(SettingsData d)
    {
        QualitySettings.vSyncCount = d.vsync ? 1 : 0;
        Application.runInBackground = true;

        Screen.SetResolution(1920, 1080, ToMode(d.windowMode), FindRate(d));
    }

    static float ToDecibel(float value)
    {
        return Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
    }

    static FullScreenMode ToMode(int index)
    {
        switch (index)
        {
            case 0: return FullScreenMode.ExclusiveFullScreen;
            case 1: return FullScreenMode.FullScreenWindow;
            default: return FullScreenMode.Windowed;
        }
    }

    static RefreshRate FindRate(SettingsData d)
    {
        if (d.refreshRate <= 0) return Screen.currentResolution.refreshRateRatio;

        Resolution[] all = Screen.resolutions;
        for (int i = 0; i < all.Length; i++)
        {
            if (Mathf.RoundToInt((float)all[i].refreshRateRatio.value) == d.refreshRate)
                return all[i].refreshRateRatio;
        }
        return Screen.currentResolution.refreshRateRatio;
    }

    static SettingsData Read()
    {
        if (!File.Exists(FilePath)) return null;
        try
        {
            return JsonUtility.FromJson<SettingsData>(File.ReadAllText(FilePath));
        }
        catch (Exception e)
        {
            Debug.LogWarning("Gagal membaca settings: " + e.Message);
            return null;
        }
    }
}