using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemChoice : MonoBehaviour
{
    [SerializeField] private RectTransform visual;
    [SerializeField] private Graphic accent;
    [SerializeField] private Graphic body;
    [SerializeField] private TMP_Text label;

    [SerializeField] private Color idleBody = new Color(0.05f, 0.05f, 0.05f, 0.95f);
    [SerializeField] private Color selectedBody = Color.white;
    [SerializeField] private Color idleLabel = Color.white;
    [SerializeField] private Color selectedLabel = Color.black;
    [SerializeField] private Color accentColor = new Color(0.9f, 0.08f, 0.15f, 1f);

    private const float EnterOffset = 900f;
    private const float SelectedShift = -56f;
    private const float SelectedScale = 1.1f;
    private const float Speed = 16f;

    private float restX;
    private float entrance = EnterOffset;
    private float blend;
    private float delay;
    private bool selected;

    public void Setup(string text, int index)
    {
        label.text = text;
        delay = index * 0.08f;
        restX = -index * 34f;
        visual.localEulerAngles = new Vector3(0f, 0f, -3f + index * 1.5f);
        visual.anchoredPosition = new Vector2(restX + EnterOffset, 0f);
    }

    public void SetSelected(bool value)
    {
        selected = value;
    }

    public bool Contains(Vector2 screenPoint)
    {
        return RectTransformUtility.RectangleContainsScreenPoint(visual, screenPoint);
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;
        float k = 1f - Mathf.Exp(-Speed * dt);

        delay -= dt;
        entrance = Mathf.Lerp(entrance, delay > 0f ? EnterOffset : 0f, k);
        blend = Mathf.Lerp(blend, selected ? 1f : 0f, k);

        visual.anchoredPosition = new Vector2(restX + entrance + SelectedShift * blend, 0f);
        visual.localScale = Vector3.one * Mathf.Lerp(1f, SelectedScale, blend);

        Color accentNow = accentColor;
        accentNow.a *= blend;

        body.color = Color.Lerp(idleBody, selectedBody, blend);
        label.color = Color.Lerp(idleLabel, selectedLabel, blend);
        accent.color = accentNow;
    }
}