using System;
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

    void Refresh(double coins)
    {
        coinText.text = Compact(coins);
    }

    public static string Money(double v)
    {
        return "$" + Compact(v);
    }

    public static string Compact(double v)
    {
        if (v >= 1e9) return Cut(v / 1e9) + "B";
        if (v >= 1e6) return Cut(v / 1e6) + "M";
        // whole number below a million, so a price never looks affordable when it isn't
        if (v >= 1e3) return Math.Floor(v).ToString("N0", Id);
        return v.ToString("0.##", Id);
    }

    static string Cut(double v)
    {
        return (Math.Floor(v * 10) / 10).ToString("0.#", Id);
    }
}