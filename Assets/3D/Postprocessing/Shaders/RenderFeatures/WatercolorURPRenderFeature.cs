using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.RenderGraphModule;

using UnityEngine.Rendering.RenderGraphModule.Util;

public class WatercolorURPRenderFeature : ScriptableRendererFeature
{
    [SerializeField] WatercolorURPRenderFeatureSettings settings;
    WatercolorUrpRenderFeaturePass m_ScriptablePass;

    public override void Create()
    {
        m_ScriptablePass = new WatercolorUrpRenderFeaturePass(settings);

        m_ScriptablePass.renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        renderer.EnqueuePass(m_ScriptablePass);
    }

    [Serializable]
    public class WatercolorURPRenderFeatureSettings
    {
        public ComputeShader computeShader;
        public Material postprocessMaterial;
    }

    class WatercolorUrpRenderFeaturePass : ScriptableRenderPass
    {
        readonly WatercolorURPRenderFeatureSettings _settings;

        private static readonly int DepthMapID = Shader.PropertyToID("_DepthMap");
        private static readonly int LayerMaskID = Shader.PropertyToID("_LayerMask");
        private static readonly int JfaResultID = Shader.PropertyToID("_JFAResult");
        private static readonly int InitializeResultID = Shader.PropertyToID("_InitializeResult");
        private static readonly int WidthID = Shader.PropertyToID("_Width");
        private static readonly int HeightID = Shader.PropertyToID("_Height");
        private static readonly int InputTextureID = Shader.PropertyToID("_InputTexture");
        private static readonly int OutputTextureID = Shader.PropertyToID("_OutputTexture");
        private static readonly int StepSizeID = Shader.PropertyToID("_StepSize");
        
        public WatercolorUrpRenderFeaturePass(WatercolorURPRenderFeatureSettings settings)
        {
            this._settings = settings;
        }

        private class JfaPassData
        {
            public ComputeShader computeShader;
            public int kernel;
            public TextureHandle inputTexture;
            public TextureHandle outputTexture;
            public TextureHandle depthTexture;
            public TextureHandle initializeResult;
            public int step;
            public Vector2Int resolution;
            public int width;
            public int height;
            public float depthThreshold;
            public int groupsX;
            public int groupsY;
        }

        private class PostprocessPassData
        {
            public Material material;
            public TextureHandle sourceColor;
            public TextureHandle jfaResultTexture;
            public TextureHandle initializeResult;
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            if (_settings.computeShader == null) return;

            UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();

            TextureHandle cameraDepth = resourceData.cameraDepthTexture;

            TextureHandle cameraColor = resourceData.activeColorTexture;
            TextureDesc desc = cameraColor.GetDescriptor(renderGraph);
            
            desc.colorFormat = GraphicsFormat.R32G32B32A32_SFloat;
            desc.depthBufferBits = DepthBits.None;
            desc.msaaSamples = MSAASamples.None;
            desc.enableRandomWrite = true;
            desc.filterMode = FilterMode.Point;
            desc.wrapMode = TextureWrapMode.Clamp;

            int width = desc.width;
            int height = desc.height;

            desc.name = "JFA Texture1";
            TextureHandle inputTexture = renderGraph.CreateTexture(desc);
            desc.name = "JFA Texture2";
            TextureHandle outputTexture = renderGraph.CreateTexture(desc);
            desc.name = "JFA initializeResult";
            TextureHandle initializeResult = renderGraph.CreateTexture(desc);
            desc.name = "LayerMask";
            TextureHandle LayerMask = renderGraph.CreateTexture(desc);

            int jfaInitializeKernel = _settings.computeShader.FindKernel("JFAInitialize");
            int jfaStepKernel = _settings.computeShader.FindKernel("JFAStep");
            int jfaResultKernel = _settings.computeShader.FindKernel("JFAResult");

            _settings.computeShader.GetKernelThreadGroupSizes(jfaInitializeKernel, out uint initThreadX, out uint initThreadY, out _);
            _settings.computeShader.GetKernelThreadGroupSizes(jfaStepKernel, out uint jfaStepThreadX, out uint jfaStepThreadY, out _);
            _settings.computeShader.GetKernelThreadGroupSizes(jfaResultKernel, out uint jfaResultThreadX, out uint jfaResultThreadY, out _);

            AddJfaInitializePass(
                renderGraph,
                cameraColor,
                inputTexture,
                cameraDepth,
                initializeResult,
                jfaInitializeKernel,
                width,
                height,
                initThreadX,
                initThreadY);

            
            int step = Mathf.NextPowerOfTwo(Mathf.Max(width, height)) / 2;
            
