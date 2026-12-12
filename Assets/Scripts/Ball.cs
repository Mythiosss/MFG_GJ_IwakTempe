using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] SpriteRenderer spriteRenderer;
    // child sitting on the collider centre; only the art turns, the path and collider never do
    [SerializeField] Transform spinner;
    [SerializeField] float artSize = 1f;
    [SerializeField] Vector2 spinSpeed = new Vector2(120f, 300f); // degrees per second, min and max

    float spin;

    public BallData Data { get; private set; }
    public double Value { get; private set; }

    public void Initialize(BallData data, double value)
    {
        Data = data;
        Value = value;
        ShowArt(data.sprite);

        float direction = Random.value < 0.5f ? -1f : 1f;
        spin = direction * Random.Range(spinSpeed.x, spinSpeed.y);
        spinner.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
    }

    // any PNG ends up the same size and centred on the spinner, whatever its resolution or pivot
    void ShowArt(Sprite sprite)
    {
        spriteRenderer.sprite = sprite;
        if (sprite == null) return;

        float scale = artSize / Mathf.Max(sprite.bounds.size.x, sprite.bounds.size.y);
        spriteRenderer.transform.localScale = Vector3.one * scale;
        spriteRenderer.transform.localPosition = -sprite.bounds.center * scale;
    }

    void Update()
    {
        if (!Daymanager.Paus) spinner.Rotate(0f, 0f, spin * Time.deltaTime);
    }
}
