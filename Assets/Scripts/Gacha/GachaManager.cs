using System;
using System.Collections.Generic;
using UnityEngine;

public class GachaManager : MonoBehaviour
{
    [SerializeField] List<GachaTier> tiers = new List<GachaTier>();
    [SerializeField] BallSpawner spawner;
    private float autoTimer = 0f;
    private const float ClickGap = 0.08f; // spreads out the balls of one click
    private readonly Dictionary<(GachaTier, int), List<BallData>> bags = new Dictionary<(GachaTier, int), List<BallData>>();

    public IReadOnlyList<GachaTier> Tiers => tiers;
    public GachaTier Selected { get; private set; }
    public int CurrentDay { get; set; } = 1;
    public event Action OnChanged;

    void Awake()
    {
        int idx = Mathf.Clamp(SaveSystem.Data.selectedTier, 0, Mathf.Min(SaveSystem.Data.openTier, tiers.Count - 1));
        Selected = tiers[idx];
    }

    void Start()
    {
        CurrencyManager.Instance.OnChanged += OpenNextTier;
        OnChanged?.Invoke();
    }

    void OnDestroy()
    {
        if (CurrencyManager.Instance != null) CurrencyManager.Instance.OnChanged -= OpenNextTier;
    }

    void OpenNextTier(double coins)
    {
        int next = SaveSystem.Data.openTier + 1;
        if (next >= tiers.Count || CurrentDay < tiers[next].unlockDay || coins < tiers[next].unlockMoney) return;

        SaveSystem.Data.openTier = next; // written to disk with the coins that opened it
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

    public int GetLuck(GachaTier t) => SaveSystem.Data.GetLuck("luck_" + t.name);

    public bool IsTierUnlocked(GachaTier t) => tiers.IndexOf(t) <= SaveSystem.Data.openTier;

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

        int rolls = Upgrademanager.Instance != null ? Upgrademanager.Instance.Rollsperclick : 1;
        for (int i = 0; i < rolls; i++)
        {
            if (!Rollonce(i * ClickGap)) break;
        }
    }

    bool Rollonce(float delay = 0f)
    {
        if (Selected == null) return false;
        if (!CurrencyManager.Instance.TrySpend(Selected.cost)) return false;

        BallData result = Draw(Selected, GetLuck(Selected));
        if (result == null) return false;
        spawner.Spawnbola(result, Selected.Value(result, CurrentDay), delay);
        return true;
    }

    BallData Draw(GachaTier t, int luck)
    {
        if (!bags.TryGetValue((t, luck), out List<BallData> bag)) bags[(t, luck)] = bag = new List<BallData>();
        if (bag.Count == 0) t.FillBag(bag, luck);
        if (bag.Count == 0) return null;

        int pick = UnityEngine.Random.Range(0, bag.Count);
        BallData ball = bag[pick];
        bag.RemoveAt(pick);
        return ball;
    }

    public void SelectTier(GachaTier t)
    {
        if (!IsTierUnlocked(t)) return;
        Selected = t;
        SaveSystem.Data.selectedTier = tiers.IndexOf(t);
        SaveSystem.Write();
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
        SaveSystem.Data.SetLuck("luck_" + t.name, lv + 1);
        SaveSystem.Write();
        OnChanged?.Invoke();
    }
}