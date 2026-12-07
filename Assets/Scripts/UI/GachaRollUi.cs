using System.Collections;
using TMPro;
using UnityEngine;

public class GachaRollUI : MonoBehaviour
{
    [SerializeField] RectTransform viewport;
    [SerializeField] RectTransform content;
    [SerializeField] GachaItemView itemPrefab;
    [SerializeField] TMP_Text resultText;
    [SerializeField] float slotHeight = 150f;
    [SerializeField] int itemCount = 40;
    [SerializeField] float duration = 4f;

    Coroutine routine;

    public void Play(BallData result, GachaTable table, System.Action onFinished)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(RollRoutine(result, table, onFinished));
    }

    IEnumerator RollRoutine(BallData result, GachaTable table, System.Action onFinished)
    {
        resultText.text = "";

        for (int i = content.childCount - 1; i >= 0; i--)
        {
            Destroy(content.GetChild(i).gameObject);
        }

        viewport.sizeDelta = new Vector2(viewport.sizeDelta.x, slotHeight * 3f);

        content.anchorMin = new Vector2(0f, 1f);
        content.anchorMax = new Vector2(1f, 1f);
        content.pivot = new Vector2(0.5f, 1f);
        content.sizeDelta = new Vector2(0f, slotHeight * itemCount);
        content.anchoredPosition = Vector2.zero;

        int resultIndex = itemCount - 2;
        var balls = table.Balls;

        for (int i = 0; i < itemCount; i++)
        {
            BallData ball = i == resultIndex ? result : balls[Random.Range(0, balls.Count)];

            GachaItemView view = Instantiate(itemPrefab, content);
            var rt = (RectTransform)view.transform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(0f, slotHeight);
            rt.anchoredPosition = new Vector2(0f, -i * slotHeight);
            view.Setup(ball, table.GetColor(ball.rarity));
        }

        float targetY = (resultIndex - 1) * slotHeight;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float x = Mathf.Clamp01(elapsed / duration);
            float eased = 1f - Mathf.Pow(1f - x, 4f);
            content.anchoredPosition = new Vector2(0f, Mathf.Lerp(0f, targetY, eased));
            yield return null;
        }

        content.anchoredPosition = new Vector2(0f, targetY);
        resultText.text = $"{result.displayName}\n({result.rarity} x{result.multiplier})";
        routine = null;
        onFinished?.Invoke();
    }
}