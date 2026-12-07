using UnityEngine;
using UnityEngine.UI;

public class GachaManager : MonoBehaviour
{
    [SerializeField] GachaTable table;
    [SerializeField] GachaRollUI rollUI;
    [SerializeField] Button rollButton;
    [SerializeField] int cost = 100;

    bool rolling;

    void Start()
    {
        rollButton.onClick.AddListener(Roll);
    }

    public void Roll()
    {
        if (rolling) return;
        if (!CurrencyManager.Instance.TrySpend(cost)) return;

        rolling = true;
        rollButton.interactable = false;

        BallData result = table.Roll();
        rollUI.Play(result, table, () =>
        {
            InventoryManager.Instance.Add(result);
            rolling = false;
            rollButton.interactable = true;
        });
    }
}