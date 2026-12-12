using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// hover and click sounds for a button; the highlight look is set on the Button itself
[RequireComponent(typeof(Button))]
public class ButtonSound : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip clickSound;

    public void OnPointerEnter(PointerEventData eventData) => Play(hoverSound);

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left) Play(clickSound);
    }

    // shortcut: volume read from settings because the project has no AudioMixer yet; drop it once there is one
    private void Play(AudioClip clip) =>
        source.PlayOneShot(clip, SettingStorage.Data.master * SettingStorage.Data.sfx);
}
