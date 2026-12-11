using UnityEngine;

public class Daymanager : MonoBehaviour
{
    public GachaManager gachaManager;
    public DialogueAsset[] Chapter;
    public int[] Daytarget;
    public string[] tiername;

    public int today { get; private set; }
    public float time { get; private set; }
    public static bool Paus
    {
        get { return DialogueManager.Instance != null && DialogueManager.Instance.IsRunning; }
    }


    void OnDestroy()
    {
        Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
    }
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
        Playcapter();
    }

    // Update is called once per frame
    void Update()
    {

        Physics2D.simulationMode = Paus ? SimulationMode2D.Script : SimulationMode2D.FixedUpdate;
        if (Paus)
        {
            return;
        }

        if (DialogueManager.Instance != null && DialogueManager.Instance.IsRunning)
        {
            return;
        }
        time += Time.deltaTime;

        if (CurrencyManager.Instance.Coins >= Target)
        {
            Nextday();
        }
    }

    void Nextday()
    {

        today++;
        Playcapter();
        PlayerPrefs.SetInt("current_day", today);
        time = 0f;

        CurrencyManager.Instance.Resetcoins();
        gachaManager.Setday(today);
    }
    void Playcapter()
    {
        int i = today - 1;
        if (Chapter == null || i >= Chapter.Length)
        {
            return;
        }
        if (Chapter[i] == null)
        {
            return;
        }
        if (DialogueManager.Instance == null)
        {
            return;
        }

        
        string key = "chapter_played_" + today;
        if (PlayerPrefs.GetInt(key, 0) == 1)
        {
            return;
        }

        DialogueManager.Instance.StartDialogue(Chapter[i]);

        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();
    }

}
