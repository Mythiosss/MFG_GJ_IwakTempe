using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFader : MonoBehaviour
{
    [SerializeField] private CanvasGroup screen;
    [SerializeField] private float fadeTime = 0.5f;

    private static SceneFader instance;
    private bool busy;
    private float duration;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Spawn()
    {
        instance = Instantiate(Resources.Load<SceneFader>("SceneFader"));
        DontDestroyOnLoad(instance.gameObject);
        instance.StartCoroutine(instance.Run(null, instance.fadeTime));
    }

    public static void Load(string scene, float seconds = 0f) => Transition(() => SceneManager.LoadSceneAsync(scene), seconds);

    public static void Transition(Func<AsyncOperation> change, float seconds = 0f)
    {
        if (!instance.busy) instance.StartCoroutine(instance.Run(change, seconds > 0f ? seconds : instance.fadeTime));
    }

    private IEnumerator Run(Func<AsyncOperation> change, float seconds)
    {
        duration = seconds;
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
            float step = Mathf.Min(Time.unscaledDeltaTime, 0.05f) / duration;
            screen.alpha = Mathf.MoveTowards(screen.alpha, to, step);
            yield return null;
        }
    }
}
