using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class GachaManager : MonoBehaviour
{
    [SerializeField] List<GachaTier> tiers = new List<GachaTier>();
    [SerializeField] BallSpawner spawner;
    private float autoTimer = 0f;

    const string SelectedKey = "gacha_selected";

    public IReadOnlyList<GachaTier> Tiers => tiers;
    public GachaTier Selected { get; private set; }
    public int CurrentDay { get; set; } = 1;
    public event Action OnChanged;

    void Awake()
    {
        int idx = Mathf.Clamp(PlayerPrefs.GetInt(SelectedKey, 0), 0, tiers.Count - 1);
        Selected = tiers[idx];
    }

    void Start()
    {
        OnChanged?.Invoke();
    }

    void Update()
    {
        if (Daymanager.Paus)
        {
            return;
        }
        if (Upgrademanager.Instance == null || !Upgrademanager.Instance.Autorunning) return;

        autoTimer += Time.deltaTime * Upgrademanager.Instance.Autorate;
        while (autoTimer >= 1f)
        {
            autoTimer -= 1f;
            Rollonce();
        }
    }

    public int GetLuck(GachaTier t) => PlayerPrefs.GetInt("luck_" + t.name, 0);

    public bool IsTierUnlocked(GachaTier t) => CurrentDay >= t.unlockDay;

    public void Setday(int day)
    {
        CurrentDay = day;
        OnChanged?.Invoke();
    }

    public void Roll()
    {
        if (Daymanager.Paus)
        {
            return;
        }


        if (Selected == null) return;
        if (!CurrencyManager.Instance.TrySpend(Selected.cost)) return;

        BallData result = Selected.Roll(GetLuck(Selected));
        if (result == null) return;
        spawner.Spawnbola(result);
    }
    bool Rollonce()
    {
        if (Selected == null) return false;
        if (!CurrencyManager.Instance.TrySpend(Selected.cost)) return false;

        BallData result = Selected.Roll(GetLuck(Selected));
        if (result == null) return false;
        spawner.Spawnbola(result);
        return true;
    }
    public void SelectTier(GachaTier t)
    {
        if (!IsTierUnlocked(t)) return;
        Selected = t;
        PlayerPrefs.SetInt(SelectedKey, tiers.IndexOf(t));
        PlayerPrefs.Save();
        OnChanged?.Invoke();
    }

    public void UpgradeLuck(GachaTier t)
    {
        if (Daymanager.Paus)
        {
            return;
        }
        int lv = GetLuck(t);
        if (lv >= t.maxLevel) return;
        if (!CurrencyManager.Instance.TrySpend(t.LuckUpgradeCost(lv))) return;
        PlayerPrefs.SetInt("luck_" + t.name, lv + 1);
        PlayerPrefs.Save();
        OnChanged?.Invoke();
    }
}