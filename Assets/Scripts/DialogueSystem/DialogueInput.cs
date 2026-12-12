using UnityEngine;
using UnityEngine.InputSystem;

// one-button game: the left mouse button is the only input
public static class DialogueInput
{
    // editor only test key for DialogueTrigger, never active in a build
    public static bool Trigger =>
        Application.isEditor && Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame;

    public static bool Click => Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

    public static Vector2 MousePosition =>
        Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
}
