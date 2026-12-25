using UnityEngine;

namespace Review2
{
    public class Review2HUD : MonoBehaviour
    {
        public Review2IntegrationManager manager;
        public Review2TestRunner testRunner;
        public bool visible = true;

        void OnGUI()
        {
            if (!visible) return;

            GUILayout.BeginArea(new Rect(15, 15, 420, 250), GUI.skin.box);
            GUILayout.Label("CAPSTONE REVIEW-2 / LIVE DEMO");
            GUILayout.Label($"GPU: {SystemInfo.graphicsDeviceName}");
            GUILayout.Label($"API: {SystemInfo.graphicsDeviceType}");
            GUILayout.Label($"Resolution: {Screen.width} x {Screen.height}");
            float fps = testRunner != null ? testRunner.GetMeasuredFps() : (1f / Mathf.Max(0.0001f, Time.unscaledDeltaTime));
            GUILayout.Label($"Measured FPS (rolling): {fps:0.0}");
            if (manager != null && manager.settings != null)
            {
                GUILayout.Label($"Toon bands: {manager.settings.bandCount} | Edge: {manager.settings.edgeThreshold:0.00}");
                GUILayout.Label($"Distance attenuation: {manager.settings.distanceAttenuation:0.00}");
                GUILayout.Label($"Lens warp: {manager.settings.lensWarp:0.00}");
            }
            if (testRunner != null)
            {
                GUILayout.Label($"Automated tests: {testRunner.CompactSummary()}");
                if (GUILayout.Button("Run Tests Again")) testRunner.RunAllTests();
                if (GUILayout.Button("Save Session JSON"))
                {
                    manager?.SaveSession(testRunner.GetMeasuredFps(), testRunner.CompactSummary());
                }
            }
            GUILayout.EndArea();
        }
    }
}
