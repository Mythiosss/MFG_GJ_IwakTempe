using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private GameObject speakerTag;
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private Image portrait;
    [SerializeField] private Transform choiceContainer;
    [SerializeField] private ItemChoice choicePrefab;
    [SerializeField] private float charactersPerSecond = 45f;

    private readonly List<ItemChoice> choices = new List<ItemChoice>();
    private Coroutine typing;

    public bool IsTyping { get; private set; }

    private void Awake()
    {
        SetVisible(false);
    }

    public void SetVisible(bool visible)
    {
        panel.SetActive(visible);
        if (!visible) portrait.gameObject.SetActive(false);
    }

    public void Display(DialogueLine line)
    {
        ShowSpeaker(line.speaker);

        if (typing != null) StopCoroutine(typing);
        typing = StartCoroutine(Type(line.text));
    }

    public void CompleteText()
    {
        if (typing != null) StopCoroutine(typing);
        typing = null;
        bodyText.maxVisibleCharacters = int.MaxValue;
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

    private void ShowSpeaker(SpeakerAsset speaker)
    {
        speakerTag.SetActive(speaker != null);

        bool hasPortrait = speaker != null && speaker.portrait != null;
        portrait.gameObject.SetActive(hasPortrait);

        if (speaker == null) return;

        speakerText.text = speaker.displayName;
        if (hasPortrait) portrait.sprite = speaker.portrait;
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