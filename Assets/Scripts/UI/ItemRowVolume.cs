using UnityEngine;
using UnityEngine.UI;

public class ItemRowVolume : MonoBehaviour
{
    [SerializeField] Slider slider;
    [SerializeField] Image[] segments;
    [SerializeField] Button leftButton;
    [SerializeField] Button rightButton;

    [SerializeField] Sprite fil;
    [SerializeField] Sprite notFill;

    int Steps => segments.Length;

    void OnEnable()
    {
        slider.onValueChanged.AddListener(OnSliderChanged);
        Refresh();
    }

    void OnDisable()
    {
        slider.onValueChanged.RemoveListener(OnSliderChanged);
    }

    void Start() => Refresh();

    void OnSliderChanged(float _) => Refresh();

    public void Step(int dir)
    {
        int current = Mathf.RoundToInt(slider.value * Steps);
        int next = Mathf.Clamp(current + dir, 0, Steps);
        slider.value = (float)next / Steps;
        Refresh();
    }

    public void Refresh()
    {
        int filled = Mathf.RoundToInt(slider.value * Steps);

        for (int i = 0; i < segments.Length; i++)
            segments[i].sprite = i < filled ? fil : notFill;

        if (leftButton != null) leftButton.interactable = filled > 0;
        if (rightButton != null) rightButton.interactable = filled < Steps;
    }
}