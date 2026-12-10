using TMPro;
using UnityEngine;

public class CurrencyUI : MonoBehaviour
{
    [SerializeField] TMP_Text coinText;

    void Start()
    {
        CurrencyManager.Instance.OnChanged += Refresh;
        Refresh(CurrencyManager.Instance.Coins);
    }

    void OnDestroy()
    {
        if (CurrencyManager.Instance != null) CurrencyManager.Instance.OnChanged -= Refresh;
    }

    void Refresh(int coins)
    {
        coinText.text = coins.ToString("N0");
    }
}