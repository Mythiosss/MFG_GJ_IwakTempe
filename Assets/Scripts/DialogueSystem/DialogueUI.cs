using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private SpeakerSlot leftSlot;
    [SerializeField] private SpeakerSlot rightSlot;
    [SerializeField] private Transform choiceContainer;
    [SerializeField] private ItemChoice choicePrefab;
    [SerializeField] private float charactersPerSecond = 45f;

    private readonly List<ItemChoice> choices = new List<ItemChoice>();
    private Coroutine typing;
    private Coroutine hideRoutine;
    private TMP_Text bodyText;

    public bool IsTyping { get; private set; }

    private void Awake()
    {
        leftSlot.Init();
        rightSlot.Init();
        panel.SetActive(false);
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

        active.Show(line.speaker);
        active.SetDimmed(false);
        active.SetTextVisible(true);

        other.SetDimmed(true);
        other.SetTextVisible(false);

        bodyText = active.BodyText;

        if (typing != null) StopCoroutine(typing);
        typing = StartCoroutine(Type(line.text));
    }

    public void CompleteText()
    {
        if (typing != null) StopCoroutine(typing);
        typing = null;
        if (bodyText != null) bodyText.maxVisibleCharacters = int.MaxValue;
        IsTyping = false;
    }

    public void ShowChoices(string[] texts)
    {
        for (int i = 0; i < texts.Length; i++)
        {
            ItemChoice item = Instantiate(choicePrefab, choiceContainer);
            item.Setup(texts[i], i);
            choices.Add(item);
        }

        SetSelected(0);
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
    }

    private IEnumerator HideAll()
    {
        if (typing != null) StopCoroutine(typing);
        typing = null;
        IsTyping = false;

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
        bodyText.ForceMeshUpdate();

        int total = bodyText.textInfo.characterCount;
        float shown = 0f;

        while (shown < total)
        {
            shown += charactersPerSecond * Time.unscaledDeltaTime;
            bodyText.maxVisibleCharacters = Mathf.Min(Mathf.FloorToInt(shown), total);
            yield return null;
        }

        CompleteText();
    }
}