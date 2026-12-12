using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

// one-button game: stops keyboard and gamepad from driving menus, in every scene
public static class OneButton
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init()
    {
        SceneManager.sceneLoaded += (scene, mode) => TurnOffNavigation();
        TurnOffNavigation();
    }

    private static void TurnOffNavigation()
    {
        foreach (EventSystem system in Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None))
        {
            system.sendNavigationEvents = false;
        }
    }
}
