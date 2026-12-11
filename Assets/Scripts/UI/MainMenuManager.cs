using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private string gameScene = "Game";
    [SerializeField] private string settingsScene = "Settings";

    bool settingsOpen;

    public bool HasSave => SaveSystem.HasSave;

    void OnEnable()
    {
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    void OnDisable()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    public void NewGame()
    {
        SaveSystem.NewGame();
        SceneManager.LoadScene(gameScene);
    }

    public void LoadGame()
    {
        if (!SaveSystem.Load()) return;
        SceneManager.LoadScene(gameScene);
    }

    public void OpenSettings()
    {
        if (settingsOpen) return;
        settingsOpen = true;
        SceneManager.LoadSceneAsync(settingsScene, LoadSceneMode.Additive);
    }

    void OnSceneUnloaded(Scene scene)
    {
        if (scene.name == settingsScene) settingsOpen = false;
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}