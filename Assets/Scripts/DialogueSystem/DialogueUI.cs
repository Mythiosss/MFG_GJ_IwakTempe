using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private SpeakerSlot leftSlot;
    [SerializeField] private SpeakerSlot rightSlot;
    [SerializeField] private Transform choiceContainer;
    [SerializeField] private ItemChoice choicePrefab;
    [SerializeField] private float charactersPerSecond = 45f;
    [SerializeField] private float commaPause = 0.12f;
    [SerializeField] private float sentencePause = 0.3f;
    [SerializeField] private Graphic choiceVignette;
    [SerializeField] private float vignetteFade = 0.25f;
    [SerializeField] private AudioSource voiceSource;
    [SerializeField] private int lettersPerBlip = 3;

    private readonly List<ItemChoice> choices = new List<ItemChoice>();
    private Coroutine typing;
    private Coroutine hideRoutine;
    private TMP_Text bodyText;
    private SpeakerSlot activeSlot;
    private AudioClip voice;
    private Vector2 voicePitch = Vector2.one;

    public bool IsTyping { get; private set; }

    private void Awake()
    {
        leftSlot.Init();
        rightSlot.Init();
        panel.SetActive(false);
        if (choiceVignette != null) choiceVignette.canvasRenderer.SetAlpha(0f);
    }

    public void SetVisible(bool visible)
    {
        if (hideRoutine != null)
        {
            StopCoroutine(hideRoutine);
            hideRoutine = null;
        }

        if (visible)
        {
            panel.SetActive(true);
            return;
        }

        if (!panel.activeSelf) return;
        hideRoutine = StartCoroutine(HideAll());
    }

    public void Display(DialogueLine line)
    {
        SpeakerSlot active = line.side == DialogueSide.Left ? leftSlot : rightSlot;
        SpeakerSlot other = line.side == DialogueSide.Left ? rightSlot : leftSlot;

        if (line.background != null)
        {
            leftSlot.SetBackground(line.background);
            rightSlot.SetBackground(line.background);
        }

        Sprite face = line.portrait;
        if (face == null && line.speaker != null) face = line.speaker.portrait;

        active.Show(line.speaker, face);
        active.SetDimmed(false);
        active.SetTextVisible(true);

        other.SetDimmed(true);
        other.SetTextVisible(false);
        other.SetTalking(false);
        active.SetTalking(!line.thought && line.speaker != null && face != null);

        bodyText = active.BodyText;
        bodyText.fontStyle = line.thought ? FontStyles.Italic : FontStyles.Normal;
        activeSlot = active;
        voice = line.speaker != null ? line.speaker.voice : null;
        if (line.speaker != null) voicePitch = line.speaker.voicePitch;

        if (typing != null) StopCoroutine(typing);
        string text = line.text.Replace("{BALLS_ROLLED}", SaveSystem.Data.ballsRolled.ToString());
        typing = StartCoroutine(Type(text));
    }

    public void CompleteText()
    {
        if (typing != null) StopCoroutine(typing);
        typing = null;
        if (activeSlot != null)
        {
            activeSlot.FinishTextAnimation();
            activeSlot.SetTalking(false);
        }
        if (bodyText != null) bodyText.maxVisibleCharacters = int.MaxValue;
        IsTyping = false;
    }

    public void ShowChoices(string[] texts)
    {
        leftSlot.SetTextVisible(false);
        rightSlot.SetTextVisible(false);
        
        for (int i = 0; i < texts.Length; i++)
        {
            ItemChoice item = Instantiate(choicePrefab, choiceContainer);
            item.Setup(texts[i], i);
            choices.Add(item);
        }

        FadeVignette(1f);
    }

    public void SetSelected(int index)
    {
        for (int i = 0; i < choices.Count; i++)
        {
            choices[i].SetSelected(i == index);
        }
    }

    public int GetHovered(Vector2 screenPoint)
    {
        for (int i = 0; i < choices.Count; i++)
        {
            if (choices[i].Contains(screenPoint)) return i;
        }

        return -1;
    }

    public void HideChoices()
    {
        foreach (var item in choices) Destroy(item.gameObject);
        choices.Clear();
        FadeVignette(0f);
    }

    private float PauseAfter(char c, char next, bool last)
    {
        if (last || next == c) return 0f;
        switch (c)
        {
            case ',':
            case ';':
            case ':':
            case '-':
                return char.IsWhiteSpace(next) ? commaPause : 0f;
            case '.':
            case '!':
            case '?':
                return char.IsDigit(next) ? 0f : sentencePause;
            default:
                return 0f;
        }
    }

    private void PlayBlip()
    {
        if (voiceSource == null || voice == null) return;
        voiceSource.pitch = Random.Range(voicePitch.x, voicePitch.y);
        voiceSource.PlayOneShot(voice);
    }

    private void FadeVignette(float alpha)
    {
        if (choiceVignette != null) choiceVignette.CrossFadeAlpha(alpha, vignetteFade, true);
    }

    private IEnumerator HideAll()
    {
        if (typing != null) StopCoroutine(typing);
        typing = null;
        IsTyping = false;
        leftSlot.SetTalking(false);
        rightSlot.SetTalking(false);

        HideChoices();

        leftSlot.SetTextVisible(false);
        leftSlot.HideFrame();
        rightSlot.SetTextVisible(false);
        rightSlot.HideFrame();

        yield return new WaitForSecondsRealtime(Mathf.Max(leftSlot.Duration, rightSlot.Duration));

        panel.SetActive(false);
        hideRoutine = null;
    }

    private IEnumerator Type(string text)
    {
        IsTyping = true;

        bodyText.text = text;
        bodyText.maxVisibleCharacters = 0;
        bodyText.horizontalAlignment = HorizontalAlignmentOptions.Left;
        bodyText.verticalAlignment = VerticalAlignmentOptions.Top;
        bodyText.useMaxVisibleDescender = false;
        bodyText.ForceMeshUpdate();

        if (bodyText.textInfo.lineCount <= 1)
        {
            bodyText.horizontalAlignment = HorizontalAlignmentOptions.Center;
            bodyText.ForceMeshUpdate();
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)bodyText.transform.parent);

        int total = bodyText.textInfo.characterCount;
        float delay = 1f / Mathf.Max(1f, charactersPerSecond);
        float wait = 0f;
        int letters = 0;

        for (int i = 0; i < total; i++)
        {
            char c = bodyText.textInfo.characterInfo[i].character;
            char next = i + 1 < total ? bodyText.textInfo.characterInfo[i + 1].character : ' ';
            bodyText.maxVisibleCharacters = i + 1;

            if (char.IsLetterOrDigit(c) && letters++ % Mathf.Max(1, lettersPerBlip) == 0)
                PlayBlip();

            // leftover frame time carries over so speed doesn't depend on frame rate
            wait += delay + PauseAfter(c, next, i + 1 == total);
            while (wait > 0f)
            {
                yield return null;
                wait -= Time.unscaledDeltaTime;
            }
        }

        CompleteText();
    }
}