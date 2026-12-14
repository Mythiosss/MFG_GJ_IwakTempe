using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicPlayer : MonoBehaviour
{
    [Serializable]
    public struct Track
    {
        public string scene;
        public AudioClip clip;
    }

    [SerializeField] private AudioSource source;
    [SerializeField] private CanvasGroup fade;
    [SerializeField] private Track[] tracks;
    [SerializeField] private float startDelay = 1f;

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void Start() => Play(SceneManager.GetActiveScene().name);

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Single) Play(scene.name);
    }

    private void Play(string scene)
    {
        source.Stop();
        source.clip = Array.Find(tracks, t => t.scene == scene).clip;
        if (source.clip != null) source.PlayDelayed(startDelay);
    }

    private void Update() =>
        source.volume = SettingStorage.Data.master * SettingStorage.Data.music * (1f - fade.alpha);
}
