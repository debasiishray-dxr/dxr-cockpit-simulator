// DXR Cockpit Simulator — Phase 1 URP 17 PBR Material Catalog & Procedural Surface Generator
// Physically sensible metallic, smoothness, and low-emission targets calibrated for Android URP.

using System;
using System.Collections.Generic;
using UnityEngine;
using DXR.Core;

namespace DXR.Cockpit
{
    [Serializable]
    public struct CockpitMaterialSpec
    {
        public CockpitMaterialKind Kind;
        public string MaterialName;
        public Color BaseColor;
        [Range(0f, 1f)] public float Metallic;
        [Range(0f, 1f)] public float Smoothness;
        public bool IsTransparent;
        public bool EnableEmission;
        public Color EmissionColor;
        public bool SupportClearCoatOnHighTier;
        public bool UseUnlitShader;
    }

    /// <summary>
    /// Configurable catalog of original URP-compatible PBR materials for the DXR 3D RHD cockpit.
    /// Avoids unrealistic fake glow by clamping emission to physically restrained OLED display levels.
    /// </summary>
    [CreateAssetMenu(fileName = "DXR_CockpitMaterialCatalog", menuName = "DXR/Cockpit/Material Catalog")]
    public sealed class CockpitMaterialCatalog : ScriptableObject
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int MetallicId = Shader.PropertyToID("_Metallic");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");
        private static readonly int GlossinessId = Shader.PropertyToID("_Glossiness");
        private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");
        private static readonly int MainTexId = Shader.PropertyToID("_MainTex");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static readonly int SurfaceId = Shader.PropertyToID("_Surface");
        private static readonly int BlendId = Shader.PropertyToID("_Blend");
        private static readonly int SrcBlendId = Shader.PropertyToID("_SrcBlend");
        private static readonly int DstBlendId = Shader.PropertyToID("_DstBlend");
        private static readonly int ZWriteId = Shader.PropertyToID("_ZWrite");
        private static readonly int ClearCoatMaskId = Shader.PropertyToID("_ClearCoatMask");
        private static readonly int ClearCoatSmoothnessId = Shader.PropertyToID("_ClearCoatSmoothness");

        [SerializeField] private List<CockpitMaterialSpec> _specs = new List<CockpitMaterialSpec>();

        private readonly Dictionary<CockpitMaterialKind, Material> _runtimeMaterials =
            new Dictionary<CockpitMaterialKind, Material>();

        public IReadOnlyList<CockpitMaterialSpec> Specs
        {
            get
            {
                EnsureDefaultSpecs();
                return _specs;
            }
        }

