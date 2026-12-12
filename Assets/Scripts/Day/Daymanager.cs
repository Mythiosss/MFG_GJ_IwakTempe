using UnityEngine;

public class Daymanager : MonoBehaviour
{
    public GachaManager gachaManager;
    public DialogueAsset[] Chapter;
    public int[] Daytarget;
    public string[] tiername;
    public GameObject[] machines;



    public int today { get; private set; }
    public float time { get; private set; }
    public static bool Paus
    {
        get { return DialogueManager.Instance != null && DialogueManager.Instance.IsRunning; }
    }
void Awake()
    {
        today = SaveSystem.Data.day;
    }

    void OnDestroy()
    {
        Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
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

    void Start()
    {
        gachaManager.Setday(today);
        Showmachine();
        Playcapter();
    }

    void Update()
    {
        Physics2D.simulationMode = Paus ? SimulationMode2D.Script : SimulationMode2D.FixedUpdate;
        if (Paus)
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
        SaveSystem.Data.day = today;
        time = 0f;

        CurrencyManager.Instance.Resetcoins();
        SaveSystem.Write();
        gachaManager.Setday(today);
        Showmachine();
        Playcapter(); 
    }

    void Showmachine()
    {
        if (machines == null || machines.Length == 0) return;

        int index = Mathf.Clamp(today - 1, 0, machines.Length - 1);
        for (int i = 0; i < machines.Length; i++)
        {
            machines[i].SetActive(i == index);
        }

        // balls still falling belong to the old board
        foreach (BallPath ball in FindObjectsByType<BallPath>(FindObjectsSortMode.None))
        {
            Destroy(ball.gameObject);
        }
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
