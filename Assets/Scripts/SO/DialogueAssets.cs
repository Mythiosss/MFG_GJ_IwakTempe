using System;
using UnityEngine;

public enum DialogueSide { Left, Right }

[CreateAssetMenu(fileName = "NewDialogue", menuName = "Dialogue/Dialogue Asset")]
public class DialogueAsset : ScriptableObject
{
    public DialogueLine[] lines;
}

[Serializable]
public class DialogueLine
{
    public SpeakerAsset speaker;
    public DialogueSide side;
    [TextArea(2, 4)] public string text;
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