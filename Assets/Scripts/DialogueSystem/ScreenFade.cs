using System.Collections;
using TMPro;
using UnityEngine;

public class ScreenFade : MonoBehaviour
{
    [SerializeField] private CanvasGroup screen;
    [SerializeField] private CanvasGroup titleGroup;
    [SerializeField] private TMP_Text chapterText;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private float fadeTime = 0.8f;
    [SerializeField] private float titleHold = 2f;

    public IEnumerator FadeIn(string chapter, string title)
    {
        screen.alpha = 1f;
        titleGroup.alpha = 0f;

        if (!string.IsNullOrEmpty(chapter))
        {
            chapterText.text = chapter;
            titleText.text = title;
            yield return Fade(titleGroup, 1f);
            yield return new WaitForSecondsRealtime(titleHold);
            yield return Fade(titleGroup, 0f);
        }

        yield return Fade(screen, 0f);
    }

    public IEnumerator FadeOut()
    {
        titleGroup.alpha = 0f;
        yield return Fade(screen, 1f);
    }

    private IEnumerator Fade(CanvasGroup group, float to)
    {
        float from = group.alpha;
        for (float t = 0f; t < fadeTime; t += Time.unscaledDeltaTime)
        {
            group.alpha = Mathf.Lerp(from, to, t / fadeTime);
            yield return null;
        }
        group.alpha = to;
    }
}
