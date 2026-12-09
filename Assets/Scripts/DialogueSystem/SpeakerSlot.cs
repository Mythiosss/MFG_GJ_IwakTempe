using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpeakerSlot : MonoBehaviour
{
    [SerializeField] private DialogueSide side;

    [Header("Portrait")]
    [SerializeField] private RectTransform frame;
    [SerializeField] private Image portrait;
    [SerializeField] private Image incoming;
    [SerializeField] private TMP_Text speakerText;

    [Header("Text")]
    [SerializeField] private RectTransform textPanel;
    [SerializeField] private TMP_Text bodyText;

    [Header("Animation")]
    [SerializeField] private float frameSlideDistance = 800f;
    [SerializeField] private float textSlideDistance = 800f;
    [SerializeField] private float duration = 0.35f;
    [SerializeField] private Color activeTint = Color.white;
    [SerializeField] private Color inactiveTint = new Color(0.5f, 0.5f, 0.5f, 1f);

    public TMP_Text BodyText => bodyText;
    public float Duration => duration;

    private Vector2 frameRest;
    private Vector2 textRest;
    private Vector2 incomingRest;
    private SpeakerAsset current;
    private bool frameShown;
    private bool textShown;
    private bool initialized;
    private Coroutine frameRoutine;
    private Coroutine textRoutine;
    private Coroutine swapRoutine;
    private Vector2 portraitRest;

    private Vector2 Offset(float distance)
    {
        return new Vector2(side == DialogueSide.Left ? -distance : distance, 0f);
    }

    public void Init()
    {
        if (initialized) return;
        initialized = true;

        frameRest = frame.anchoredPosition;
        textRest = textPanel.anchoredPosition;
        incomingRest = incoming.rectTransform.anchoredPosition;
        portraitRest = portrait.rectTransform.anchoredPosition;

        frame.gameObject.SetActive(false);
        textPanel.gameObject.SetActive(false);
        incoming.gameObject.SetActive(false);
    }

    public void Show(SpeakerAsset speaker)
    {
        Init();

        if (speaker == null || speaker.portrait == null)
        {
            HideFrame();
            return;
        }

        speakerText.text = speaker.displayName;

        if (!frameShown)
        {
            frameShown = true;
            current = speaker;

            portrait.sprite = speaker.portrait;
            incoming.gameObject.SetActive(false);
            frame.gameObject.SetActive(true);

            Run(ref frameRoutine, Slide(frame, frameRest + Offset(frameSlideDistance), frameRest, null));
        }
        else if (speaker != current)
        {
            current = speaker;
            Swap(speaker.portrait);
        }
    }

    public void HideFrame()
    {
        Init();
        if (!frameShown) return;

        frameShown = false;
        current = null;
        CommitSwap();

        Run(ref frameRoutine, Slide(
            frame,
            frame.anchoredPosition,
            frameRest + Offset(frameSlideDistance),
            () => frame.gameObject.SetActive(false)));
    }

    public void SetTextVisible(bool visible)
    {
        Init();
        if (visible == textShown) return;
        textShown = visible;

        if (visible)
        {
            textPanel.gameObject.SetActive(true);
            Run(ref textRoutine, Slide(textPanel, textRest + Offset(textSlideDistance), textRest, null));
        }
        else
        {
            if (textRoutine != null)
            {
                StopCoroutine(textRoutine);
                textRoutine = null;
            }

            textPanel.anchoredPosition = textRest;
            textPanel.gameObject.SetActive(false);
        }
    }

    public void SetDimmed(bool dimmed)
    {
        Init();
        Color c = dimmed ? inactiveTint : activeTint;
        portrait.color = c;
        incoming.color = c;
    }

    private void Swap(Sprite sprite)
    {
        CommitSwap();

        float distance = incoming.rectTransform.rect.width;

        incoming.sprite = sprite;
        incoming.rectTransform.anchoredPosition = incomingRest + Offset(distance);
        incoming.gameObject.SetActive(true);

        swapRoutine = StartCoroutine(SwapSlide(distance));
    }

    private IEnumerator SwapSlide(float distance)
    {
        Vector2 offset = Offset(distance);
        RectTransform currentRect = portrait.rectTransform;
        RectTransform incomingRect = incoming.rectTransform;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / Mathf.Max(0.01f, duration);
            float eased = 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 3f);

            incomingRect.anchoredPosition = Vector2.LerpUnclamped(incomingRest + offset, incomingRest, eased);
            currentRect.anchoredPosition = Vector2.LerpUnclamped(portraitRest, portraitRest + offset, eased);

            yield return null;
        }

        CommitSwap();
    }

    private void CommitSwap()
    {
        if (swapRoutine != null)
        {
            StopCoroutine(swapRoutine);
            swapRoutine = null;
        }

        if (incoming.gameObject.activeSelf)
        {
            portrait.sprite = incoming.sprite;
            portrait.rectTransform.anchoredPosition = portraitRest;
            incoming.gameObject.SetActive(false);
            incoming.rectTransform.anchoredPosition = incomingRest;
        }
    }

    private void Run(ref Coroutine routine, IEnumerator enumerator)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(enumerator);
    }

    private IEnumerator Slide(RectTransform target, Vector2 from, Vector2 to, Action done)
    {
        float t = 0f;
        target.anchoredPosition = from;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / Mathf.Max(0.01f, duration);
            float eased = 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 3f);
            target.anchoredPosition = Vector2.LerpUnclamped(from, to, eased);
            yield return null;
        }

        target.anchoredPosition = to;
        done?.Invoke();
    }
}