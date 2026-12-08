using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public static class DialogueInput
{
#if ENABLE_INPUT_SYSTEM
    private static bool Pressed(Key key)
    {
        return Keyboard.current != null && Keyboard.current[key].wasPressedThisFrame;
    }

    public static bool Trigger => Pressed(Key.P);

    public static bool Submit =>
        Pressed(Key.Enter) || Pressed(Key.NumpadEnter) || Pressed(Key.Space) || Pressed(Key.Z);

    public static bool Click => Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

    public static Vector2 MousePosition =>
        Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#else
    public static bool Trigger => Input.GetKeyDown(KeyCode.P);

    public static bool Submit =>
        Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) ||
        Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Z);

    public static bool Click => Input.GetMouseButtonDown(0);

    public static Vector2 MousePosition => Input.mousePosition;
#endif

    public static bool Advance => Submit || Click;
}