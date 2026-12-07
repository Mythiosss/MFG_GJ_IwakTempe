using UnityEngine;

[CreateAssetMenu(fileName = "NewBall", menuName = "Plinko/Ball Data")]
public class BallData : ScriptableObject
{
    public string id;
    public string displayName;
    public BallRarity rarity;
    public Sprite sprite;
    [Min(0.1f)] public float multiplier = 1f;

    void OnValidate()
    {
        if (string.IsNullOrEmpty(id)) id = name;
        if (string.IsNullOrEmpty(displayName)) displayName = name;
    }
}