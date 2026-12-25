using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;

namespace Review2
{
    public class Review2NPRPass : ScriptableRenderPass
    {
        private readonly Material _material;

        public Review2NPRPass(Material material)
        {
            _material = material;

            // Ask URP to provide the camera depth and normal textures
            // used by the NPR shader.
            ConfigureInput(
                ScriptableRenderPassInput.Depth |
                ScriptableRenderPassInput.Normal
            );
        }

        public override void RecordRenderGraph(
            RenderGraph renderGraph,
            ContextContainer frameData)
        {
            if (_material == null)
                return;

            UniversalResourceData resourceData =
                frameData.Get<UniversalResourceData>();

            // We need the active camera color texture as input.
            // If the camera is rendering directly to the back buffer,
            // there is no texture we can sample from.
            if (resourceData.isActiveTargetBackBuffer)
                return;

            TextureHandle source = resourceData.activeColorTexture;

            // Create a destination texture with the same properties
            // as the current camera color texture.
            var destinationDesc = renderGraph.GetTextureDesc(source);
            destinationDesc.name = "Review2 NPR Output";
            destinationDesc.clearBuffer = false;
            destinationDesc.depthBufferBits = 0;

            TextureHandle destination =
                renderGraph.CreateTexture(destinationDesc);

            // Apply shader pass 0 to the camera image.
            var blitParams = new RenderGraphUtils.BlitMaterialParameters(
                source,
                destination,
                _material,
                0
            );

            renderGraph.AddBlitPass(
                blitParams,
                passName: "Review2 NPR"
            );

            // Tell URP that the processed image is now the active
            // camera color texture.
            resourceData.cameraColor = destination;
        }
    }
}