using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSpeaker", menuName = "Dialogue/Speaker")]
public class SpeakerAsset : ScriptableObject
{
    public string displayName;
    public Sprite portrait;
    // poses without an entry here stay still while talking
    public TalkSprite[] talkSprites;
    public AudioClip voice;
    public Vector2 voicePitch = new Vector2(0.95f, 1.05f);
    public Color accentColor = new Color(0.95f, 0.68f, 0.12f, 1f);

    public Sprite TalkSpriteFor(Sprite idle)
    {
        if (talkSprites == null) return null;

        foreach (TalkSprite pair in talkSprites)
        {
            if (pair.idle == idle) return pair.talk;
        }

        return null;
    }
}

[Serializable]
public struct TalkSprite
{
    public Sprite idle;
    public Sprite talk;
}
