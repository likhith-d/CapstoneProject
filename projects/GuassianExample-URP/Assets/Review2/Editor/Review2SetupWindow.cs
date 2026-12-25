#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Review2.Editor
{
    public class Review2SetupWindow : EditorWindow
    {
        [MenuItem("Tools/Review 2/Setup Demo Helpers")]
        public static void Open() => GetWindow<Review2SetupWindow>("Review 2 Setup");

        void OnGUI()
        {
            EditorGUILayout.HelpBox(
                "This creates the helper objects used by the Review-2 demo. You still add Review2NPRFeature to the active URP Renderer Data asset manually.",
                MessageType.Info);

            if (GUILayout.Button("Create Demo Helpers")) CreateHelpers();
        }

        static void CreateHelpers()
        {
            var settings = EnsureSettings();

            var cam = Camera.main;
            if (cam == null)
            {
                GameObject go = new GameObject("Main Camera");
                cam = go.AddComponent<Camera>();
                go.tag = "MainCamera";
                go.transform.position = new Vector3(0f, 1.5f, -7f);
                go.transform.rotation = Quaternion.Euler(10f, 0f, 0f);
            }
            if (cam.GetComponent<Review2.StylizedCameraController>() == null)
                cam.gameObject.AddComponent<Review2.StylizedCameraController>();

            GameObject root = GameObject.Find("Review2_Runtime");
            if (root == null)
            {
                root = new GameObject("Review2_Runtime");
                Undo.RegisterCreatedObjectUndo(root, "Create Review2 Runtime");
            }

            var manager = root.GetComponent<Review2.Review2IntegrationManager>();
            if (manager == null) manager = root.AddComponent<Review2.Review2IntegrationManager>();
            manager.settings = settings;
            manager.stylizedCamera = cam.GetComponent<Review2.StylizedCameraController>();
            manager.stylizedCamera.settings = settings;

            var tests = root.GetComponent<Review2.Review2TestRunner>();
            if (tests == null) tests = root.AddComponent<Review2.Review2TestRunner>();
            tests.manager = manager;
            manager.testRunner = tests;

            var hud = root.GetComponent<Review2.Review2HUD>();
            if (hud == null) hud = root.AddComponent<Review2.Review2HUD>();
            hud.manager = manager;
            hud.testRunner = tests;

            GameObject target = GameObject.Find("Review2_Target");
            if (target == null)
            {
                target = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                target.name = "Review2_Target";
                target.transform.position = Vector3.zero;
                target.transform.localScale = Vector3.one * 1.5f;
                Undo.RegisterCreatedObjectUndo(target, "Create Review2 Target");
            }
            manager.stylizedCamera.target = target.transform;

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Selection.activeGameObject = root;
            Debug.Log("Review-2 helpers created. Add Review2NPRFeature to your URP Renderer Data asset.");
        }

        static Review2.Review2Settings EnsureSettings()
        {
            string path = "Assets/Review2/Review2Settings.asset";
            var settings = AssetDatabase.LoadAssetAtPath<Review2.Review2Settings>(path);
            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<Review2.Review2Settings>();
                AssetDatabase.CreateAsset(settings, path);
                AssetDatabase.SaveAssets();
            }
            var root = GameObject.Find("Review2_Runtime");
            if (root != null)
            {
                var manager = root.GetComponent<Review2.Review2IntegrationManager>();
                if (manager != null) manager.settings = settings;
            }
            return settings;
        }
    }
}
#endif
