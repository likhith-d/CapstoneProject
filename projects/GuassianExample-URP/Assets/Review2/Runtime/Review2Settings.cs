using UnityEngine;

namespace Review2
{
    [CreateAssetMenu(fileName = "Review2Settings", menuName = "Review2/Settings")]
    public class Review2Settings : ScriptableObject
    {
        [Header("Cartoon / NPR")]
        [Range(2, 10)] public int bandCount = 6;
        [Range(0.001f, 1f)] public float edgeThreshold = 0.08f;
        [Range(0f, 2f)] public float normalWeight = 0.65f;
        [Range(0f, 1f)] public float distanceAttenuation = 0.85f;
        [Range(0f, 1f)] public float nearDepth = 0.05f;
        [Range(0f, 1f)] public float farDepth = 0.90f;

        [Header("Stylized Camera")]
        [Range(-25f, 25f)] public float fovOffset = 0f;
        [Range(-0.30f, 0.30f)] public float lensWarp = 0.08f;
        [Range(0f, 2f)] public float speedRemapAlpha = 0.35f;
        [Range(0f, 12f)] public float bankingLambda = 3.0f;

        [Header("Evaluation")]
        public int targetWidth = 1280;
        public int targetHeight = 720;
        public int targetFps = 30;
        public float farDepthReference = 100f;
    }
}
