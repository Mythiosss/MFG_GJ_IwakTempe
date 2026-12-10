using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(DialogueUI))]
public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    public bool IsRunning { get; private set; }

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

        int index = 0;

        while (index >= 0 && index < asset.lines.Length)
        {
            DialogueLine line = asset.lines[index];
            ui.Display(line);

            while (ui.IsTyping)
            {
                yield return null;
                if (DialogueInput.Advance) ui.CompleteText();
            }

            if (line.HasChoices)
            {
                int picked = -1;
                ui.ShowChoices(Array.ConvertAll(line.choices, c => c.text));

                while (picked < 0)
                {
                    yield return null;

                    int hovered = ui.GetHovered(DialogueInput.MousePosition);
                    if (hovered < 0) continue;

                    ui.SetSelected(hovered);
                    if (DialogueInput.Click) picked = hovered;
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

                index = Next(index, line.jumpTo, line.endsDialogue);
            }
        }

        ui.SetVisible(false);
        IsRunning = false;
    }

    private static int Next(int current, int jumpTo, bool ends)
    {
        if (ends) return -1;
        return jumpTo >= 0 ? jumpTo : current + 1;
    }
}