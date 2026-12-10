using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DayUI : MonoBehaviour
{
    public Daymanager Daymanager;
    public TMP_Text Title;
    public TMP_Text Targettext;
    public TMP_Text Timertext;
    public Slider Slider;
    private int day = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    // Update is called once per frame
    void Update()
    {

        if (day != Daymanager.today)
        {
            day = Daymanager.today;
            Title.text = "DAY " + Daymanager.today;
            Targettext.text = "Target $" + Shortmoney(Daymanager.Target);
        }

        Slider.value = (float)CurrencyManager.Instance.Coins / Daymanager.Target;
        int hasil = (int)Daymanager.time;
        Timertext.text = (hasil / 60).ToString("00") + ":" + (hasil % 60).ToString("00");
    }

    string Shortmoney(int v)
    {
        if (v >= 1000000000) return (v / 1000000000f).ToString("0.0") + "B";
        if (v >= 1000000) return (v / 1000000f).ToString("0.0") + "M";
        if (v >= 1000) return (v / 1000f).ToString("0.0") + "K";
        return v.ToString();
    }
}
