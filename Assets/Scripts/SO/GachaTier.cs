using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Tier", menuName = "Plinko/Gacha Tier")]
public class GachaTier : ScriptableObject
{
    [Serializable]
    public class Entry
    {
        public BallData ball;
        public float weight = 1f;
        public int unlockLevel = 0;
    }

    public string tierName = "T1";
    public double cost = 5;
    public int unlockDay = 1;
    public double unlockMoney; // reaching this much money on or after unlockDay opens the tier
    public int maxLevel = 10;
    public int luckBaseCost = 80;
    public float luckBonus = 0.25f;
    public double[] valueByDay; // when filled, replaces the ball's own value (free tier)
    public List<Entry> entries = new List<Entry>();

    const int BagSize = 100;

    public bool IsUnlocked(Entry e, int luck) => luck >= e.unlockLevel;

    public double LuckUpgradeCost(int luck) => Math.Round(luckBaseCost * Math.Pow(1.32, luck));

    public double Value(BallData ball, int day) =>
        valueByDay == null || valueByDay.Length == 0 ? ball.value : valueByDay[Mathf.Clamp(day - 1, 0, valueByDay.Length - 1)];

    // later entries are rarer and gain more from each luck level
    float EffectiveWeight(int i, int luck)
    {
        Entry e = entries[i];
        if (e.ball == null || !IsUnlocked(e, luck)) return 0f;
        float rarity = entries.Count > 1 ? (float)i / (entries.Count - 1) : 0f;
        return e.weight * Mathf.Pow(1f + luckBonus, luck * rarity);
    }

    float TotalWeight(int luck)
    {
        float t = 0f;
        for (int i = 0; i < entries.Count; i++) t += EffectiveWeight(i, luck);
        return t;
    }

    public float GetChance(Entry e, int luck)
    {
        float total = TotalWeight(luck);
        return total <= 0f ? 0f : EffectiveWeight(entries.IndexOf(e), luck) / total * 100f;
    }

    // shuffle bag: BagSize results in exact proportion, so a streak of bad luck can't run long
    public void FillBag(List<BallData> bag, int luck)
    {
        float total = TotalWeight(luck);
        if (total <= 0f) return;

        float sum = 0f;
        for (int i = 0; i < entries.Count; i++)
        {
            sum += EffectiveWeight(i, luck);
            int upTo = Mathf.RoundToInt(sum / total * BagSize);
            while (bag.Count < upTo) bag.Add(entries[i].ball);
        }
    }
}
