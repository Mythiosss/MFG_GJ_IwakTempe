using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [SerializeField] private DialogueAsset dialogue;
    [SerializeField] private bool startOnLoad;

    private void Start()
    {
        if (startOnLoad && DialogueManager.Instance != null)
            DialogueManager.Instance.PlayScene(dialogue);
    }

    private void Update()
    {
        if (!DialogueInput.Trigger) return;
        if (DialogueManager.Instance == null) return;

        DialogueManager.Instance.StartDialogue(dialogue);
    }
}