using UnityEngine;

public class Daymanager : MonoBehaviour
{
    public GachaManager gachaManager;

    public int[] Daytarget;
    public string[] tiername;

    public int today { get; private set; }
    public float time { get; private set; }
    void Awake()
    {
        today = PlayerPrefs.GetInt("current_day", 1);
    }

    public int Target
    {
        get
        {
            int i = today - 1;
            if (i >= Daytarget.Length)
            {
                i = Daytarget.Length - 1;
            }
            return Daytarget[i];
        }
    }
    public string Tiername
    {
        get
        {
            int index = today - 1;
            if (index >= tiername.Length)
            {
                index = tiername.Length - 1;
            }
            return tiername[index];
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gachaManager.Setday(today);
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;

        if (CurrencyManager.Instance.Coins >= Target)
        {
            Nextday();
        }
    }

    void Nextday()
    {
        today++;
        PlayerPrefs.SetInt("current_day", today);
        time = 0f;

        CurrencyManager.Instance.Resetcoins();
        gachaManager.Setday(today);
    }
}
