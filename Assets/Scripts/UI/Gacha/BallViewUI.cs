using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BallViewUI : MonoBehaviour
{
    [SerializeField] Image ballImage;
    [SerializeField] TMP_Text ballName;
    [SerializeField] CanvasGroup group;

    public void Setup(GachaTier.Entry e, float chance, bool unlocked)
    {
        ballImage.sprite = e.ball.sprite;
        ballImage.color = e.ball.sprite != null ? Color.white : Color.gray;
        group.alpha = unlocked ? 1f : 0.4f;
        string right = unlocked
            ? $"<b>{chance.ToString("0.0", GachaFormat.Id)}%</b>"
            : $"<b>Lv {e.unlockLevel}</b>";
        ballName.text = $"{e.ball.displayName} {GachaFormat.Money(e.ball.value)} {right}";
    }
}

public static class GachaFormat
{
    public static readonly System.Globalization.CultureInfo Id = new System.Globalization.CultureInfo("id-ID");

    public static string Money(int v) => "$" + v.ToString("N0", Id);
}