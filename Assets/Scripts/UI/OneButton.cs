using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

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
