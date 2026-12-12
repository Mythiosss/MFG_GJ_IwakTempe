using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CreditsScroller : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [System.Serializable]
    public class CreditEntry
    {
        public string role;
        [TextArea] public string[] names;
    }

    [Header("Scene")]
    [SerializeField] string mainMenuSceneName = "MainMenu";
    [SerializeField] float delayBeforeLoadScene = 2f;

    [Header("Content")]
    [SerializeField] string title = "Plinzko";
    [SerializeField] int titleSizePercent = 250;
    [SerializeField] List<CreditEntry> creditEntries = new List<CreditEntry>();
    [SerializeField] int spaceBetweenGroups = 2;
    [SerializeField] Sprite startSprite;
    [SerializeField] Sprite endSprite;

    [Header("References")]
    [SerializeField] TMP_Text creditsText;
    [SerializeField] Image startImage;
    [SerializeField] Image endImage;
    [SerializeField] RectTransform textRect;
    [SerializeField] RectTransform panel;

    [Header("Scroll")]
    [SerializeField] float textWidth = 1200f;
    [SerializeField] float scrollSpeed = 60f;
    [SerializeField] float fastForwardMultiplier = 3f;

    float startY;
    bool running;
    bool holding;
    bool loadingScene;
    bool endAppeared;
    readonly Vector3[] panelCorners = new Vector3[4];
    readonly Vector3[] targetCorners = new Vector3[4];

    void OnEnable()
    {
        running = false;
        holding = false;
        loadingScene = false;
        endAppeared = false;

        SetupImage(startImage, startSprite);
        SetupImage(endImage, endSprite);

        textRect.anchoredPosition = new Vector2(textRect.anchoredPosition.x, -9999f);
        BuildText();
        StartCoroutine(InitPosition());
    }

    void SetupImage(Image img, Sprite sprite)
    {
        if (img == null) return;
        img.sprite = sprite;
        img.preserveAspect = true;
        img.gameObject.SetActive(sprite != null);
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
        creditsText.rectTransform.sizeDelta = new Vector2(textWidth, textHeight);

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(textRect);

        startY = -panel.rect.height * panel.pivot.y - textRect.rect.height * (1f - textRect.pivot.y);

        textRect.anchoredPosition = new Vector2(textRect.anchoredPosition.x, startY);
        running = true;
    }

    void Update()
    {
        if (!running) return;

        float speed = scrollSpeed * (holding ? fastForwardMultiplier : 1f);

        Vector2 pos = textRect.anchoredPosition;
        pos.y += speed * Time.unscaledDeltaTime;
        textRect.anchoredPosition = pos;

        if (!loadingScene && HasEndExitedScreen())
        {
            loadingScene = true;
            StartCoroutine(LoadMainMenuRoutine());
        }
    }

    bool HasEndExitedScreen()
    {
        RectTransform target = (endImage != null && endImage.gameObject.activeInHierarchy)
            ? endImage.rectTransform
            : textRect;

        panel.GetWorldCorners(panelCorners);
        target.GetWorldCorners(targetCorners);

        float panelBottom = panelCorners[0].y;
        float panelTop = panelCorners[1].y;
        float targetBottom = targetCorners[0].y;
        float targetTop = targetCorners[1].y;

        if (!endAppeared && targetTop >= panelBottom && targetBottom <= panelTop)
        {
            endAppeared = true;
        }

        return endAppeared && targetBottom >= panelTop;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!running || eventData.button != PointerEventData.InputButton.Left) return;
        holding = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        holding = false;
    }

    IEnumerator LoadMainMenuRoutine()
    {
        yield return new WaitForSecondsRealtime(delayBeforeLoadScene);
        SceneManager.LoadScene(mainMenuSceneName, LoadSceneMode.Single);
    }
}