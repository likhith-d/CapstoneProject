using UnityEngine;

namespace Review2
{
    [RequireComponent(typeof(Camera))]
    public class StylizedCameraController : MonoBehaviour
    {
        public Review2Settings settings;
        public Transform target;
        public bool autoOrbit = true;
        public float orbitRadius = 5f;
        public float orbitHeight = 1.5f;
        public float orbitSpeed = 18f;
        public float manualBank = 0f;

        Camera _camera;
        float _baseFov;
        float _angle;

        public float CurrentFov => _camera != null ? _camera.fieldOfView : 0f;

        void Awake()
        {
            _camera = GetComponent<Camera>();
            _baseFov = _camera.fieldOfView;
            _angle = transform.eulerAngles.y;
        }

        void LateUpdate()
        {
            if (_camera == null) _camera = GetComponent<Camera>();

            if (settings != null)
            {
                _camera.fieldOfView = Mathf.Clamp(_baseFov + settings.fovOffset, 25f, 110f);
                Shader.SetGlobalFloat("_Review2LensWarp", settings.lensWarp);
            }

            if (autoOrbit && target != null)
            {
                _angle += orbitSpeed * Time.deltaTime;
                float t = Mathf.Repeat(_angle / 360f, 1f);
                float remapped = Mathf.Pow(t, 1f + (settings != null ? settings.speedRemapAlpha : 0f));
                float a = remapped * Mathf.PI * 2f;
                Vector3 p = target.position + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * orbitRadius;
                p.y += orbitHeight;
                transform.position = p;
                Vector3 look = (target.position - transform.position).normalized;
                if (look.sqrMagnitude > 0.001f)
                {
                    Quaternion lookRot = Quaternion.LookRotation(look, Vector3.up);
                    float bank = manualBank;
                    if (settings != null) bank += Mathf.Sin(a) * settings.bankingLambda;
                    transform.rotation = lookRot * Quaternion.AngleAxis(bank, Vector3.forward);
                }
            }
        }

        public void SetStylization(float fovOffset, float lensWarp)
        {
            if (settings == null) return;
            settings.fovOffset = fovOffset;
            settings.lensWarp = lensWarp;
        }
    }
}
