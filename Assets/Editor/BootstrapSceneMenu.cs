#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class BootstrapSceneMenu
{
    [MenuItem("Metro Life/Create Bootstrap Scene")]
    public static void Create()
    {
        Directory.CreateDirectory("Assets/Scenes");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        new GameObject("Bootstrap").AddComponent<Bootstrap>();
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/Bootstrap.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Bootstrap.unity",true)};
        AssetDatabase.Refresh();
        Debug.Log("Bootstrap scene created. Press Play to run Metro Life.");
    }
}
#endif
