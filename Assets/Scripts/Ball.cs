using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] SpriteRenderer spriteRenderer;

    public BallData Data { get; private set; }

    public void Initialize(BallData data)
    {
        Data = data;
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null) spriteRenderer.sprite = data.sprite;
    }
}