using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class UpgradeUI : MonoBehaviour
{
    [SerializeField] Upgradetipe type;
    [SerializeField] TMP_Text Tlevel;
    [SerializeField] TMP_Text TCost;
    [SerializeField] Button BBuy;

    void Start()
    {
        Upgrademanager.Instance.Onchanged += Refresh;
        Refresh();
    }

    void Refresh()
    {
        Upgrademanager up = Upgrademanager.Instance;
        bool maxed = up.Ismax(type);



        if (type == Upgradetipe.AutoDrop)
        {
            Tlevel.text = maxed ? "Max" : "One time";
            TCost.text = maxed ? "BOUGHT" : GachaFormat.Money(up.Getcost(type));
        }

        else
        {
            Tlevel.text = "Lv " + up.Getlevel(type) + "/" + up.Getmaxlvl(type);
            TCost.text = maxed ? "MAX" : GachaFormat.Money(up.Getcost(type));
        }

        BBuy.interactable = up.Buyable(type);
    }
    public void Trybuy()
    {
        Upgrademanager.Instance.Buy(type);
    }
}
