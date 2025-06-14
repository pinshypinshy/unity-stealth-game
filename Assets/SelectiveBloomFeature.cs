using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic;

public class SelectiveBloomFeature : ScriptableRendererFeature
{
    class BloomPass : ScriptableRenderPass
    {
        private FilteringSettings filteringSettings;
        private Material bloomMaterial;
        private RenderTargetIdentifier currentTarget;

        public BloomPass(LayerMask layerMask)
        {
            filteringSettings = new FilteringSettings(RenderQueueRange.all, layerMask);
            renderPassEvent = RenderPassEvent.AfterRenderingTransparents;

            Shader shader = Shader.Find("Hidden/Universal Render Pipeline/Bloom");
            if (shader != null)
                bloomMaterial = CoreUtils.CreateEngineMaterial(shader);
        }

        public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
        {
            currentTarget = renderingData.cameraData.renderer.cameraColorTarget;
            ConfigureTarget(currentTarget);
        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (bloomMaterial == null)
                return;

            CommandBuffer cmd = CommandBufferPool.Get("Selective Bloom");

            var shaderTagIdList = new List<ShaderTagId> { new ShaderTagId("UniversalForward") };
            var drawSettings = CreateDrawingSettings(shaderTagIdList, ref renderingData, SortingCriteria.CommonTransparent);

            drawSettings.overrideMaterial = bloomMaterial;

            context.DrawRenderers(renderingData.cullResults, ref drawSettings, ref filteringSettings);
            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }
    }

    [System.Serializable]
    public class BloomSettings
    {
        public LayerMask bloomLayer = 0;
    }

    public BloomSettings settings = new BloomSettings();

    BloomPass bloomPass;

    public override void Create()
    {
        bloomPass = new BloomPass(settings.bloomLayer);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        renderer.EnqueuePass(bloomPass);
    }
}
