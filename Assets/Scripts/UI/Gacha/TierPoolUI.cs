using UnityEngine;

public class TierPoolUI : MonoBehaviour
{
    [SerializeField] GachaManager manager;
    [SerializeField] Transform cardParent;
    [SerializeField] GachaTierCardView cardPrefab;

    GachaTierCardView[] cards;

    void Start()
    {
        cards = new GachaTierCardView[manager.Tiers.Count];
        for (int i = 0; i < cards.Length; i++)
            cards[i] = Instantiate(cardPrefab, cardParent);

        manager.OnChanged += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (manager != null) manager.OnChanged -= Refresh;
    }

    void Refresh()
    {
        for (int i = 0; i < cards.Length; i++)
            cards[i].Refresh(manager, manager.Tiers[i]);
    }
}