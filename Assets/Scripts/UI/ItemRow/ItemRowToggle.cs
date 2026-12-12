using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemRowToggle : MonoBehaviour
{
    [SerializeField] Toggle toggle;

    [Header("ON")]
    [SerializeField] Button onButton;
    [SerializeField] TMP_Text onText;

    [Header("OFF")]
    [SerializeField] Button offButton;
    [SerializeField] TMP_Text offText;

    [Header("Text Colors")]
    [SerializeField] Color selectedTextColor = Color.white;
    [SerializeField] Color unselectedTextColor = Color.black;

    void OnEnable()
    {
        toggle.onValueChanged.AddListener(OnToggleChanged);
        Refresh();
    }

    void OnDisable()
    {
        toggle.onValueChanged.RemoveListener(OnToggleChanged);
    }

    void Start() => Refresh();

    void OnToggleChanged(bool _) => Refresh();

    public void Set(bool value)
    {
        toggle.isOn = value;
        Refresh();
    }

    public void Refresh()
    {
        bool isOn = toggle.isOn;

        onButton.interactable = !isOn;
        offButton.interactable = isOn;

        onText.color = isOn ? selectedTextColor : unselectedTextColor;
        offText.color = isOn ? unselectedTextColor : selectedTextColor;
    }
}