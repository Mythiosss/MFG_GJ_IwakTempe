using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// black overlay that survives scene loads; its look lives in Resources/SceneFader.prefab
public class SceneFader : MonoBehaviour
{
    [SerializeField] private CanvasGroup screen;
    [SerializeField] private float fadeTime = 0.5f;

    private static SceneFader instance;
    private bool busy;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Spawn()
    {
        instance = Instantiate(Resources.Load<SceneFader>("SceneFader"));
        DontDestroyOnLoad(instance.gameObject);
        instance.StartCoroutine(instance.Run(null));
    }

    public static void Load(string scene) => Transition(() => SceneManager.LoadSceneAsync(scene));

    // fade to black, apply the change, fade back in; ignored while a fade is already running
    public static void Transition(Func<AsyncOperation> change)
    {
        if (!instance.busy) instance.StartCoroutine(instance.Run(change));
    }

    private IEnumerator Run(Func<AsyncOperation> change)
    {
        busy = true;
        screen.blocksRaycasts = true;
        if (change != null)
        {
            yield return Fade(1f);
            yield return change();
        }
        yield return Fade(0f);
        screen.blocksRaycasts = false;
        busy = false;
    }

    private IEnumerator Fade(float to)
    {
        while (!Mathf.Approximately(screen.alpha, to))
        {
            // capped so the long first frame after a load doesn't skip the fade
            float step = Mathf.Min(Time.unscaledDeltaTime, 0.05f) / fadeTime;
            screen.alpha = Mathf.MoveTowards(screen.alpha, to, step);
            yield return null;
        }
    }
}
