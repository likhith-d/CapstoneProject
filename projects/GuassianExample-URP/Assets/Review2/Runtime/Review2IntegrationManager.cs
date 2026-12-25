using System;
using System.IO;
using UnityEngine;

namespace Review2
{
    [Serializable]
    public class Review2Session
    {
        public string timestampUtc;
        public string unityVersion;
        public string graphicsDevice;
        public string graphicsApi;
        public int screenWidth;
        public int screenHeight;
        public int graphicsMemoryMb;
        public float measuredFps;
        public int bandCount;
        public float edgeThreshold;
        public float distanceAttenuation;
        public float lensWarp;
        public string testSummary;
    }

    public class Review2IntegrationManager : MonoBehaviour
    {
        public static Review2IntegrationManager Instance { get; private set; }

        public Review2Settings settings;
        public StylizedCameraController stylizedCamera;
        public Review2TestRunner testRunner;

        public string LastSessionPath { get; private set; }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            ApplySettings();
        }

        public void ApplySettings()
        {
            if (settings == null) return;
            Shader.SetGlobalFloat("_Review2BandCount", Mathf.Max(2, settings.bandCount));
            Shader.SetGlobalFloat("_Review2EdgeThreshold", settings.edgeThreshold);
            Shader.SetGlobalFloat("_Review2NormalWeight", settings.normalWeight);
            Shader.SetGlobalFloat("_Review2DistanceAttenuation", settings.distanceAttenuation);
            Shader.SetGlobalFloat("_Review2NearDepth", settings.nearDepth);
            Shader.SetGlobalFloat("_Review2FarDepth", settings.farDepth);
            Shader.SetGlobalFloat("_Review2LensWarp", settings.lensWarp);
        }

        public void RunAllTests()
        {
            if (testRunner != null) testRunner.RunAllTests();
        }

        public string SaveSession(float fps, string testSummary)
        {
            string path = Path.Combine(Application.persistentDataPath, "review2_session.json");
            Review2Session session = new Review2Session
            {
                timestampUtc = DateTime.UtcNow.ToString("o"),
                unityVersion = Application.unityVersion,
                graphicsDevice = SystemInfo.graphicsDeviceName,
                graphicsApi = SystemInfo.graphicsDeviceType.ToString(),
                screenWidth = Screen.width,
                screenHeight = Screen.height,
                graphicsMemoryMb = SystemInfo.graphicsMemorySize,
                measuredFps = fps,
                bandCount = settings != null ? settings.bandCount : 0,
                edgeThreshold = settings != null ? settings.edgeThreshold : 0f,
                distanceAttenuation = settings != null ? settings.distanceAttenuation : 0f,
                lensWarp = settings != null ? settings.lensWarp : 0f,
                testSummary = testSummary
            };
            File.WriteAllText(path, JsonUtility.ToJson(session, true));
            LastSessionPath = path;
            return path;
        }
    }
}
