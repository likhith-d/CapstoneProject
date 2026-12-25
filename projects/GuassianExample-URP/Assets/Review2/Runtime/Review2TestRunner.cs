using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Review2
{
    [Serializable]
    public class Review2TestResult
    {
        public string id;
        public string description;
        public bool passed;
        public string details;
    }

    [Serializable]
    public class Review2TestReport
    {
        public string timestampUtc;
        public List<Review2TestResult> tests = new List<Review2TestResult>();
    }

    public class Review2TestRunner : MonoBehaviour
    {
        public bool runOnStart = true;
        public float runtimeSeconds = 3f;
        public Review2IntegrationManager manager;
        public Review2TestReport LastReport { get; private set; }
        public string LastReportPath { get; private set; }

        float _fpsAccum;
        int _fpsFrames;
        float _fpsTimer;

        void Start()
        {
            if (runOnStart) RunAllTests();
        }

        void Update()
        {
            _fpsTimer += Time.unscaledDeltaTime;
            _fpsAccum += Time.unscaledDeltaTime > 0f ? 1f / Time.unscaledDeltaTime : 0f;
            _fpsFrames++;
        }

        public float GetMeasuredFps()
        {
            return _fpsFrames > 0 ? _fpsAccum / _fpsFrames : 0f;
        }

        public void ResetFpsWindow()
        {
            _fpsAccum = 0f;
            _fpsFrames = 0;
            _fpsTimer = 0f;
        }

        public void RunAllTests()
        {
            LastReport = new Review2TestReport
            {
                timestampUtc = DateTime.UtcNow.ToString("o")
            };

            Add("TC-01", "Settings object is available", manager != null && manager.settings != null,
                manager != null && manager.settings != null ? "Configuration loaded" : "Assign Review2Settings");

            float attenNear = DistanceAttenuation(0.1f, 0.05f, 0.9f, 0.85f);
            float attenFar = DistanceAttenuation(0.9f, 0.05f, 0.9f, 0.85f);
            Add("TC-02", "Distance attenuation decreases with depth", attenNear > attenFar,
                $"near={attenNear:0.000}, far={attenFar:0.000}");

            Color q = Quantize(new Color(0.23f, 0.61f, 0.94f), 6);
            bool quantized = Mathf.Abs(q.r * 6f - Mathf.Round(q.r * 6f)) < 0.001f &&
                             Mathf.Abs(q.g * 6f - Mathf.Round(q.g * 6f)) < 0.001f &&
                             Mathf.Abs(q.b * 6f - Mathf.Round(q.b * 6f)) < 0.001f;
            Add("TC-03", "Toon quantization produces discrete bands", quantized, $"q={q}");

            bool cameraOk = manager != null && manager.stylizedCamera != null &&
                            manager.stylizedCamera.CurrentFov >= 25f && manager.stylizedCamera.CurrentFov <= 110f;
            Add("TC-04", "Stylized camera remains within safe FOV bounds", cameraOk,
                manager != null && manager.stylizedCamera != null ? $"FOV={manager.stylizedCamera.CurrentFov:0.0}" : "Camera not assigned");

            bool gpuInfo = !string.IsNullOrWhiteSpace(SystemInfo.graphicsDeviceName);
            Add("TC-05", "GPU / graphics API information is readable", gpuInfo,
                $"GPU={SystemInfo.graphicsDeviceName}; API={SystemInfo.graphicsDeviceType}");

            bool screenOk = Screen.width > 0 && Screen.height > 0;
            Add("TC-06", "Runtime display target is valid", screenOk, $"{Screen.width}x{Screen.height}");

            bool integrationOk = Review2IntegrationManager.Instance != null;
            Add("TC-07", "Integration manager is active", integrationOk,
                integrationOk ? "Central integration layer active" : "Missing Review2IntegrationManager");

            try
            {
                string temp = Path.Combine(Application.temporaryCachePath, "review2_json_test.json");
                File.WriteAllText(temp, JsonUtility.ToJson(new Dummy { value = 42 }, true));
                Dummy d = JsonUtility.FromJson<Dummy>(File.ReadAllText(temp));
                Add("TC-08", "Local JSON store write/read round-trip", d != null && d.value == 42, $"value={d?.value}");
            }
            catch (Exception e)
            {
                Add("TC-08", "Local JSON store write/read round-trip", false, e.Message);
            }

            SaveReport();
            ResetFpsWindow();
        }

        void Add(string id, string description, bool passed, string details)
        {
            LastReport.tests.Add(new Review2TestResult
            {
                id = id,
                description = description,
                passed = passed,
                details = details
            });
        }

        public string SaveReport()
        {
            string path = Path.Combine(Application.persistentDataPath, "review2_test_report.json");
            File.WriteAllText(path, JsonUtility.ToJson(LastReport, true));
            LastReportPath = path;
            return path;
        }

        public int PassedCount()
        {
            if (LastReport == null) return 0;
            int n = 0;
            foreach (var t in LastReport.tests) if (t.passed) n++;
            return n;
        }

        public int TotalCount() => LastReport?.tests.Count ?? 0;

        public string CompactSummary()
        {
            return $"{PassedCount()}/{TotalCount()} tests passed";
        }

        public static float DistanceAttenuation(float depth01, float nearDepth, float farDepth, float strength)
        {
            float denom = Mathf.Max(0.0001f, farDepth - nearDepth);
            float t = Mathf.Clamp01((depth01 - nearDepth) / denom);
            float distanceFactor = 1f - t;
            return Mathf.Lerp(1f, distanceFactor, Mathf.Clamp01(strength));
        }

        public static Color Quantize(Color c, int bands)
        {
            float b = Mathf.Max(2, bands);
            return new Color(
                Mathf.Floor(c.r * b + 0.0001f) / b,
                Mathf.Floor(c.g * b + 0.0001f) / b,
                Mathf.Floor(c.b * b + 0.0001f) / b,
                c.a);
        }

        [Serializable]
        class Dummy { public int value; }
    }
}
