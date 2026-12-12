using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class TextButtonColorChanger : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private TMP_Text label;

    [SerializeField] private Color normalColor;
    [SerializeField] private Color hoverColor;

    private void OnEnable()
    {
        label.color = normalColor;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        label.color = hoverColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        label.color = normalColor;
    }
}