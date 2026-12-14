using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public static MainMenuManager Instance { get; private set; }

    [SerializeField] string gameSceneName = "Game";
    [SerializeField] string settingsSceneName = "Settings";
    [SerializeField] string firstStorySceneName = "Chapter1";

    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject continueButton;

    bool settingsOpen;

    public bool HasSave => SaveSystem.HasSave;

    void Awake()
    {
        Instance = this;
    }

    void OnEnable()
    {
        SceneManager.sceneUnloaded += OnSceneUnloaded;
        RefreshContinueButton();
    }

    void OnDisable()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void RefreshContinueButton()
    {
        if (continueButton != null)
            continueButton.SetActive(HasSave);
    }

    public void NewGame()
    {
        SaveSystem.NewGame();
        SceneFader.Load(firstStorySceneName);
    }

    public void LoadGame()
    {
        if (!HasSave) return;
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

    void OnSceneUnloaded(Scene scene)
    {
        if (scene.name == settingsSceneName) settingsOpen = false;
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}