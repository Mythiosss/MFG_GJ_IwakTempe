using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BallViewUI : MonoBehaviour
{
    [SerializeField] Image ballImage;
    [SerializeField] TMP_Text ballName;
    [SerializeField] CanvasGroup group;

    public void Setup(GachaTier.Entry e, double value, float chance, bool unlocked)
    {
        ballImage.sprite = e.ball.sprite;
        ballImage.color = e.ball.sprite != null ? Color.white : Color.gray;
        group.alpha = unlocked ? 1f : 0.4f;

        string right;
        if (unlocked)
        {
            right = "<b>" + chance.ToString("0.0", CurrencyUI.Id) + "%</b>";
        }
        else
        {
            right = "<b>Lv " + e.unlockLevel + "</b>";
        }

        ballName.text = e.ball.displayName + "|" + CurrencyUI.Money(value) + "|" + right;
    }
}