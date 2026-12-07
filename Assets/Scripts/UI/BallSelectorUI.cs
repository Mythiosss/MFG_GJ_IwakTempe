using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BallSelectorUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text infoText;

    void Start()
    {
        InventoryManager.Instance.OnChanged += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (InventoryManager.Instance != null) InventoryManager.Instance.OnChanged -= Refresh;
    }

    void Step(int direction)
    {
        var owned = InventoryManager.Instance.GetOwned();
        if (owned.Count == 0) return;

        int index = owned.IndexOf(InventoryManager.Instance.Selected);
        index = (index + direction + owned.Count) % owned.Count;
        InventoryManager.Instance.Select(owned[index]);
    }

    void Refresh()
    {
        var inv = InventoryManager.Instance;
        BallData ball = inv.Selected;

        icon.enabled = ball != null;
        if (ball == null)
        {
            nameText.text = "There’s no ball yet";
            infoText.text = "";
            return;
        }

        icon.sprite = ball.sprite;
        nameText.text = ball.displayName;
        infoText.text = $"{ball.rarity}  |  x{ball.multiplier}  |  Jumlah: {inv.Count(ball)}";
    }
    public void Next()
    {
        Step(1);
    }

    public void Previous()
    {
        Step(-1);
    }
}