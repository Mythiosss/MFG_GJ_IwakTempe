using UnityEngine;
using UnityEngine.UI;

public class TierPoolUI : MonoBehaviour
{
    [SerializeField] private GachaManager manager;
    [SerializeField] private Transform cardParent;
    [SerializeField] private GachaTierCardView cardPrefab;
    [SerializeField] private GameObject[] upgradeCards;
    [SerializeField] private Button tierPollButton;
     [SerializeField] private Button upgradeButton;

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
        tierPollButton.interactable = false;
        upgradeButton.interactable = true;
    }

    public void ShowUpgrade()
    {
        isUnlocked = false;
        SetTierCards(false);
        SetUpgradeCards(true);
        tierPollButton.interactable = true;
        upgradeButton.interactable = false;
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