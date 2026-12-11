using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(DialogueUI))]
public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    public bool IsRunning { get; private set; }

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource ambienceSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("UI Sounds")]
    [SerializeField] private AudioClip advanceSound;
    [SerializeField] private AudioClip selectSound;
    [SerializeField] private AudioClip confirmSound;

    private DialogueUI ui;

    private void Awake()
    {
        Instance = this;
        ui = GetComponent<DialogueUI>();
    }

    public void StartDialogue(DialogueAsset asset)
    {
        if (IsRunning || asset == null || asset.lines.Length == 0) return;
        StartCoroutine(Run(asset));
    }

    private IEnumerator Run(DialogueAsset asset)
    {
        IsRunning = true;
        ui.SetVisible(true);
        PlayLoop(musicSource, asset.music);
        PlayLoop(ambienceSource, asset.ambience);

        int index = 0;

        while (index >= 0 && index < asset.lines.Length)
        {
            DialogueLine line = asset.lines[index];

            if (line.sfx != null)
            {
                sfxSource.PlayOneShot(line.sfx, line.sfxVolume);
                yield return new WaitForSecondsRealtime(line.sfx.length);
            }

            ui.Display(line);

            while (ui.IsTyping)
            {
                yield return null;
                if (DialogueInput.Advance)
                {
                    PlayUi(advanceSound);
                    ui.CompleteText();
                }
            }

            if (line.HasChoices)
            {
                int selected = -1;
                int picked = -1;
                ui.ShowChoices(Array.ConvertAll(line.choices, c => c.text));

                while (picked < 0)
                {
                    yield return null;
                    if (!DialogueInput.Click) continue;

                    int clicked = ui.GetHovered(DialogueInput.MousePosition);
                    if (clicked < 0) continue;

                    if (clicked == selected)
                    {
                        picked = clicked;
                        PlayUi(confirmSound);
                    }
                    else
                    {
                        selected = clicked;
                        ui.SetSelected(selected);
                        PlayUi(selectSound);
                    }
                }

                ui.HideChoices();
                index = Next(index, line.choices[picked].jumpTo, line.choices[picked].endsDialogue);
            }
            else
            {
                do
                {
                    yield return null;
                }
                while (!DialogueInput.Advance);

                PlayUi(advanceSound);
                index = Next(index, line.jumpTo, line.endsDialogue);
            }
        }

        ui.SetVisible(false);
        musicSource.Stop();
        ambienceSource.Stop();
        IsRunning = false;
    }

    private void PlayUi(AudioClip clip)
    {
        if (clip != null) sfxSource.PlayOneShot(clip);
    }

    private static void PlayLoop(AudioSource source, AudioClip clip)
    {
        source.clip = clip;
        if (clip != null) source.Play();
        else source.Stop();
    }

    private static int Next(int current, int jumpTo, bool ends)
    {
        if (ends) return -1;
        return jumpTo >= 0 ? jumpTo : current + 1;
    }
}