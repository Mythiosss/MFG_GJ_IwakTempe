using System.Globalization;
using TMPro;
using UnityEngine;

public class CurrencyUI : MonoBehaviour
{
    [SerializeField] TMP_Text coinText;

    public static CultureInfo Id = new CultureInfo("id-ID");

    void Start()
    {
        CurrencyManager.Instance.OnChanged += Refresh;
        Refresh(CurrencyManager.Instance.Coins);
    }

    void OnDestroy()
    {
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnChanged -= Refresh;
        }
    }

    void Refresh(float coins)
    {
        coinText.text = Compact(coins);
    }

    public static string Money(float v)
    {
        return "$" + Compact(v);
    }

    public static string Compact(float v)
    {
        if (v >= 1000000f)
        {
            return Cut(v / 1000000f) + "M";
        }
        if (v >= 1000f)
        {
            return Cut(v / 1000f) + "K";
        }
        return v.ToString("0.##", Id);
    }

    static string Cut(float v)
    {
        float result = Mathf.Floor(v * 10f) / 10f;
        return result.ToString("0.#", Id);
    }
}