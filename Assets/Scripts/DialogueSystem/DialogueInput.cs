using UnityEngine;
using UnityEngine.InputSystem;

public static class DialogueInput
{
    public static bool Trigger =>
        Application.isEditor && Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame;

    public static bool Click => Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

    public static Vector2 MousePosition =>
        Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
}
