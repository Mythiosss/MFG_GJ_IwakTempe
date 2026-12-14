using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BallViewUI : MonoBehaviour
{
    [SerializeField] Image ballImage;
    [SerializeField] TMP_Text ballName;
    public void Setup(BallData ball, double value, float chance)
    {
        ballImage.sprite = ball.sprite;
        ballImage.color = ball.sprite != null ? Color.white : Color.gray;
        ballName.text = ball.displayName + "   <b>" + CurrencyUI.Money(value) + "   " + chance.ToString("0.0", CurrencyUI.Id) + "%</b>";
    }
}
