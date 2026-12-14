using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpeakerSlot : MonoBehaviour
{
    [SerializeField] private DialogueSide side;
    [SerializeField] private Material accentMaterial;

    [Header("Portrait")]
    [SerializeField] private RectTransform frame;
    [SerializeField] private Image portrait;
    [SerializeField] private Image incoming;
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private Image background;

    [Header("Text")]
    [SerializeField] private RectTransform textPanel;
    [SerializeField] private TMP_Text bodyText;

    [Header("Animation")]
    [SerializeField] private float frameSlideDistance = 800f;
    [SerializeField] private float textSlideDistance = 800f;
    [SerializeField] private float duration = 0.35f;
    [SerializeField] private float textBlitzDuration = 0.08f;
    [SerializeField] private float textTilt = 8f;
    [SerializeField] private Color activeTint = Color.white;
    [SerializeField] private Color inactiveTint = new Color(0.5f, 0.5f, 0.5f, 1f);
    [SerializeField] private float bobHeight = 10f;
    [SerializeField] private float bobSpeed = 12f;
    [SerializeField] private float mouthCycle = 0.2f;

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
    private const float BobFadeSpeed = 6f;
    private bool talking;
    private Sprite idleSprite;
    private Sprite talkSprite;
    private float bobWeight;
    private float bobPhase;
    private static readonly int AccentColorId = Shader.PropertyToID("_AccentColor");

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

    public void Show(SpeakerAsset speaker, Sprite face)
    {
        Init();

        if (accentMaterial != null && speaker != null)
        {
            accentMaterial.SetColor(AccentColorId, speaker.accentColor);
        }

        if (speaker == null || face == null)
        {
            HideFrame();
            return;
        }

        speakerText.text = speaker.displayName;
        idleSprite = face;
        talkSprite = speaker.TalkSpriteFor(face);

        if (!frameShown)
        {
            frameShown = true;
            current = speaker;

            portrait.sprite = face;
            incoming.gameObject.SetActive(false);
            frame.gameObject.SetActive(true);

            Run(ref frameRoutine, Slide(frame, frameRest + Offset(frameSlideDistance), frameRest, null));
        }
        else if (speaker != current)
        {
            current = speaker;
            Swap(face);
        }
        else if (portrait.sprite != face)
        {
            CommitSwap();
            portrait.sprite = face;
        }
    }

    public void HideFrame()
    {
        Init();
        if (!frameShown) return;

        frameShown = false;
        current = null;
        CommitSwap();
        SetTalking(false);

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
            Run(ref textRoutine, Blitz());
        }
        else
        {
            if (textRoutine != null)
            {
                StopCoroutine(textRoutine);
                textRoutine = null;
            }

            ResetTextPanel();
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

    public void SetTalking(bool value)
    {
        talking = value;
        if (!talking) SetMouthOpen(false);
    }

    private void SetMouthOpen(bool open)
    {
        // during a speaker swap the portrait image still shows the previous character
        if (talkSprite == null || incoming.gameObject.activeSelf) return;
        portrait.sprite = open ? talkSprite : idleSprite;
    }

    private void LateUpdate()
    {
        if (talking) SetMouthOpen(Mathf.Repeat(Time.unscaledTime, mouthCycle) < mouthCycle * 0.5f);
        if (!initialized || (!talking && bobWeight <= 0f)) return;

        float dt = Time.unscaledDeltaTime;
        bobWeight = Mathf.MoveTowards(bobWeight, talking ? 1f : 0f, dt * BobFadeSpeed);
        bobPhase = bobWeight > 0f ? bobPhase + dt * bobSpeed : 0f;

        float y = -bobHeight * bobWeight * Mathf.Abs(Mathf.Sin(bobPhase));
        SetY(portrait.rectTransform, portraitRest.y + y);
        SetY(incoming.rectTransform, incomingRest.y + y);
    }

    private static void SetY(RectTransform rect, float y)
    {
        Vector2 p = rect.anchoredPosition;
        p.y = y;
        rect.anchoredPosition = p;
    }

    public void SetBackground(Sprite sprite)
    {
        if (background == null) return;
        background.sprite = sprite;
        background.color = Color.white;
    }

    private void Swap(Sprite sprite)
    {
        CommitSwap();

        float distance = incoming.rectTransform.rect.width;

        incoming.sprite = sprite;
        incoming.rectTransform.anchoredPosition = incomingRest + Offset(distance);
        incoming.transform.SetAsLastSibling();
        incoming.canvasRenderer.SetAlpha(0f);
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
            incoming.canvasRenderer.SetAlpha(eased);
            portrait.canvasRenderer.SetAlpha(1f - eased);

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
            portrait.canvasRenderer.SetAlpha(1f);
            incoming.gameObject.SetActive(false);
            incoming.rectTransform.anchoredPosition = incomingRest;
        }
    }

    public void FinishTextAnimation()
    {
        if (textRoutine == null) return;
        StopCoroutine(textRoutine);
        textRoutine = null;
        ResetTextPanel();
    }

    private void OnDisable()
    {
        if (!initialized) return;
        FinishTextAnimation();
        SetTalking(false);
        bobWeight = 0f;
        SetY(portrait.rectTransform, portraitRest.y);
        SetY(incoming.rectTransform, incomingRest.y);
    }

    private void Run(ref Coroutine routine, IEnumerator enumerator)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(enumerator);
    }

    private IEnumerator Blitz()
    {
        Vector2 from = textRest + Offset(textSlideDistance);
        float tilt = side == DialogueSide.Left ? textTilt : -textTilt;
        float t = 0f;

        while (t < 1f)
        {
            t += Mathf.Min(Time.unscaledDeltaTime, 1f / 60f) / Mathf.Max(0.01f, textBlitzDuration);
            float k = Mathf.Clamp01(t);

            textPanel.anchoredPosition = Vector2.Lerp(from, textRest, k);
            textPanel.localScale = new Vector3(k, 1f, 1f);
            textPanel.localEulerAngles = new Vector3(0f, 0f, tilt * (1f - k));

            yield return null;
        }

        ResetTextPanel();
        textRoutine = null;
    }

    private void ResetTextPanel()
    {
        textPanel.anchoredPosition = textRest;
        textPanel.localScale = Vector3.one;
        textPanel.localEulerAngles = Vector3.zero;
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