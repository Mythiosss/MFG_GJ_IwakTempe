using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public static MainMenuManager Instance { get; private set; }

    [SerializeField] string gameSceneName = "Game";
    [SerializeField] string settingsSceneName = "Settings";
    [SerializeField] string firstStorySceneName = "Chapter1";

    [SerializeField] GameObject menuPanel;
    [SerializeField] GameObject creditsPanel;

    bool settingsOpen;

    public bool HasSave => SaveSystem.HasSave;

    void Awake()
    {
        Instance = this;
        if (creditsPanel != null) creditsPanel.SetActive(false);
        if (menuPanel != null) menuPanel.SetActive(true);
    }

    void OnEnable()
    {
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    void OnDisable()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void NewGame()
    {
        SaveSystem.NewGame();
        SceneFader.Load(firstStorySceneName);
    }

    public void LoadGame()
    {
        if (!SaveSystem.Load()) return;
        string saved = SaveSystem.Data.scene;
        SceneFader.Load(string.IsNullOrEmpty(saved) ? gameSceneName : saved);
    }

    public void OpenSettings()
    {
        if (settingsOpen) return;
        SceneFader.Transition(() =>
        {
            settingsOpen = true;
            return SceneManager.LoadSceneAsync(settingsSceneName, LoadSceneMode.Additive);
        });
    }

    public void OpenCredits()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    public void CloseCredits()
    {
        creditsPanel.SetActive(false);
        if (menuPanel != null) menuPanel.SetActive(true);
    }

    void OnSceneUnloaded(Scene scene)
    {
        if (scene.name == settingsSceneName) settingsOpen = false;
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}