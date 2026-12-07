using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [SerializeField] GachaTable table;

    [Serializable]
    class Entry
    {
        public string id;
        public int count;
    }

    [Serializable]
    class SaveData
    {
        public List<Entry> entries = new List<Entry>();
    }

    const string SaveKey = "inventory";
    const string SelectedKey = "selected_ball";

    readonly Dictionary<string, int> counts = new Dictionary<string, int>();

    public BallData Selected { get; private set; }
    public event Action OnChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Load();
    }

    void Start()
    {
        OnChanged?.Invoke();
    }

    public int Count(BallData ball)
    {
        return ball != null && counts.TryGetValue(ball.id, out int c) ? c : 0;
    }

    public List<BallData> GetOwned()
    {
        var list = new List<BallData>();
        foreach (var ball in table.Balls)
        {
            if (Count(ball) > 0) list.Add(ball);
        }
        return list;
    }

    public void Add(BallData ball)
    {
        counts[ball.id] = Count(ball) + 1;
        if (Selected == null) Selected = ball;
        Commit();
    }

    public bool TryConsume(BallData ball)
    {
        int c = Count(ball);
        if (c <= 0) return false;

        if (c == 1) counts.Remove(ball.id);
        else counts[ball.id] = c - 1;

        if (Selected == ball && Count(ball) <= 0) Selected = FirstOwned();
        Commit();
        return true;
    }

    public void Select(BallData ball)
    {
        if (Count(ball) <= 0) return;
        Selected = ball;
        Commit();
    }

    BallData FirstOwned()
    {
        foreach (var ball in table.Balls)
        {
            if (Count(ball) > 0) return ball;
        }
        return null;
    }

    void Load()
    {
        string json = PlayerPrefs.GetString(SaveKey, "");
        if (!string.IsNullOrEmpty(json))
        {
            var data = JsonUtility.FromJson<SaveData>(json);
            foreach (var e in data.entries)
            {
                if (e.count > 0 && table.FindById(e.id) != null) counts[e.id] = e.count;
            }
        }

        Selected = table.FindById(PlayerPrefs.GetString(SelectedKey, ""));
        if (Selected == null || Count(Selected) <= 0) Selected = FirstOwned();
    }

    void Commit()
    {
        var data = new SaveData();
        foreach (var pair in counts)
        {
            data.entries.Add(new Entry { id = pair.Key, count = pair.Value });
        }
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.SetString(SelectedKey, Selected != null ? Selected.id : "");
        PlayerPrefs.Save();
        OnChanged?.Invoke();
    }
}