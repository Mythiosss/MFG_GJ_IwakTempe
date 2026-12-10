using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Tier", menuName = "Plinko/Gacha Tier")]
public class GachaTier : ScriptableObject
{
    [System.Serializable]
    public class Entry
    {
        public BallData ball;
        public float weight = 1f;
        public int unlockLevel = 0;
    }

    public string tierName = "T1";
    public int cost = 5;
    public int unlockDay = 1;
    public int maxLevel = 10;
    public int luckBaseCost = 80;
    public float luckBonus = 0.05f;
    public List<Entry> entries = new List<Entry>();

    public bool IsUnlocked(Entry e, int luck) => luck >= e.unlockLevel;

    public int LuckUpgradeCost(int luck) => luckBaseCost * (luck + 1);

    float EffectiveWeight(Entry e, int luck)
    {
        if (e.ball == null || !IsUnlocked(e, luck)) return 0f;
        float w = e.weight;
        if (e.ball.value > cost) w *= 1f + luckBonus * luck;
        return w;
    }

    float TotalWeight(int luck)
    {
        float t = 0f;
        foreach (var e in entries) t += EffectiveWeight(e, luck);
        return t;
    }

    public float GetChance(Entry e, int luck)
    {
        float total = TotalWeight(luck);
        return total <= 0f ? 0f : EffectiveWeight(e, luck) / total * 100f;
    }

    public float ExpectedProfit(int luck)
    {
        float ev = 0f;
        foreach (var e in entries)
        {
            if (e.ball == null) continue;
            ev += GetChance(e, luck) / 100f * e.ball.value;
        }
        return ev - cost;
    }

    public BallData Roll(int luck)
    {
        float pick = Random.value * TotalWeight(luck);
        BallData last = null;
        foreach (var e in entries)
        {
            float w = EffectiveWeight(e, luck);
            if (w <= 0f) continue;
            last = e.ball;
            pick -= w;
            if (pick <= 0f) return e.ball;
        }
        return last;
    }
}