        /// <summary>
        /// Populates physically grounded default URP PBR specifications if the list is empty.
        /// </summary>
        public void EnsureDefaultSpecs()
        {
            if (_specs != null && _specs.Count > 0)
            {
                return;
            }

            _specs = new List<CockpitMaterialSpec>
            {
                new CockpitMaterialSpec
                {
                    Kind = CockpitMaterialKind.MatteObsidianLeather,
                    MaterialName = "M_DXR_MatteObsidianLeather",
                    BaseColor = new Color(0.102f, 0.114f, 0.133f, 1f), // #1A1D22
                    Metallic = 0.00f,
                    Smoothness = 0.32f
                },
                new CockpitMaterialSpec
                {
                    Kind = CockpitMaterialKind.PerforatedCognacLeather,
                    MaterialName = "M_DXR_PerforatedCognacLeather",
                    BaseColor = new Color(0.612f, 0.357f, 0.200f, 1f), // #9C5B33
                    Metallic = 0.00f,
                    Smoothness = 0.38f
                },
                new CockpitMaterialSpec
                {
                    Kind = CockpitMaterialKind.BrushedDarkGunmetal,
                    MaterialName = "M_DXR_BrushedDarkGunmetal",
                    BaseColor = new Color(0.243f, 0.267f, 0.302f, 1f), // #3E444D
                    Metallic = 0.85f,
                    Smoothness = 0.60f
                },
                new CockpitMaterialSpec
                {
                    Kind = CockpitMaterialKind.SatinMachinedSilver,
                    MaterialName = "M_DXR_SatinMachinedSilver",
                    BaseColor = new Color(0.784f, 0.808f, 0.839f, 1f), // #C8CED6
                    Metallic = 0.92f,
                    Smoothness = 0.76f
                },
                new CockpitMaterialSpec
                {
                    Kind = CockpitMaterialKind.GlossyPianoBlack,
                    MaterialName = "M_DXR_GlossyPianoBlack",
                    BaseColor = new Color(0.039f, 0.047f, 0.063f, 1f), // #0A0C10
                    Metallic = 0.05f,
                    Smoothness = 0.92f,
                    SupportClearCoatOnHighTier = true
                },
                new CockpitMaterialSpec
                {
                    Kind = CockpitMaterialKind.AntiGlareOledGlass,
                    MaterialName = "M_DXR_AntiGlareOledGlass",
                    BaseColor = new Color(0.024f, 0.031f, 0.047f, 1f), // #06080C
                    Metallic = 0.00f,
                    Smoothness = 0.88f,
                    EnableEmission = true,
                    // Restrained OLED backlight glow — avoids unrealistic fake lighting.
                    EmissionColor = new Color(0.018f, 0.042f, 0.068f, 1f)
                },
                new CockpitMaterialSpec
                {
                    Kind = CockpitMaterialKind.WindshieldGlass,
                    MaterialName = "M_DXR_WindshieldGlass",
                    BaseColor = new Color(0.78f, 0.86f, 0.92f, 0.11f),
                    Metallic = 0.00f,
                    Smoothness = 0.95f,
                    IsTransparent = true
                },
                new CockpitMaterialSpec
                {
                    Kind = CockpitMaterialKind.RightMirrorSurface,
                    MaterialName = "M_DXR_RightMirrorSurface",
                    BaseColor = Color.white,
                    Metallic = 0.00f,
                    Smoothness = 0.95f,
                    UseUnlitShader = true
                },
                new CockpitMaterialSpec
                {
                    Kind = CockpitMaterialKind.ExteriorBodyTrim,
                    MaterialName = "M_DXR_ExteriorBodyTrim",
                    BaseColor = new Color(0.145f, 0.172f, 0.212f, 1f),
                    Metallic = 0.75f,
                    Smoothness = 0.82f
                },
                new CockpitMaterialSpec
                {
                    Kind = CockpitMaterialKind.RoadAsphalt,
                    MaterialName = "M_DXR_HighwayAsphalt",
                    BaseColor = new Color(0.165f, 0.172f, 0.185f, 1f),
                    Metallic = 0.00f,
                    Smoothness = 0.26f
                },
                new CockpitMaterialSpec
                {
                    Kind = CockpitMaterialKind.RoadMarking,
                    MaterialName = "M_DXR_RoadMarking",
                    BaseColor = new Color(0.88f, 0.88f, 0.85f, 1f),
                    Metallic = 0.00f,
                    Smoothness = 0.22f
                },
                new CockpitMaterialSpec
                {
                    Kind = CockpitMaterialKind.HighwayGuardrail,
                    MaterialName = "M_DXR_HighwayGuardrail",
                    BaseColor = new Color(0.56f, 0.59f, 0.62f, 1f),
                    Metallic = 0.82f,
                    Smoothness = 0.52f
                },
                new CockpitMaterialSpec
                {
                    Kind = CockpitMaterialKind.ExteriorTerrain,
                    MaterialName = "M_DXR_ExteriorLandscape",
                    BaseColor = new Color(0.22f, 0.30f, 0.20f, 1f),
                    Metallic = 0.00f,
                    Smoothness = 0.12f
                }
            };
        }

