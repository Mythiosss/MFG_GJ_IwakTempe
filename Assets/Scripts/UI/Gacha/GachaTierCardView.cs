using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GachaTierCardView : MonoBehaviour
{
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text costText;
    [SerializeField] TMP_Text infoText;
    [SerializeField] TMP_Text selectButtonText;
    [SerializeField] TMP_Text luckButtonText;
    [SerializeField] Transform chipParent;
    [SerializeField] BallViewUI chipPrefab;
    [SerializeField] Button selectButton;
    [SerializeField] Button luckButton;
    [SerializeField] CanvasGroup group;
    [SerializeField] Image selectedOutlineImage;

    GachaManager manager;
    GachaTier tier;

    public void Refresh(GachaManager mgr, GachaTier t)
    {
        manager = mgr;
        tier = t;

        int luck = mgr.GetLuck(t);
        bool open = mgr.IsTierUnlocked(t);
        bool selected = open && mgr.Selected == t;
        bool hasLuck = open && t.maxLevel > 0;
        bool maxed = luck >= t.maxLevel;

        titleText.text = t.tierName;
        costText.text = t.cost <= 0 ? "Free" : CurrencyUI.Money(t.cost);

        for (int i = chipParent.childCount - 1; i >= 0; i--)
        {
            Destroy(chipParent.GetChild(i).gameObject);
        }

        foreach (var e in t.entries)
        {
            if (e.ball == null) continue;
            Instantiate(chipPrefab, chipParent).Setup(e, t.GetChance(e, luck), t.IsUnlocked(e, luck));
        }

        group.alpha = open ? 1f : 0.5f;

        if (selectedOutlineImage != null)
        {
            selectedOutlineImage.gameObject.SetActive(selected);
        }

        if (!open)
        {
            infoText.text = "Unlocks on Day " + t.unlockDay;
        }
        else if (t.maxLevel > 0)
        {
            infoText.text = "Lv " + luck + "/" + t.maxLevel;
        }
        else
        {
            infoText.text = "";
        }

        selectButton.gameObject.SetActive(open);
        selectButton.interactable = !selected;
        selectButtonText.text = selected ? "Selected" : "Select Tier";

        luckButton.gameObject.SetActive(hasLuck);
        luckButton.interactable = !maxed;
        luckButtonText.text = maxed ? "Pool Luck MAX" : "Pool Luck " + CurrencyUI.Money(t.LuckUpgradeCost(luck));
    }

    public void OnSelectClicked()
    {
        if (manager != null) manager.SelectTier(tier);
    }

    public void OnLuckClicked()
    {
        if (manager != null) manager.UpgradeLuck(tier);
    }
}