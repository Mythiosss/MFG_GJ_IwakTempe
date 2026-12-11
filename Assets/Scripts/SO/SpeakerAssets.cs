using UnityEngine;

[CreateAssetMenu(fileName = "NewSpeaker", menuName = "Dialogue/Speaker")]
public class SpeakerAsset : ScriptableObject
{
    public string displayName;
    public Sprite portrait;
    public AudioClip voice;
    public Vector2 voicePitch = new Vector2(0.95f, 1.05f);
    public Color accentColor = new Color(0.95f, 0.68f, 0.12f, 1f);
}