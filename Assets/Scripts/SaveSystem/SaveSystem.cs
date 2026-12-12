using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class LuckEntry
{
    public string key;
    public int level;
}

[Serializable]
public class SaveData
{
    public int version = 1;
    public double coins = -1;
    public int day = 1;
    public string scene; // where Load Game resumes
    public int ballsRolled;
    public int selectedTier = 0;
    public int openTier; // highest tier bought into; stays open for the rest of the run
    public bool autoOn = true;
    public int[] upgrades = new int[4];
    public List<LuckEntry> luck = new List<LuckEntry>();

    public int GetUpgrade(int index)
    {
        EnsureUpgrades();
        return upgrades[index];
    }

    public void SetUpgrade(int index, int level)
    {
        EnsureUpgrades();
        upgrades[index] = level;
    }

    public int GetLuck(string key)
    {
        for (int i = 0; i < luck.Count; i++)
        {
            if (luck[i].key == key) return luck[i].level;
        }
        return 0;
    }

    public void SetLuck(string key, int level)
    {
        for (int i = 0; i < luck.Count; i++)
        {
            if (luck[i].key == key)
            {
                luck[i].level = level;
                return;
            }
        }
        luck.Add(new LuckEntry { key = key, level = level });
    }

    void EnsureUpgrades()
    {
        int needed = Enum.GetValues(typeof(Upgradetipe)).Length;
        if (upgrades == null) upgrades = new int[needed];
        if (upgrades.Length < needed) Array.Resize(ref upgrades, needed);
    }
}

public static class SaveSystem
{
    const string FileName = "save.json";

    static SaveData data;

    public static string FilePath => System.IO.Path.Combine(Application.persistentDataPath, FileName);

    public static bool HasSave => File.Exists(FilePath);

    public static SaveData Data
    {
        get
        {
            if (data == null) data = ReadFile() ?? new SaveData();
            return data;
        }
    }

    public static void NewGame()
    {
        data = new SaveData();
        Write();
    }

    public static bool Load()
    {
        SaveData loaded = ReadFile();
        if (loaded == null) return false;
        data = loaded;
        return true;
    }

    public static void Write()
    {
        try
        {
            string json = JsonUtility.ToJson(Data, true);
            string temp = FilePath + ".tmp";
            File.WriteAllText(temp, json);
            if (File.Exists(FilePath)) File.Delete(FilePath);
            File.Move(temp, FilePath);
        }
        catch (Exception e)
        {
            Debug.LogError("Failed to save: " + e.Message);
        }
    }

    public static void DeleteSave()
    {
        data = null;
        if (File.Exists(FilePath)) File.Delete(FilePath);
    }

    static SaveData ReadFile()
    {
        if (!File.Exists(FilePath)) return null;
        try
        {
            string json = File.ReadAllText(FilePath);
            return JsonUtility.FromJson<SaveData>(json);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Failed to read: " + e.Message);
            return null;
        }
    }
}