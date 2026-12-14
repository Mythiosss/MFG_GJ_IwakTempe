using UnityEngine;

public class Daymanager : MonoBehaviour
{
    public GachaManager gachaManager;
    public string[] storyAfterDay = { "Chapter2_After", "Chapter4_After", "Chapter5_After" };
    public double[] Daytarget;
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

    public double Target
    {
        get
        {
            return Daytarget[Mathf.Min(today, Daytarget.Length) - 1];
        }
    }

    public string Tiername
    {
        get
        {
            return tiername[Mathf.Min(today, tiername.Length) - 1];
        }
    }

    void Start()
    {
        gachaManager.Setday(today);
        Showmachine();
        SaveSystem.Data.scene = gameObject.scene.name;
        SaveSystem.Write();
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
        int finished = today;
        today++;
        time = 0f;
        SaveSystem.Data.day = today;
        CurrencyManager.Instance.Resetcoins();

        if (finished <= storyAfterDay.Length)
        {
            enabled = false;
            gachaManager.enabled = false;
            ClearBalls(); // or they pay into the next day while fading
            string story = storyAfterDay[finished - 1];
            SaveSystem.Data.scene = story;
            SaveSystem.Write();
            SceneFader.Load(story);
            return;
        }

        SaveSystem.Write();
        gachaManager.Setday(today);
        Showmachine();
    }

    void Showmachine()
    {
        if (machines == null || machines.Length == 0) return;

        int index = Mathf.Clamp(today - 1, 0, machines.Length - 1);
        for (int i = 0; i < machines.Length; i++)
        {
            machines[i].SetActive(i == index);
        }

        ClearBalls();
    }

    void ClearBalls()
    {
        foreach (BallPath ball in FindObjectsByType<BallPath>(FindObjectsSortMode.None))
        {
            Destroy(ball.gameObject);
        }
    }
}
