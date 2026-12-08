using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [SerializeField] private DialogueAsset dialogue;

    private void Update()
    {
        if (!DialogueInput.Trigger) return;
        if (DialogueManager.Instance == null) return;

        DialogueManager.Instance.StartDialogue(dialogue);
    }
}