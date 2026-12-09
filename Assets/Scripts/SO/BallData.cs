using UnityEngine;

[CreateAssetMenu(fileName = "NewBall", menuName = "Plinko/Ball Data")]
public class BallData : ScriptableObject
{
    public string id;
    public string displayName;
    public BallRarity rarity;
    public Sprite sprite;
    [Min(1)] public int value = 10;

    void OnValidate()
    {
        if (string.IsNullOrEmpty(id)) id = name;
        if (string.IsNullOrEmpty(displayName)) displayName = name;
    }
}