        /// <summary>
        /// Retrieves the material specification for a given cockpit material category.
        /// </summary>
        public CockpitMaterialSpec GetSpec(CockpitMaterialKind kind)
        {
            EnsureDefaultSpecs();
            for (int i = 0; i < _specs.Count; i++)
            {
                if (_specs[i].Kind == kind)
                {
                    return _specs[i];
                }
            }

            DxrLogger.Warning(DxrLogCategory.Cockpit, $"Material spec missing for {kind}; falling back to MatteObsidianLeather.");
            return _specs[0];
        }

        /// <summary>
        /// Creates or returns a cached URP-compatible Material instance for the requested material slot.
        /// </summary>
        public Material GetOrCreateMaterial(CockpitMaterialKind kind, bool enableClearCoat = false)
        {
            if (_runtimeMaterials.TryGetValue(kind, out Material cached) && cached != null)
            {
                return cached;
            }

            Material mat = BuildMaterialFromSpec(GetSpec(kind), enableClearCoat);
            _runtimeMaterials[kind] = mat;
            return mat;
        }

        /// <summary>
        /// Builds a fresh Unity URP Material from a spec (used by both runtime and Editor asset persistence).
        /// </summary>
        public static Material BuildMaterialFromSpec(in CockpitMaterialSpec spec, bool enableClearCoat = false)
        {
            Shader shader = ResolveUrpShader(spec.UseUnlitShader);
            var material = new Material(shader)
            {
                name = spec.MaterialName,
                enableInstancing = true
            };

            if (material.HasProperty(BaseColorId)) material.SetColor(BaseColorId, spec.BaseColor);
            if (material.HasProperty(ColorId)) material.SetColor(ColorId, spec.BaseColor);
            if (material.HasProperty(MetallicId)) material.SetFloat(MetallicId, Mathf.Clamp01(spec.Metallic));
            if (material.HasProperty(SmoothnessId)) material.SetFloat(SmoothnessId, Mathf.Clamp01(spec.Smoothness));
            if (material.HasProperty(GlossinessId)) material.SetFloat(GlossinessId, Mathf.Clamp01(spec.Smoothness));

            if (spec.Kind == CockpitMaterialKind.PerforatedCognacLeather)
            {
                Texture2D perfTex = GeneratePerforatedLeatherTexture(spec.BaseColor);
                AssignAlbedoTexture(material, perfTex, new Vector2(10f, 10f));
            }
            else if (spec.Kind == CockpitMaterialKind.BrushedDarkGunmetal)
            {
                Texture2D brushedTex = GenerateBrushedMetalTexture(spec.BaseColor);
                AssignAlbedoTexture(material, brushedTex, new Vector2(4f, 4f));
            }
            else if (spec.Kind == CockpitMaterialKind.MatteObsidianLeather)
            {
                Texture2D grainTex = GenerateLeatherGrainTexture(spec.BaseColor);
                AssignAlbedoTexture(material, grainTex, new Vector2(8f, 8f));
            }

            if (spec.IsTransparent)
            {
                ConfigureTransparentUrpSurface(material);
            }

            if (spec.EnableEmission && material.HasProperty(EmissionColorId))
            {
                material.EnableKeyword("_EMISSION");
                // Clamp emission luminance so displays look clean without washing out cabin realism.
                Color safeEmission = new Color(
                    Mathf.Min(spec.EmissionColor.r, 0.25f),
                    Mathf.Min(spec.EmissionColor.g, 0.25f),
                    Mathf.Min(spec.EmissionColor.b, 0.25f),
                    1f);
                material.SetColor(EmissionColorId, safeEmission);
            }

            if (spec.SupportClearCoatOnHighTier && enableClearCoat && material.HasProperty(ClearCoatMaskId))
            {
                material.EnableKeyword("_CLEARCOAT");
                material.SetFloat(ClearCoatMaskId, 0.85f);
                if (material.HasProperty(ClearCoatSmoothnessId))
                {
                    material.SetFloat(ClearCoatSmoothnessId, 0.94f);
                }
            }

            return material;
        }

