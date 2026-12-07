using UnityEngine;
using System.Collections.Generic;


[CreateAssetMenu(fileName = "GachaTable", menuName = "Plinko/Gacha Table")]
public class GachaTable : ScriptableObject
{
    [System.Serializable]
    public class RarityConfig
    {
        public BallRarity rarity;
        [Min(0f)] public float weight = 1f;
        public Color color = Color.white;
    }

    [SerializeField] List<BallData> balls = new List<BallData>();
    [SerializeField] List<RarityConfig> rarities = new List<RarityConfig>();

    public IReadOnlyList<BallData> Balls => balls;

    public BallData Roll()
    {
        float total = 0f;
        for (int i = 0; i < rarities.Count; i++)
        {
            if (HasBall(rarities[i].rarity)) total += rarities[i].weight;
        }

        float pick = Random.value * total;
        for (int i = 0; i < rarities.Count; i++)
        {
            if (!HasBall(rarities[i].rarity)) continue;
            pick -= rarities[i].weight;
            if (pick <= 0f) return RandomOf(rarities[i].rarity);
        }

        return balls[Random.Range(0, balls.Count)];
    }

    public BallData FindById(string id)
    {
        for (int i = 0; i < balls.Count; i++)
        {
            if (balls[i].id == id) return balls[i];
        }
        return null;
    }

    public Color GetColor(BallRarity rarity)
    {
        for (int i = 0; i < rarities.Count; i++)
        {
            if (rarities[i].rarity == rarity) return rarities[i].color;
        }
        return Color.white;
    }

    bool HasBall(BallRarity rarity)
    {
        for (int i = 0; i < balls.Count; i++)
        {
            if (balls[i].rarity == rarity) return true;
        }
        return false;
    }

    BallData RandomOf(BallRarity rarity)
    {
        var pool = new List<BallData>();
        for (int i = 0; i < balls.Count; i++)
        {
            if (balls[i].rarity == rarity) pool.Add(balls[i]);
        }
        return pool[Random.Range(0, pool.Count)];
    }
}