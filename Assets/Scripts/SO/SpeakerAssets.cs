using UnityEngine;

[CreateAssetMenu(fileName = "NewSpeaker", menuName = "Dialogue/Speaker")]
public class SpeakerAsset : ScriptableObject
{
    public string displayName;
    public Sprite portrait;
}