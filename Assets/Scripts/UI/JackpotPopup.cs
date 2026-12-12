using System.Collections;
using TMPro;
using UnityEngine;

public class JackpotPopup : MonoBehaviour
{
    [SerializeField] private RectTransform content;
    [SerializeField] private RectTransform[] stars;
    [SerializeField] private TMP_Text amountText;
    [SerializeField] private AnimationCurve popCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.7f, 1.15f), new Keyframe(1f, 1f));
    [SerializeField] private float popTime = 0.35f;
    [SerializeField] private float hideTime = 0.2f;
    [SerializeField] private float countTime = 1.2f;
    [SerializeField] private float holdTime = 1.5f;
    [SerializeField] private float spinTime = 1f;
    [SerializeField] private float starFps = 12f;

    private Coroutine showing;
    private float spinClock;

    public void Show(double amount)
    {
        gameObject.SetActive(true);
        spinClock = 0f;
        if (showing != null) StopCoroutine(showing);
        showing = StartCoroutine(Play(amount));
    }

    private IEnumerator Play(double amount)
    {
        amountText.text = CurrencyUI.Money(0f);

        for (float t = 0f; t < popTime; t += Time.unscaledDeltaTime)
        {
            content.localScale = Vector3.one * popCurve.Evaluate(t / popTime);
            yield return null;
        }
        content.localScale = Vector3.one;

        for (float t = 0f; t < countTime; t += Time.unscaledDeltaTime)
        {
            amountText.text = CurrencyUI.Money(System.Math.Round(amount * EaseOut(t / countTime)));
            yield return null;
        }
        amountText.text = CurrencyUI.Money(amount);

        yield return new WaitForSecondsRealtime(holdTime);

        for (float t = 0f; t < hideTime; t += Time.unscaledDeltaTime)
        {
            content.localScale = Vector3.one * (1f - t / hideTime);
            yield return null;
        }

        showing = null;
        gameObject.SetActive(false);
    }

    private void Update()
    {
        spinClock += Time.unscaledDeltaTime;
        // time snapped to whole frames at starFps so the spin looks hand-animated
        float snappedTime = Mathf.Floor(spinClock * starFps) / starFps;
        float progress = (snappedTime % spinTime) / spinTime;
        float angle = 360f * EaseOut(progress);
        for (int i = 0; i < stars.Length; i++)
        {
            // neighbours spin opposite ways
            float direction = i % 2 == 0 ? -1f : 1f;
            stars[i].localRotation = Quaternion.Euler(0f, 0f, angle * direction);
        }
    }

    private static float EaseOut(float p)
    {
        return 1f - (1f - p) * (1f - p) * (1f - p);
    }
}