        /// <summary>
        /// Creates a runtime default material catalog when no ScriptableObject asset is supplied.
        /// </summary>
        public static CockpitMaterialCatalog CreateRuntimeDefaults()
        {
            var catalog = CreateInstance<CockpitMaterialCatalog>();
            catalog.EnsureDefaultSpecs();
            return catalog;
        }

        private static Shader ResolveUrpShader(bool unlit)
        {
            Shader shader = unlit
                ? Shader.Find("Universal Render Pipeline/Unlit")
                : Shader.Find("Universal Render Pipeline/Lit");

            if (shader != null)
            {
                return shader;
            }

            // Fallback when running headless EditMode unit tests outside a configured URP GraphicsSettings asset.
            shader = unlit ? Shader.Find("Unlit/Texture") : Shader.Find("Standard");
            return shader != null ? shader : Shader.Find("Hidden/InternalErrorShader");
        }

        private static void ConfigureTransparentUrpSurface(Material material)
        {
            if (material.HasProperty(SurfaceId)) material.SetFloat(SurfaceId, 1f);
            if (material.HasProperty(BlendId)) material.SetFloat(BlendId, 0f);
            if (material.HasProperty(SrcBlendId)) material.SetFloat(SrcBlendId, (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            if (material.HasProperty(DstBlendId)) material.SetFloat(DstBlendId, (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            if (material.HasProperty(ZWriteId)) material.SetFloat(ZWriteId, 0f);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }

        private static void AssignAlbedoTexture(Material material, Texture2D texture, Vector2 tiling)
        {
            if (material.HasProperty(BaseMapId))
            {
                material.SetTexture(BaseMapId, texture);
                material.SetTextureScale(BaseMapId, tiling);
            }
            if (material.HasProperty(MainTexId))
            {
                material.SetTexture(MainTexId, texture);
                material.SetTextureScale(MainTexId, tiling);
            }
        }

        private static Texture2D GeneratePerforatedLeatherTexture(Color baseColor)
        {
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGB24, true)
            {
                name = "T_DXR_PerforatedCognac_D",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear
            };

            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int cellX = (x + ((y / 8) % 2) * 4) % 8;
                    int cellY = y % 8;
                    float dx = cellX - 3.5f;
                    float dy = cellY - 3.5f;
                    bool isPore = (dx * dx + dy * dy) <= 1.6f;

                    float grain = (((x * 37 + y * 17) & 7) - 3.5f) * 0.008f;
                    float factor = isPore ? 0.56f : (1.0f + grain);
                    pixels[y * size + x] = new Color(
                        Mathf.Clamp01(baseColor.r * factor),
                        Mathf.Clamp01(baseColor.g * factor),
                        Mathf.Clamp01(baseColor.b * factor),
                        1f);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply(true, false);
            return tex;
        }

        private static Texture2D GenerateBrushedMetalTexture(Color baseColor)
        {
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGB24, true)
            {
                name = "T_DXR_BrushedGunmetal_D",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear
            };

            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                float rowStreak = (((y * 29 + 11) % 13) - 6f) * 0.014f;
                for (int x = 0; x < size; x++)
                {
                    float micro = (((x * 7 + y * 53) & 7) - 3.5f) * 0.004f;
                    float f = 1f + rowStreak + micro;
                    pixels[y * size + x] = new Color(
                        Mathf.Clamp01(baseColor.r * f),
                        Mathf.Clamp01(baseColor.g * f),
                        Mathf.Clamp01(baseColor.b * f),
                        1f);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply(true, false);
            return tex;
        }

        private static Texture2D GenerateLeatherGrainTexture(Color baseColor)
        {
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGB24, true)
            {
                name = "T_DXR_ObsidianLeather_D",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear
            };

            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float grain = (((x * 19 ^ y * 31) & 15) - 7.5f) * 0.007f;
                    float f = 1f + grain;
                    pixels[y * size + x] = new Color(
                        Mathf.Clamp01(baseColor.r * f),
                        Mathf.Clamp01(baseColor.g * f),
                        Mathf.Clamp01(baseColor.b * f),
                        1f);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply(true, false);
            return tex;
        }
    }
}
