using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private RectTransform slideTarget;

    [Header("Animation")]
    [SerializeField] private float slideDuration = 0.35f;
    [SerializeField] private float slideDistance = 2000f;

    private Vector2 shownPosition;
    private Vector2 hiddenPosition;

    private bool isPaused = false;
    private bool isAnimating = false;

    private void Start()
    {
        isPaused = false;
        Time.timeScale = 1f;

        shownPosition = slideTarget.anchoredPosition;
        hiddenPosition = shownPosition + Vector2.left * slideDistance;

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isAnimating)
            {
                return;
            }

            if (isPaused && IsSceneLoaded("Settings"))
            {
                return;
            }

            if (isPaused)
            {
                ContinueGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        if (isAnimating) return;

        isPaused = true;
        Time.timeScale = 0f;

        slideTarget.anchoredPosition = hiddenPosition;
        pausePanel.SetActive(true);

        StartCoroutine(SlideIn());
    }

    public void ContinueGame()
    {
        if (isAnimating) return;

        isPaused = false;
        StartCoroutine(SlideOut());
    }

    private IEnumerator SlideIn()
    {
        yield return StartCoroutine(Slide(hiddenPosition, shownPosition));
    }

    private IEnumerator SlideOut()
    {
        yield return StartCoroutine(Slide(shownPosition, hiddenPosition));

        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    private IEnumerator Slide(Vector2 from, Vector2 to)
    {
        isAnimating = true;
        float timer = 0f;

        while (timer < slideDuration)
        {
            timer += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, timer / slideDuration);
            slideTarget.anchoredPosition = Vector2.Lerp(from, to, t);
            yield return null;
        }

        slideTarget.anchoredPosition = to;
        isAnimating = false;
    }

    public void OpenSettings()
    {
        if (!IsSceneLoaded("Settings"))
        {
            SceneManager.LoadScene("Settings", LoadSceneMode.Additive);
        }
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
    }

    private bool IsSceneLoaded(string sceneName)
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (scene.name == sceneName && scene.isLoaded)
            {
                return true;
            }
        }
        return false;
    }
}