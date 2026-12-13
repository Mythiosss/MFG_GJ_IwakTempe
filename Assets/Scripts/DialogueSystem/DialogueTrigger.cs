using System.Collections;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [SerializeField] private DialogueAsset dialogue;
    [SerializeField] private bool startOnLoad;
    [SerializeField] private string nextScene;

    private IEnumerator Start()
    {
        if (!startOnLoad || DialogueManager.Instance == null) yield break;

        bool story = !string.IsNullOrEmpty(nextScene);
        if (story) SaveScene(gameObject.scene.name);

        DialogueManager.Instance.PlayScene(dialogue);
        yield return new WaitWhile(() => DialogueManager.Instance.IsRunning);
        if (!story) yield break;

        if (nextScene == "MainMenu") SaveScene("Game");
        SceneFader.Load(nextScene);
    }

    private static void SaveScene(string scene)
    {
        SaveSystem.Data.scene = scene;
        SaveSystem.Write();
    }

    private void Update()
    {
        if (!DialogueInput.Trigger) return;
        if (DialogueManager.Instance == null) return;

        DialogueManager.Instance.StartDialogue(dialogue);
    }
}