using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GachaTierCardView : MonoBehaviour
{
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text costText;
    [SerializeField] TMP_Text infoText;
    [SerializeField] TMP_Text luckButtonText;
    [SerializeField] Transform chipParent;
    [SerializeField] BallViewUI chipPrefab;
    [SerializeField] Button selectButton;
    [SerializeField] Button luckButton;
    [SerializeField] CanvasGroup group;

    GachaManager manager;
    GachaTier tier;

    public void Refresh(GachaManager gachaManager, GachaTier gachaTier)
    {
        manager = gachaManager;
        tier = gachaTier;

        bool dayMatch = gachaManager.CurrentDay >= gachaTier.unlockDay;
        gameObject.SetActive(dayMatch);
        if (!dayMatch) return;

        int luck = gachaManager.GetLuck(gachaTier);
        bool open = gachaManager.IsTierUnlocked(gachaTier);
        bool selected = open && gachaManager.Selected == gachaTier;
        bool hasLuck = open && gachaTier.maxLevel > 0;
        bool maxed = luck >= gachaTier.maxLevel;

        titleText.text = gachaTier.tierName;
        costText.text = gachaTier.cost <= 0 ? "Free" : CurrencyUI.Money(gachaTier.cost);

        int used = 0;
        foreach (var e in gachaTier.entries)
        {
            float chance = gachaTier.GetChance(e, luck);
            if (chance <= 0f) continue;
            BallViewUI chip = used < chipParent.childCount
                ? chipParent.GetChild(used).GetComponent<BallViewUI>()
                : Instantiate(chipPrefab, chipParent);
            chip.gameObject.SetActive(true);
            chip.Setup(e.ball, gachaTier.Value(e.ball, gachaManager.CurrentDay), chance);
            used++;
        }

        for (int i = used; i < chipParent.childCount; i++)
            chipParent.GetChild(i).gameObject.SetActive(false);

        group.alpha = open ? 1f : 0.5f;

        if (!open)
        {
            infoText.text = gachaManager.CurrentDay < gachaTier.unlockDay
                ? "Unlocks on Day " + gachaTier.unlockDay
                : "Reach " + CurrencyUI.Money(gachaTier.unlockMoney);
        }
        else if (gachaTier.maxLevel > 0)
        {
            infoText.text = "Lv " + luck + "/" + gachaTier.maxLevel;
        }
        else
        {
            infoText.text = "";
        }

        infoText.transform.parent.gameObject.SetActive(infoText.text != "");

        selectButton.gameObject.SetActive(open);
        selectButton.interactable = !selected;

        luckButton.gameObject.SetActive(hasLuck);
        luckButton.interactable = !maxed;
        luckButtonText.text = maxed ? "MAX" : CurrencyUI.Money(gachaTier.LuckUpgradeCost(luck));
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