            while (step >= 1)
            {
                bool isFinalStep = step == 1;
            
                AddJfaStepPass(
                    renderGraph,
                    inputTexture,
                    outputTexture,
                    jfaStepKernel,
                    width,
                    height,
                    step,
                    jfaStepThreadX,
                    jfaStepThreadY,
                    isFinalStep);
            
                (inputTexture, outputTexture) = (outputTexture, inputTexture);
            
                step /= 2;
            }
            
            AddJfaResultPass(
                renderGraph,
                inputTexture,
                outputTexture,
                jfaResultKernel,
                width,
                height,
                jfaResultThreadX,
                jfaResultThreadY);

            // if (settings.postprocessMaterial != null)
            // {
            //     TextureDesc finalTextureDesc = cameraColor.GetDescriptor(renderGraph);
            //     finalTextureDesc.name = "Final Texture";
            //     TextureHandle finalTexture = renderGraph.CreateTexture(finalTextureDesc);
            //
            //     var blitParams = new RenderGraphUtils.BlitMaterialParameters(cameraColor, finalTexture, settings.postprocessMaterial, 0);
            //     renderGraph.AddBlitPass(blitParams, "Apply Watercolor PostProcess");
            //
            //     resourceData.cameraColor = finalTexture;
            // }

            if (_settings.postprocessMaterial != null)
            {
                TextureDesc finalTextureDesc = cameraColor.GetDescriptor(renderGraph);
                finalTextureDesc.name = "Final Texture";
                finalTextureDesc.depthBufferBits = DepthBits.None;
                TextureHandle finalTexture = renderGraph.CreateTexture(finalTextureDesc);

                using (var builder = renderGraph.AddRasterRenderPass<PostprocessPassData>("Apply Postprocess", out var passData))
                {
                    passData.material = _settings.postprocessMaterial;
                    passData.sourceColor = cameraColor;
                    passData.jfaResultTexture = outputTexture;
                    passData.initializeResult = initializeResult;

                    builder.UseTexture(passData.sourceColor, AccessFlags.Read);
                    builder.UseTexture(passData.jfaResultTexture, AccessFlags.Read);
                    builder.UseTexture(passData.initializeResult, AccessFlags.Read);
                    builder.SetRenderAttachment(finalTexture, 0, AccessFlags.Write);

                    builder.SetRenderFunc(static (PostprocessPassData data, RasterGraphContext context) =>
                    {
                        Blitter.BlitTexture(context.cmd, data.sourceColor, new Vector4(1, 1, 0, 0), data.material, 0);
                    });

                    resourceData.cameraColor = finalTexture;
                }
            }
        }

        private void AddJfaInitializePass(
            RenderGraph renderGraph,
            TextureHandle cameraColor,
            TextureHandle outputTexture,
            TextureHandle cameraDepth,
            TextureHandle initializeResult,
            int kernel,
            int width,
            int height,
            uint threadX,
            uint threadY)
        {
            using (var builder = renderGraph.AddComputePass<JfaPassData>("JFA Initialize", out var passData))
            {
                passData.computeShader = _settings.computeShader;
                passData.kernel = kernel;

                passData.inputTexture = cameraColor;
                passData.outputTexture = outputTexture;
                passData.initializeResult = initializeResult;

                passData.width = width;
                passData.height = height;

                passData.groupsX = Mathf.CeilToInt((float)width / threadX);
                passData.groupsY = Mathf.CeilToInt((float)height / threadY);
                
                passData.depthTexture = cameraDepth;
                
                builder.UseTexture(cameraDepth, AccessFlags.Read);
                builder.UseTexture(cameraColor, AccessFlags.Read);
                builder.UseTexture(outputTexture, AccessFlags.Write);
                builder.UseTexture(initializeResult, AccessFlags.Write);
                
                builder.SetGlobalTextureAfterPass(initializeResult, InitializeResultID);
                
                builder.SetRenderFunc(static (JfaPassData data, ComputeGraphContext context) =>
                {
                    ExecuteJfaInitialize(data, context);
                });
            }
        }

