using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class CreditsScroller : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [System.Serializable]
    public class CreditEntry
    {
        public string role;
        [TextArea] public string[] names;
    }

    [Header("Content")]
    [SerializeField] string title = "Plinzko";
    [SerializeField] int titleSizePercent = 250;
    [SerializeField] List<CreditEntry> creditEntries = new List<CreditEntry>();
    [SerializeField] int spaceBetweenGroups = 2;

    [Header("References")]
    [SerializeField] TMP_Text creditsText;
    [SerializeField] RectTransform textRect;
    [SerializeField] RectTransform panel;

    [Header("Scroll")]
    [SerializeField] float textWidth = 1200f;
    [SerializeField] float scrollSpeed = 60f;
    [SerializeField] float fastForwardMultiplier = 3f;
    [SerializeField] float holdThreshold = 0.2f;

    float startY;
    float endY;
    bool running;
    bool paused;
    bool pointerDown;
    bool holding;
    float pointerDownTime;

    void OnEnable()
    {
        running = false;
        paused = false;
        pointerDown = false;
        holding = false;

        textRect.anchoredPosition = new Vector2(textRect.anchoredPosition.x, -9999f);
        BuildText();
        StartCoroutine(InitPosition());
    }

    void BuildText()
    {
        StringBuilder sb = new StringBuilder();

        if (!string.IsNullOrEmpty(title))
        {
            sb.AppendLine($"<size={titleSizePercent}%><b>{title}</b></size>");
            sb.AppendLine();
            sb.AppendLine();
        }

        for (int e = 0; e < creditEntries.Count; e++)
        {
            CreditEntry entry = creditEntries[e];
            sb.AppendLine($"<size=140%><b>{entry.role}</b></size>");

            for (int n = 0; n < entry.names.Length; n++)
            {
                sb.AppendLine(entry.names[n]);
            }

            if (e < creditEntries.Count - 1)
            {
                for (int i = 0; i < spaceBetweenGroups; i++) sb.AppendLine();
            }
        }

        creditsText.text = sb.ToString();
    }

    IEnumerator InitPosition()
    {
        yield return null;
        yield return null;

        creditsText.ForceMeshUpdate();

        float textHeight = creditsText.GetPreferredValues(textWidth, 0f).y;
        textRect.sizeDelta = new Vector2(textWidth, textHeight);

        startY = -textHeight;
        endY = panel.rect.height;

        textRect.anchoredPosition = new Vector2(textRect.anchoredPosition.x, startY);
        running = true;
    }

    void Update()
    {
        if (!running) return;

        if (pointerDown && !holding && Time.unscaledTime - pointerDownTime >= holdThreshold)
        {
            holding = true;
        }

        if (paused && !holding) return;

        float speed = scrollSpeed * (holding ? fastForwardMultiplier : 1f);

        Vector2 pos = textRect.anchoredPosition;
        pos.y += speed * Time.unscaledDeltaTime;
        textRect.anchoredPosition = pos;

        if (pos.y >= endY)
        {
            running = false;
            Close();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!running || eventData.button != PointerEventData.InputButton.Left) return;
        pointerDown = true;
        pointerDownTime = Time.unscaledTime;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!running) return;

        if (pointerDown && !holding) paused = !paused;

        pointerDown = false;
        holding = false;
    }

    public void Close()
    {
        running = false;
        if (MainMenuManager.Instance != null) MainMenuManager.Instance.CloseCredits();
    }
}