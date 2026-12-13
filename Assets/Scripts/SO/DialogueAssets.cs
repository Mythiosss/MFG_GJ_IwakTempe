using System;
using UnityEngine;

public enum DialogueSide { Left, Right }

[CreateAssetMenu(fileName = "NewDialogue", menuName = "Dialogue/Dialogue Asset")]
public class DialogueAsset : ScriptableObject
{
    public string chapterLabel;
    public string chapterTitle;
    public AudioClip music;
    public AudioClip ambience;
    public DialogueLine[] lines;
}

[Serializable]
public class DialogueLine
{
    public SpeakerAsset speaker;
    public Sprite portrait;
    public DialogueSide side;
    public bool thought; // inner voice: italic text, portrait stays still
    [TextArea(2, 4)] public string text;
    public AudioClip sfx;
    [Range(0f, 1f)] public float sfxVolume = 1f;
    public Sprite background;
    public DialogueChoice[] choices;
    public int jumpTo = -1;
    public bool endsDialogue;

    public bool HasChoices => choices != null && choices.Length > 0;
}

[Serializable]
public class DialogueChoice
{
    public string text;
    public int jumpTo = -1;
    public bool endsDialogue;
}