        private static void ExecuteJfaInitialize(JfaPassData data, ComputeGraphContext renderGraphContext)
        {
            var cmd = renderGraphContext.cmd;

            cmd.SetComputeTextureParam(data.computeShader, data.kernel, InputTextureID, data.inputTexture);

            cmd.SetComputeTextureParam(data.computeShader, data.kernel, OutputTextureID, data.outputTexture);
            
            cmd.SetComputeTextureParam(data.computeShader, data.kernel, InitializeResultID, data.initializeResult);
            
            cmd.SetComputeTextureParam(data.computeShader, data.kernel, DepthMapID, data.depthTexture);

            cmd.SetComputeIntParam(data.computeShader, WidthID, data.width);

            cmd.SetComputeIntParam(data.computeShader, HeightID, data.height);

            cmd.DispatchCompute(data.computeShader, data.kernel, data.groupsX, data.groupsY, 1);
        }

        private void AddJfaStepPass(
            RenderGraph renderGraph,
            TextureHandle inputTexture,
            TextureHandle outputTexture,
            int kernel,
            int width,
            int height,
            int step,
            uint threadX,
            uint threadY,
            bool isFinalStep)
        {
            using (var builder = renderGraph.AddComputePass<JfaPassData>($"JFA Step {step}", out var passData))
            {
                passData.computeShader = _settings.computeShader;
                passData.kernel = kernel;

                passData.inputTexture = inputTexture;
                passData.outputTexture = outputTexture;

                passData.width = width;
                passData.height = height;
                passData.step = step;

                passData.groupsX = Mathf.CeilToInt((float)width / threadX);
                passData.groupsY = Mathf.CeilToInt((float)height / threadY);

                builder.UseTexture(inputTexture, AccessFlags.Read);
                builder.UseTexture(outputTexture, AccessFlags.Write);

                if (isFinalStep)
                {
                    builder.SetGlobalTextureAfterPass(outputTexture, JfaResultID);
                }

                builder.SetRenderFunc(static (JfaPassData data, ComputeGraphContext context) =>
                {
                    ExecuteJfaStep(data, context);
                });
            }
        }

        private static void ExecuteJfaStep(JfaPassData data, ComputeGraphContext renderGraphContext)
        {
            var cmd = renderGraphContext.cmd;

            cmd.SetComputeTextureParam(data.computeShader, data.kernel, InputTextureID, data.inputTexture);

            cmd.SetComputeTextureParam(data.computeShader, data.kernel, OutputTextureID, data.outputTexture);

            cmd.SetComputeIntParam(data.computeShader, WidthID, data.width);

            cmd.SetComputeIntParam(data.computeShader, HeightID, data.height);

            cmd.SetComputeIntParam(data.computeShader, StepSizeID, data.step);

            cmd.DispatchCompute(data.computeShader, data.kernel, data.groupsX, data.groupsY, 1);
        }
        
        private void AddJfaResultPass(
            RenderGraph renderGraph,
            TextureHandle inputTexture,
            TextureHandle outputTexture,
            int kernel,
            int width,
            int height,
            uint threadX,
            uint threadY)
        {
            using (var builder = renderGraph.AddComputePass<JfaPassData>($"JFA Result", out var passData))
            {
                passData.computeShader = _settings.computeShader;
                passData.kernel = kernel;

                passData.inputTexture = inputTexture;
                passData.outputTexture = outputTexture;

                passData.width = width;
                passData.height = height;

                passData.groupsX = Mathf.CeilToInt((float)width / threadX);
                passData.groupsY = Mathf.CeilToInt((float)height / threadY);

                builder.UseTexture(inputTexture, AccessFlags.Read);
                builder.UseTexture(outputTexture, AccessFlags.Write);

                builder.SetGlobalTextureAfterPass(outputTexture, JfaResultID);

                builder.SetRenderFunc(static (JfaPassData data, ComputeGraphContext context) =>
                {
                    ExecuteJfaResult(data, context);
                });
            }
        }

        private static void ExecuteJfaResult(JfaPassData data, ComputeGraphContext renderGraphContext)
        {
            var cmd = renderGraphContext.cmd;

            cmd.SetComputeTextureParam(data.computeShader, data.kernel, InputTextureID, data.inputTexture);

            cmd.SetComputeTextureParam(data.computeShader, data.kernel, OutputTextureID, data.outputTexture);

            cmd.SetComputeIntParam(data.computeShader, WidthID, data.width);

            cmd.SetComputeIntParam(data.computeShader, HeightID, data.height);

            cmd.SetComputeIntParam(data.computeShader, StepSizeID, data.step);

            cmd.DispatchCompute(data.computeShader, data.kernel, data.groupsX, data.groupsY, 1);
        }
    }
}
