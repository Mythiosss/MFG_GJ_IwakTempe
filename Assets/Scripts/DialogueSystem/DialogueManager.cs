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
    [SerializeField] private ScreenFade fade;
    [SerializeField] private float ambienceFadeIn = 2f;
    [SerializeField] private float audioFadeOut = 0.8f;

    [SerializeField] private AudioClip advanceSound;
    [SerializeField] private AudioClip selectSound;
    [SerializeField] private AudioClip confirmSound;

    private DialogueUI ui;
    private float ambienceVolume;
    private Coroutine audioIntro;

    private void Awake()
    {
        Instance = this;
        ui = GetComponent<DialogueUI>();
        ambienceVolume = ambienceSource.volume;
    }

    public void StartDialogue(DialogueAsset asset)
    {
        if (IsRunning || asset == null || asset.lines.Length == 0) return;
        StartCoroutine(Run(asset, false));
    }

    // fades in from black with the chapter card first, and back to black at the end
    public void PlayScene(DialogueAsset asset)
    {
        if (IsRunning || asset == null || asset.lines.Length == 0) return;
        StartCoroutine(Run(asset, true));
    }

    private IEnumerator Run(DialogueAsset asset, bool scene)
    {
        IsRunning = true;
        if (audioIntro != null) StopCoroutine(audioIntro);
        audioIntro = StartCoroutine(AudioIntro(asset));
        ui.SetVisible(true);
        if (scene) yield return fade.FadeIn(asset.chapterLabel, asset.chapterTitle);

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
                if (DialogueInput.Click)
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
                while (!DialogueInput.Click);

                PlayUi(advanceSound);
                index = Next(index, line.jumpTo, line.endsDialogue);
            }
        }

        if (scene)
        {
            if (audioIntro != null) StopCoroutine(audioIntro);
            StartCoroutine(AudioOutro());
            yield return fade.FadeOut();
        }

        ui.SetVisible(false);
        if (audioIntro != null) StopCoroutine(audioIntro);
        musicSource.Stop();
        ambienceSource.Stop();
        IsRunning = false;
    }

    // ambience fades in first, the song starts once it is done so its intro isn't lost
    private IEnumerator AudioIntro(DialogueAsset asset)
    {
        musicSource.Stop();
        PlayLoop(ambienceSource, asset.ambience);

        if (asset.ambience != null)
        {
            for (float t = 0f; t < ambienceFadeIn; t += Time.unscaledDeltaTime)
            {
                // cubed so it sounds even to the ear instead of jumping in early
                float p = t / ambienceFadeIn;
                ambienceSource.volume = ambienceVolume * p * p * p;
                yield return null;
            }
            ambienceSource.volume = ambienceVolume;
        }

        PlayLoop(musicSource, asset.music);
    }

    // story scenes end by loading the next one, so the volumes don't need restoring
    private IEnumerator AudioOutro()
    {
        float music = musicSource.volume;
        float ambience = ambienceSource.volume;
        for (float t = 0f; t < audioFadeOut; t += Time.unscaledDeltaTime)
        {
            float left = 1f - t / audioFadeOut;
            musicSource.volume = music * left;
            ambienceSource.volume = ambience * left;
            yield return null;
        }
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