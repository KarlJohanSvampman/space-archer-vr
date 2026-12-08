#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ArrowPlanet.Editor
{
    public static class SceneSetup
    {
        [MenuItem("ArrowPlanet/Create Main Scene")]
        public static void CreateMainScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "Main";

            var info = new GameObject("READ_ME");
            var note = info.AddComponent<TextMesh>();
            // TextMesh is a simple built-in; no TMP dependency required.

            System.IO.Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
            Debug.Log("[ArrowPlanet] Created Assets/Scenes/Main.unity. Press Play for desktop test bootstrap. For VR, add an XR Origin (Action Based) and wire BowLauncher to XR interactors.");
        }
    }
}
#endif
