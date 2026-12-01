using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace BKPureNature
{
    /// <summary>
    /// Renderer Feature compatible con Unity 6 / URP usando
    /// el modo Compatibility Mode, sin RenderGraph.
    /// </summary>
    public class PureVolumetricFogRendererFeature : ScriptableRendererFeature
    {
        public enum FogResolution
        {
            Full = 1,
            Half = 2,
            Quarter = 4
        }

        [Header("Fog Settings")]

        [Tooltip("Resolución utilizada para el efecto. En esta versión el fog se dibuja directamente sobre la cámara.")]
        [SerializeField]
        private FogResolution resolution = FogResolution.Half;

        [Tooltip("Tolerancia de profundidad.")]
        [SerializeField, Range(0.01f, 1f)]
        private float depthTolerance = 0.1f;

        private PureVolumetricFogPass _pass;

        private static readonly HashSet<PureVolumetricFogRendererFeature> s_instances =
            new HashSet<PureVolumetricFogRendererFeature>();

        private sealed class CameraRenderState
        {
            public int sequence;
            public int handledAt;
        }

        private static ConditionalWeakTable<Camera, CameraRenderState> s_cameraStates =
            new ConditionalWeakTable<Camera, CameraRenderState>();

        private static bool s_sequenceHookInstalled;

        /// <summary>
        /// Indica si existe una instancia activa de esta Renderer Feature.
        /// </summary>
        public static bool IsInstalled
        {
            get
            {
                foreach (PureVolumetricFogRendererFeature feature in s_instances)
                {
                    if (feature != null && feature.isActive)
                        return true;
                }

                return false;
            }
        }

        public FogResolution Resolution => resolution;

        // ---------------------------------------------------------
        // RESET
        // ---------------------------------------------------------

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSessionState()
        {
            RenderPipelineManager.endCameraRendering -= OnEndCameraRendering;

            s_sequenceHookInstalled = false;

            s_cameraStates =
                new ConditionalWeakTable<Camera, CameraRenderState>();

            s_instances.RemoveWhere(feature => feature == null);

            if (s_instances.Count > 0)
            {
                RenderPipelineManager.endCameraRendering += OnEndCameraRendering;
                s_sequenceHookInstalled = true;
            }
        }

        // ---------------------------------------------------------
        // CREATE
        // ---------------------------------------------------------

        public override void Create()
        {
            s_instances.Add(this);

            if (!s_sequenceHookInstalled)
            {
                RenderPipelineManager.endCameraRendering += OnEndCameraRendering;
                s_sequenceHookInstalled = true;
            }

            if (_pass != null)
            {
                _pass.Dispose();
            }

            _pass = new PureVolumetricFogPass();

            // Dibujamos el fog después de los transparentes.
            _pass.renderPassEvent = RenderPassEvent.AfterRenderingTransparents;

            // Necesitamos profundidad para el fog.
            _pass.ConfigureInput(ScriptableRenderPassInput.Depth);
        }

        // ---------------------------------------------------------
        // ADD PASS
        // ---------------------------------------------------------

        public override void AddRenderPasses(
            ScriptableRenderer renderer,
            ref RenderingData renderingData)
        {
            Camera camera = renderingData.cameraData.camera;

            if (camera == null)
                return;

            if (camera.cameraType == CameraType.Preview)
                return;

            if (!isActive)
                return;

            if (PureVolumetricFog.ActiveVolumes.Count == 0)
                return;

            if (_pass == null)
            {
                Create();
            }

            _pass.Setup(
                (int)resolution,
                depthTolerance
            );

            renderer.EnqueuePass(_pass);

            CameraRenderState state =
                s_cameraStates.GetValue(
                    camera,
                    key => new CameraRenderState()
                );

            state.handledAt = state.sequence;
        }

        // ---------------------------------------------------------
        // DISPOSE
        // ---------------------------------------------------------

        protected override void Dispose(bool disposing)
        {
            s_instances.Remove(this);

            if (_pass != null)
            {
                _pass.Dispose();
                _pass = null;
            }

            if (s_instances.Count == 0)
            {
                RenderPipelineManager.endCameraRendering -= OnEndCameraRendering;

                s_sequenceHookInstalled = false;

                s_cameraStates =
                    new ConditionalWeakTable<Camera, CameraRenderState>();
            }
        }

        // ---------------------------------------------------------
        // CAMERA STATE
        // ---------------------------------------------------------

        private static void OnEndCameraRendering(
            ScriptableRenderContext context,
            Camera camera)
        {
            if (camera == null)
                return;

            if (s_cameraStates.TryGetValue(
                camera,
                out CameraRenderState state))
            {
                state.sequence++;
            }
        }

        // ---------------------------------------------------------
        // CHECK CAMERA
        // ---------------------------------------------------------

        internal static bool HandlesCamera(Camera camera)
        {
            if (camera == null)
                return false;

            if (!IsInstalled)
                return false;

            if (!s_cameraStates.TryGetValue(
                camera,
                out CameraRenderState state))
            {
                return false;
            }

            return state.handledAt >= state.sequence - 1;
        }

        // =========================================================
        // RENDER PASS
        // =========================================================

        private class PureVolumetricFogPass : ScriptableRenderPass
        {
            private static readonly int GroundFogPixelScaleId =
                Shader.PropertyToID("_GroundFogPixelScale");

            private static readonly ProfilingSampler s_fogSampler =
                new ProfilingSampler("Pure Volumetric Fog");

            private readonly List<PureVolumetricFog.DrawRequest> _draws =
                new List<PureVolumetricFog.DrawRequest>();

            private int _divisor = 2;

            private float _depthTolerance = 0.1f;

            // -----------------------------------------------------
            // SETUP
            // -----------------------------------------------------

            public void Setup(
                int divisor,
                float depthTolerance)
            {
                _divisor = Mathf.Max(divisor, 1);

                _depthTolerance = depthTolerance;
            }

            // -----------------------------------------------------
            // DISPOSE
            // -----------------------------------------------------

            public void Dispose()
            {
                _draws.Clear();
            }

            // -----------------------------------------------------
            // COLLECT FOG
            // -----------------------------------------------------

            private bool CollectDraws(Camera camera)
            {
                _draws.Clear();

                IReadOnlyList<PureVolumetricFog> volumes =
                    PureVolumetricFog.ActiveVolumes;

                if (volumes == null)
                    return false;

                for (int i = 0; i < volumes.Count; i++)
                {
                    PureVolumetricFog volume = volumes[i];

                    if (volume == null)
                        continue;

                    if (volume.TryGetDraw(
                        camera,
                        out PureVolumetricFog.DrawRequest request))
                    {
                        _draws.Add(request);
                    }
                }

                return _draws.Count > 0;
            }

            // -----------------------------------------------------
            // CAMERA SETUP
            // -----------------------------------------------------

            public override void OnCameraSetup(
                CommandBuffer cmd,
                ref RenderingData renderingData)
            {
                ConfigureInput(ScriptableRenderPassInput.Depth);
            }

            // -----------------------------------------------------
            // EXECUTE
            // -----------------------------------------------------

            public override void Execute(
                ScriptableRenderContext context,
                ref RenderingData renderingData)
            {
                Camera camera =
                    renderingData.cameraData.camera;

                if (camera == null)
                    return;

                if (!CollectDraws(camera))
                    return;

                if (_draws.Count == 0)
                    return;

                CommandBuffer cmd =
                    CommandBufferPool.Get("Pure Volumetric Fog");

                using (new ProfilingScope(
                    cmd,
                    s_fogSampler))
                {
                    // Escala utilizada por el shader del fog.
                    cmd.SetGlobalFloat(
                        GroundFogPixelScaleId,
                        _divisor
                    );

                    // Dibujar cada volumen.
                    for (int i = 0; i < _draws.Count; i++)
                    {
                        PureVolumetricFog.DrawRequest draw =
                            _draws[i];

                        if (draw.mesh == null)
                            continue;

                        if (draw.material == null)
                            continue;

                        cmd.DrawMesh(
                            draw.mesh,
                            draw.matrix,
                            draw.material,
                            0,
                            0
                        );
                    }

                    // Restaurar valor.
                    cmd.SetGlobalFloat(
                        GroundFogPixelScaleId,
                        1f
                    );
                }

                context.ExecuteCommandBuffer(cmd);

                CommandBufferPool.Release(cmd);
            }
        }
    }
}