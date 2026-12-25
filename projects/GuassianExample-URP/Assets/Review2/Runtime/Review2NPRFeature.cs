using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Review2
{
    public class Review2NPRFeature : ScriptableRendererFeature
    {
        [SerializeField] private Material material;

        [SerializeField]
        private RenderPassEvent passEvent =
            RenderPassEvent.AfterRenderingPostProcessing;

        private Review2NPRPass _pass;

        public override void Create()
        {
            if (material == null)
            {
                Shader shader = Shader.Find("Hidden/Review2/NPR");

                if (shader != null)
                    material = CoreUtils.CreateEngineMaterial(shader);
            }

            if (material != null)
            {
                _pass = new Review2NPRPass(material)
                {
                    renderPassEvent = passEvent
                };
            }
        }

        public override void AddRenderPasses(
            ScriptableRenderer renderer,
            ref RenderingData renderingData)
        {
            if (_pass == null || material == null)
                return;

            if (renderingData.cameraData.cameraType != CameraType.Game)
                return;

            renderer.EnqueuePass(_pass);
        }

        protected override void Dispose(bool disposing)
        {
            if (material != null)
            {
                CoreUtils.Destroy(material);
                material = null;
            }
        }
    }
}