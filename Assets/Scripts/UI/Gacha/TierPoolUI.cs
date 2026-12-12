using UnityEngine;

public class TierPoolUI : MonoBehaviour
{
    [SerializeField] GachaManager manager;
    [SerializeField] Transform cardParent;
    [SerializeField] GachaTierCardView cardPrefab;
    [SerializeField] GameObject[] upgradeCards;

    GachaTierCardView[] cards;

    private bool isUnlocked;

    void Start()
    {
        cards = new GachaTierCardView[manager.Tiers.Count];
        for (int i = 0; i < cards.Length; i++)
            cards[i] = Instantiate(cardPrefab, cardParent);

        manager.OnChanged += Refresh;
        ShowTierPool();
    }

    void OnDestroy()
    {
        if (manager != null) manager.OnChanged -= Refresh;
    }

    public void ShowTierPool()
    {
        isUnlocked = true;
        SetTierCards(true);
        SetUpgradeCards(false);
        Refresh();
    }

    public void ShowUpgrade()
    {
        isUnlocked = false;
        SetTierCards(false);
        SetUpgradeCards(true);
    }

    void SetTierCards(bool active)
    {
        for (int i = 0; i < cards.Length; i++)
            cards[i].gameObject.SetActive(active);
    }

    void SetUpgradeCards(bool active)
    {
        for (int i = 0; i < upgradeCards.Length; i++)
            if (upgradeCards[i] != null) upgradeCards[i].SetActive(active);
    }

    void Refresh()
    {
        for (int i = 0; i < cards.Length; i++)
        {
            GachaTier tier = manager.Tiers[i];
            bool canShow = isUnlocked && manager.CurrentDay >= tier.unlockDay;
            cards[i].gameObject.SetActive(canShow);
            if (canShow)
                cards[i].Refresh(manager, tier);
        }
    }
}