using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GachaItemView : MonoBehaviour
{
    [SerializeField] Image background;
    [SerializeField] Image icon;
    [SerializeField] TMP_Text nameText;

    public void Setup(BallData ball, Color rarityColor)
    {
        icon.sprite = ball.sprite;
        nameText.text = ball.displayName;
        background.color = rarityColor;
    }
}