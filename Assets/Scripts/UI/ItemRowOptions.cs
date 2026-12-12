using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemRowOptions : MonoBehaviour
{
    [SerializeField] TMP_Dropdown dropdown;
    [SerializeField] TMP_Text valueText;
    [SerializeField] Button leftButton;
    [SerializeField] Button rightButton;
    [SerializeField] bool wrap = true;

    void OnEnable()
    {
        dropdown.onValueChanged.AddListener(OnDropdownChanged);
        Refresh();
    }

    void OnDisable()
    {
        dropdown.onValueChanged.RemoveListener(OnDropdownChanged);
    }

    void Start() => Refresh();

    void OnDropdownChanged(int _) => Refresh();

    public void Step(int dir)
    {
        int count = dropdown.options.Count;
        if (count == 0) return;

        int next = dropdown.value + dir;
        next = wrap ? (next + count) % count : Mathf.Clamp(next, 0, count - 1);

        dropdown.value = next;
        Refresh();
    }

    public void Refresh()
    {
        if (dropdown.options.Count == 0) return;

        valueText.text = dropdown.options[dropdown.value].text;

        if (!wrap)
        {
            if (leftButton != null) leftButton.interactable = dropdown.value > 0;
            if (rightButton != null) rightButton.interactable = dropdown.value < dropdown.options.Count - 1;
        }
    }
}