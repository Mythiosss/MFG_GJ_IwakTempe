using TMPro;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;


public class UpgradeUI : MonoBehaviour
{
    [SerializeField] Upgradetipe type;
    [SerializeField] TMP_Text Tlevel;
    [SerializeField] TMP_Text TCost;
    [SerializeField] Button BBuy;
    [SerializeField] Image Bimage;
    [SerializeField] TMP_Text Btex;
    [SerializeField] Sprite On;
    [SerializeField] Sprite Off;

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
            TCost.text = maxed ? "BOUGHT" : CurrencyUI.Money(up.Getcost(type));
        }

        if (type == Upgradetipe.AutoDrop && maxed)
        {
           
            Tlevel.text = "Max";
            TCost.text = "BOUGHT";
            Btex.text = "";
            Bimage.sprite = up.Autoon ? On : Off;
            BBuy.interactable = true;
            return;
        }
        else if (type == Upgradetipe.AutoDrop)
        {
           
            TCost.text = CurrencyUI.Money(up.Getcost(type));
            BBuy.interactable = up.Buyable(type);
           
        }
        else
        {
            Tlevel.text = "Lv " + up.Getlevel(type) + "/" + up.Getmaxlvl(type);
            TCost.text = maxed ? "MAX" : CurrencyUI.Money(up.Getcost(type));
        }

        BBuy.interactable = up.Buyable(type);
        
    }
    public void Trybuy()
    {
        if (type == Upgradetipe.AutoDrop && Upgrademanager.Instance.Ismax(type))
        {
            Upgrademanager.Instance.Setauto(!Upgrademanager.Instance.Autoon);
            return;
        }
        Upgrademanager.Instance.Buy(type);
    }
}
