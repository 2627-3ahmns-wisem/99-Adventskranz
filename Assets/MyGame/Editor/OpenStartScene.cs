using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Öffnet beim Start des Editors die erste Szene aus den Build-Einstellungen,
// falls Unity nur eine leere, ungespeicherte Szene geladen hat.
[InitializeOnLoad]
internal static class OpenStartScene
{
    private const string SessionKey = "MyGame.OpenStartScene.Done";

    static OpenStartScene()
    {
        if (Application.isBatchMode || SessionState.GetBool(SessionKey, false))
        {
            return;
        }

        SessionState.SetBool(SessionKey, true);
        EditorApplication.delayCall += OpenFirstBuildScene;
    }

    private static void OpenFirstBuildScene()
    {
        bool sceneAlreadyOpen = !string.IsNullOrEmpty(EditorSceneManager.GetActiveScene().path);
        if (sceneAlreadyOpen || EditorBuildSettings.scenes.Length == 0)
        {
            return;
        }

        EditorSceneManager.OpenScene(EditorBuildSettings.scenes[0].path);
    }
}
