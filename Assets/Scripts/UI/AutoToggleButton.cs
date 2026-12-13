using UnityEngine;
using UnityEngine.UI;

public class AutoToggleButton : MonoBehaviour
{
    [SerializeField] Button button;
    [SerializeField] Image image;
    [SerializeField] Sprite on;
    [SerializeField] Sprite off;

    void Start()
    {
        button.onClick.AddListener(Toggle);
        Upgrademanager.Instance.Onchanged += Refresh;
        Refresh();
    }

    void Toggle() => Upgrademanager.Instance.Setauto(!Upgrademanager.Instance.Autoon);

    void Refresh()
    {
        button.interactable = Upgrademanager.Instance.Autodrop;
        image.sprite = Upgrademanager.Instance.Autorunning ? on : off;
    }
}
