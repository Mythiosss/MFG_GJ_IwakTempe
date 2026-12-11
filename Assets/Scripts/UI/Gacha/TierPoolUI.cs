using UnityEngine;

public class TierPoolUI : MonoBehaviour
{
    [SerializeField] GachaManager manager;
    [SerializeField] Transform cardParent;
    [SerializeField] GachaTierCardView cardPrefab;
    [SerializeField] GameObject[] upgradeCards;

    GachaTierCardView[] cards;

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
        SetTierCards(true);
        SetUpgradeCards(false);
        Refresh();
    }

    public void ShowUpgrade()
    {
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
            cards[i].Refresh(manager, manager.Tiers[i]);
    }
}