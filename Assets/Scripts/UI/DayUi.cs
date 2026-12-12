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
            Targettext.text = "Target " + CurrencyUI.Money(Daymanager.Target);
        }

        Slider.value = (float)(CurrencyManager.Instance.Coins / Daymanager.Target);
        int hasil = (int)Daymanager.time;
        Timertext.text = (hasil / 60).ToString("00") + ":" + (hasil % 60).ToString("00");
    }
}
