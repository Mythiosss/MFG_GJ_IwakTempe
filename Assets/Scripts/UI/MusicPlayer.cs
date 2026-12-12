using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// menu and gameplay songs; story scenes have no entry here because DialogueAsset plays theirs
public class MusicPlayer : MonoBehaviour
{
    [Serializable]
    public struct Track
    {
        public string scene;
        public AudioClip clip;
    }

    [SerializeField] private AudioSource source;
    [SerializeField] private CanvasGroup fade; // the song gets quieter as the screen goes black
    [SerializeField] private Track[] tracks;
    [SerializeField] private float startDelay = 1f;

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    // the first scene is already loaded when this object is spawned
    private void Start() => Play(SceneManager.GetActiveScene().name);

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Settings opens on top of the menu and keeps its song
        if (mode == LoadSceneMode.Single) Play(scene.name);
    }

    private void Play(string scene)
    {
        source.Stop();
        source.clip = Array.Find(tracks, t => t.scene == scene).clip;
        if (source.clip != null) source.PlayDelayed(startDelay);
    }

    // shortcut: volume read from settings every frame because the project has no AudioMixer yet
    private void Update() =>
        source.volume = SettingStorage.Data.master * SettingStorage.Data.music * (1f - fade.alpha);
}
