// DXR Cockpit Simulator — Phase 1 Real-Time Right-Side Wing Mirror System
// Uses a genuine Unity Camera + RenderTexture with controlled mobile update frequency and horizontal UV mirror flip.

using UnityEngine;
using DXR.Core;

namespace DXR.Cockpit
{
    /// <summary>
    /// Renders a live rear-facing reflection into a RenderTexture displayed on the 3D right wing mirror glass.
    /// Uses manual throttled Camera.Render() calls and material UV horizontal flipping for Vulkan/GLES3 mobile stability.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RightSideMirrorRenderer : MonoBehaviour, IMirrorRenderer
    {
        private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");
        private static readonly int MainTexId = Shader.PropertyToID("_MainTex");
        private static readonly int BaseMapStId = Shader.PropertyToID("_BaseMap_ST");
        private static readonly int MainTexStId = Shader.PropertyToID("_MainTex_ST");

        [Header("Mirror Components")]
        [SerializeField] private Camera _mirrorCamera;
        [SerializeField] private Renderer _mirrorGlassRenderer;
        [SerializeField] private RenderTexture _assignedRenderTexture;
        [SerializeField] private CockpitQualityConfig _qualityConfig;

        [Header("Mobile Performance & Framing")]
        [SerializeField] private CockpitQualityTier _activeTier = CockpitQualityTier.Medium;
        [SerializeField] private int _resolutionWidth = 384;
        [SerializeField] private int _resolutionHeight = 192;
        [SerializeField, Range(5, 60)] private int _targetRefreshRateHz = 30;
        [SerializeField] private float _mirrorFieldOfView = 42f;
        [SerializeField] private float _mirrorNearClip = 0.25f;
        [SerializeField] private float _mirrorFarClip = 220f;
        [SerializeField] private bool _horizontalMirrorFlip = true;

        private bool _ownsRuntimeRenderTexture;
        private float _renderAccumulatorSeconds;
        private MaterialPropertyBlock _propertyBlock;

        public Camera MirrorCamera => _mirrorCamera;
        public Renderer MirrorGlassRenderer => _mirrorGlassRenderer;
        public RenderTexture TargetRenderTexture => _assignedRenderTexture;
        public int ResolutionWidth => _resolutionWidth;
        public int ResolutionHeight => _resolutionHeight;
        public int TargetRefreshRateHz => _targetRefreshRateHz;
        public bool IsHorizontalFlipEnabled => _horizontalMirrorFlip;
        public CockpitQualityTier ActiveTier => _activeTier;

        /// <summary>
        /// Binds mirror camera, glass mesh renderer, and optional serialized RenderTexture asset.
        /// </summary>
        public void Initialize(
            Camera mirrorCamera,
            Renderer mirrorGlassRenderer,
            CockpitQualityConfig qualityConfig,
            RenderTexture externalRenderTexture = null,
            CockpitQualityTier initialTier = CockpitQualityTier.Medium)
        {
            _mirrorCamera = mirrorCamera;
            _mirrorGlassRenderer = mirrorGlassRenderer;
            _qualityConfig = qualityConfig != null ? qualityConfig : CockpitQualityConfig.CreateRuntimeDefaults();
            _activeTier = initialTier;

            if (externalRenderTexture != null)
            {
                ReleaseOwnedRenderTexture();
                _assignedRenderTexture = externalRenderTexture;
                _ownsRuntimeRenderTexture = false;
                _resolutionWidth = externalRenderTexture.width;
                _resolutionHeight = externalRenderTexture.height;
            }

            ApplyQualityTier(_activeTier);
            DxrLogger.Info(DxrLogCategory.Cockpit,
                $"RightSideMirrorRenderer initialized ({_resolutionWidth}x{_resolutionHeight} @ {_targetRefreshRateHz} Hz, flip={_horizontalMirrorFlip}).");
        }

        private void Awake()
        {
            if (_qualityConfig == null)
            {
                _qualityConfig = CockpitQualityConfig.CreateRuntimeDefaults();
            }
            EnsureConfigured();
        }

        private void LateUpdate()
        {
            if (_mirrorCamera == null || _assignedRenderTexture == null || _targetRefreshRateHz <= 0)
            {
                return;
            }

            float interval = 1f / _targetRefreshRateHz;
            _renderAccumulatorSeconds += Time.unscaledDeltaTime;
            if (_renderAccumulatorSeconds >= interval)
            {
                _renderAccumulatorSeconds -= interval;
                if (_renderAccumulatorSeconds > interval)
                {
                    _renderAccumulatorSeconds = 0f;
                }
                _mirrorCamera.Render();
            }
        }

        private void OnDestroy()
        {
            ReleaseOwnedRenderTexture();
        }

        /// <summary>
        /// Applies Low/Medium/High Android mobile mirror resolution and update cadence.
        /// </summary>
        public void ApplyQualityTier(CockpitQualityTier tier)
        {
            _activeTier = tier;
            if (_qualityConfig == null)
            {
                _qualityConfig = CockpitQualityConfig.CreateRuntimeDefaults();
            }

            CockpitTierProfile profile = _qualityConfig.GetProfile(tier);
            ConfigureMirror(profile.MirrorWidth, profile.MirrorHeight, profile.MirrorRefreshRateHz, profile.MirrorFarClipMeters);
        }

        /// <summary>
        /// Configures mirror RenderTexture dimensions, refresh cadence, and far-clip distance.
        /// </summary>
        public void ConfigureMirror(int width, int height, int refreshRateHz, float farClipPlane)
        {
            _resolutionWidth = Mathf.Clamp(width, 128, 1024);
            _resolutionHeight = Mathf.Clamp(height, 64, 512);
            _targetRefreshRateHz = Mathf.Clamp(refreshRateHz, 5, 60);
            _mirrorFarClip = Mathf.Clamp(farClipPlane, 60f, 500f);

            EnsureConfigured();
        }

        /// <summary>
        /// Triggers an immediate single-frame mirror capture (useful on scene start or Editor verification).
        /// </summary>
        public void RenderImmediate()
        {
            EnsureConfigured();
            if (_mirrorCamera != null && _assignedRenderTexture != null)
            {
                _mirrorCamera.Render();
            }
        }

        /// <summary>
        /// Validates that a live Camera and RenderTexture are properly assigned to the mirror glass.
        /// </summary>
        public bool ValidateMirrorSetup()
        {
            return _mirrorCamera != null
                && _mirrorGlassRenderer != null
                && _assignedRenderTexture != null
                && _mirrorCamera.targetTexture == _assignedRenderTexture
                && _assignedRenderTexture.width >= 128
                && _assignedRenderTexture.height >= 64;
        }

        private void EnsureConfigured()
        {
            if (_mirrorCamera == null)
            {
                return;
            }

            bool needsNewTexture = _assignedRenderTexture == null
                || (_ownsRuntimeRenderTexture && (_assignedRenderTexture.width != _resolutionWidth || _assignedRenderTexture.height != _resolutionHeight));

            if (needsNewTexture)
            {
                ReleaseOwnedRenderTexture();
                var rt = new RenderTexture(_resolutionWidth, _resolutionHeight, 16, RenderTextureFormat.Default)
                {
                    name = $"RT_DXR_RightMirror_{_resolutionWidth}x{_resolutionHeight}",
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp,
                    antiAliasing = 1,
                    useMipMap = false,
                    autoGenerateMips = false
                };
                rt.Create();
                _assignedRenderTexture = rt;
                _ownsRuntimeRenderTexture = true;
            }

            // Disable automatic every-frame Unity rendering so LateUpdate controls mobile refresh rate cleanly.
            _mirrorCamera.enabled = false;
            _mirrorCamera.targetTexture = _assignedRenderTexture;
            _mirrorCamera.fieldOfView = _mirrorFieldOfView;
            _mirrorCamera.nearClipPlane = _mirrorNearClip;
            _mirrorCamera.farClipPlane = _mirrorFarClip;
            _mirrorCamera.allowHDR = false;
            _mirrorCamera.allowMSAA = false;
            _mirrorCamera.useOcclusionCulling = true;
            _mirrorCamera.depth = -2f;

            BindTextureToGlassRenderer();
        }

        private void BindTextureToGlassRenderer()
        {
            if (_mirrorGlassRenderer == null || _assignedRenderTexture == null)
            {
                return;
            }

            // Horizontal UV flip via texture scale/offset keeps standard winding & SRP Batcher intact on mobile Vulkan.
            Vector4 st = _horizontalMirrorFlip
                ? new Vector4(-1f, 1f, 1f, 0f)
                : new Vector4(1f, 1f, 0f, 0f);

            Material mat = _mirrorGlassRenderer.sharedMaterial;
            if (mat != null)
            {
                if (mat.HasProperty(BaseMapId))
                {
                    mat.SetTexture(BaseMapId, _assignedRenderTexture);
                    mat.SetVector(BaseMapStId, st);
                }
                if (mat.HasProperty(MainTexId))
                {
                    mat.SetTexture(MainTexId, _assignedRenderTexture);
                    mat.SetVector(MainTexStId, st);
                }
            }

            if (_propertyBlock == null)
            {
                _propertyBlock = new MaterialPropertyBlock();
            }
            _mirrorGlassRenderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetTexture(BaseMapId, _assignedRenderTexture);
            _propertyBlock.SetTexture(MainTexId, _assignedRenderTexture);
            _propertyBlock.SetVector(BaseMapStId, st);
            _propertyBlock.SetVector(MainTexStId, st);
            _mirrorGlassRenderer.SetPropertyBlock(_propertyBlock);
        }

        private void ReleaseOwnedRenderTexture()
        {
            if (_ownsRuntimeRenderTexture && _assignedRenderTexture != null)
            {
                if (_mirrorCamera != null && _mirrorCamera.targetTexture == _assignedRenderTexture)
                {
                    _mirrorCamera.targetTexture = null;
                }
                _assignedRenderTexture.Release();
                if (Application.isPlaying)
                {
                    Destroy(_assignedRenderTexture);
                }
                else
                {
                    DestroyImmediate(_assignedRenderTexture);
                }
                _assignedRenderTexture = null;
                _ownsRuntimeRenderTexture = false;
            }
        }
    }
}
