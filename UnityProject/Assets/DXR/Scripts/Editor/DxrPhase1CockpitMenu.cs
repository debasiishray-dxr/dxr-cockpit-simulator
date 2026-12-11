// DXR Cockpit Simulator — Phase 1 Unity Editor Automation Workflow
// Deterministically generates PBR materials, RenderTexture, 3D RHD Cockpit, Highway Track,
// saves the Unity Scene via UnityEditor APIs (zero fabricated GUIDs), and configures Android ARM64.

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using DXR.Core;

namespace DXR.Cockpit.Editor
{
    /// <summary>
    /// Unity Editor menu automation for Phase 1 cockpit generation, validation, and Android ARM64 configuration.
    /// </summary>
    public static class DxrPhase1CockpitMenu
    {
        public const string SceneOutputPath = "Assets/DXR/Scenes/DXR_Phase1_CockpitVerification.unity";
        public const string MaterialsFolder = "Assets/DXR/Art/Materials";
        public const string TexturesFolder = "Assets/DXR/Art/Textures";
        public const string SettingsFolder = "Assets/DXR/Settings";
        public const string MaterialCatalogAssetPath = SettingsFolder + "/DXR_CockpitMaterialCatalog.asset";
        public const string QualityConfigAssetPath = SettingsFolder + "/DXR_CockpitQualityConfig.asset";
        public const string MirrorRenderTexturePath = TexturesFolder + "/RT_DXR_RightSideMirror.renderTexture";

        /// <summary>
        /// End-to-end deterministic Phase 1 scene generator:
        /// 1. Generates/loads MaterialCatalog, QualityConfig, PBR Material assets, and Mirror RenderTexture.
        /// 2. Builds original 3D RHD cockpit, driver camera, real-time mirror, and basic highway verification track.
        /// 3. Saves Assets/DXR/Scenes/DXR_Phase1_CockpitVerification.unity natively via Unity Editor.
        /// </summary>
        [MenuItem("DXR/Phase 1/Generate RHD Cockpit Verification Scene", priority = 10)]
        public static void GeneratePhase1CockpitScene()
        {
            EnsureFolderPath("Assets/DXR/Art/Materials");
            EnsureFolderPath("Assets/DXR/Art/Textures");
            EnsureFolderPath("Assets/DXR/Scenes");
            EnsureFolderPath("Assets/DXR/Settings");

            CockpitMaterialCatalog catalog = LoadOrCreateAsset<CockpitMaterialCatalog>(MaterialCatalogAssetPath);
            catalog.EnsureDefaultSpecs();
            EditorUtility.SetDirty(catalog);

            CockpitQualityConfig qualityConfig = LoadOrCreateAsset<CockpitQualityConfig>(QualityConfigAssetPath);
            EditorUtility.SetDirty(qualityConfig);

            Dictionary<CockpitMaterialKind, Material> persistedMaterials = EnsurePersistedMaterials(catalog);
            RenderTexture mirrorRt = EnsureMirrorRenderTextureAsset(qualityConfig.GetProfile(CockpitQualityTier.Medium));

            // Create clean Unity scene and populate deterministically
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CockpitBuildResult result = CockpitHierarchyBuilder.BuildCompletePhase1Setup(
                materialCatalog: catalog,
                qualityConfig: qualityConfig,
                materialResolver: kind => persistedMaterials[kind],
                externalMirrorRenderTexture: mirrorRt,
                initialTier: CockpitQualityTier.Medium);

            CockpitValidationReport report = result.CockpitRig.ValidateIntegrity();

            bool saved = EditorSceneManager.SaveScene(scene, SceneOutputPath);
            if (saved)
            {
                EnsureSceneInBuildSettings(SceneOutputPath);
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (saved && report.IsValid)
            {
                DxrLogger.Info(DxrLogCategory.Cockpit,
                    $"Phase 1 scene saved to '{SceneOutputPath}' and registered in Build Settings. {report.Summary}");
            }
            else
            {
                DxrLogger.Error(DxrLogCategory.Cockpit,
                    $"Phase 1 scene generation finished with issues (saved={saved}). {report.Summary}");
            }
        }

        private static void EnsureSceneInBuildSettings(string scenePath)
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            for (int i = 0; i < scenes.Count; i++)
            {
                if (string.Equals(scenes[i].path, scenePath, StringComparison.OrdinalIgnoreCase))
                {
                    scenes[i].enabled = true;
                    EditorBuildSettings.scenes = scenes.ToArray();
                    return;
                }
            }

            scenes.Insert(0, new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        /// <summary>
        /// Audits the currently open Unity scene for Phase 1 hierarchy, material, camera, and mirror compliance.
        /// </summary>
        [MenuItem("DXR/Phase 1/Validate Active Cockpit Scene", priority = 20)]
        public static void ValidateActiveCockpitScene()
        {
            CockpitRig rig = UnityEngine.Object.FindFirstObjectByType<CockpitRig>();
            if (rig == null)
            {
                DxrLogger.Error(DxrLogCategory.Cockpit,
                    "No CockpitRig found in active scene. Run 'DXR/Phase 1/Generate RHD Cockpit Verification Scene' first.");
                return;
            }

            CockpitValidationReport report = rig.ValidateIntegrity();
            if (report.IsValid)
            {
                DxrLogger.Info(DxrLogCategory.Cockpit, report.Summary);
            }
            else
            {
                DxrLogger.Error(DxrLogCategory.Cockpit, report.Summary);
            }
        }

        /// <summary>
        /// Applies verified DXR Android ARM64 + IL2CPP + Vulkan/GLES3 + Linear Color Space PlayerSettings.
        /// </summary>
        [MenuItem("DXR/Phase 1/Configure Android ARM64 + URP Settings", priority = 30)]
        public static void ConfigureAndroidArm64Settings()
        {
            NamedBuildTarget androidTarget = NamedBuildTarget.Android;

            PlayerSettings.companyName = "DXR Studios";
            PlayerSettings.productName = "DXR Cockpit Simulator";
            PlayerSettings.SetApplicationIdentifier(androidTarget, "com.dxrstudios.cockpitsimulator");

            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SetScriptingBackend(androidTarget, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            // Vulkan primary + OpenGL ES 3.2 fallback (avoid deprecated GLES 2/3.0 defaults)
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[]
            {
                GraphicsDeviceType.Vulkan,
                GraphicsDeviceType.OpenGLES3
            });

            // Landscape cockpit orientation only
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

            // Minimum API 29 (Android 10) and highest installed target SDK (API 35/36)
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

            // Serialize assets cleanly for Git
            EditorSettings.serializationMode = SerializationMode.ForceText;

            AssetDatabase.SaveAssets();
            DxrLogger.Info(DxrLogCategory.Core,
                "Configured Android ARM64 PlayerSettings (IL2CPP, Vulkan + GLES3, Linear, Landscape, Min API 29, Auto Target SDK).");
        }

        /// <summary>
        /// Validates that current Unity PlayerSettings match Phase 1 Android ARM64 requirements.
        /// </summary>
        public static bool ValidateAndroidPlayerSettings(out string diagnostics)
        {
            NamedBuildTarget androidTarget = NamedBuildTarget.Android;
            bool isIl2Cpp = PlayerSettings.GetScriptingBackend(androidTarget) == ScriptingImplementation.IL2CPP;
            bool isArm64 = (PlayerSettings.Android.targetArchitectures & AndroidArchitecture.ARM64) != 0;
            bool isLinear = PlayerSettings.colorSpace == ColorSpace.Linear;
            bool isLandscape = PlayerSettings.allowedAutorotateToLandscapeLeft || PlayerSettings.allowedAutorotateToLandscapeRight;
            bool minApiValid = PlayerSettings.Android.minSdkVersion >= AndroidSdkVersions.AndroidApiLevel29;

            diagnostics = $"IL2CPP={isIl2Cpp}, ARM64={isArm64}, Linear={isLinear}, Landscape={isLandscape}, MinApi29+={minApiValid}";
            return isIl2Cpp && isArm64 && isLinear && isLandscape && minApiValid;
        }

        private static Dictionary<CockpitMaterialKind, Material> EnsurePersistedMaterials(CockpitMaterialCatalog catalog)
        {
            var result = new Dictionary<CockpitMaterialKind, Material>();
            foreach (CockpitMaterialKind kind in Enum.GetValues(typeof(CockpitMaterialKind)))
            {
                CockpitMaterialSpec spec = catalog.GetSpec(kind);
                string assetPath = $"{MaterialsFolder}/{spec.MaterialName}.mat";
                Material existing = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
                if (existing != null)
                {
                    result[kind] = existing;
                    continue;
                }

                Material mat = CockpitMaterialCatalog.BuildMaterialFromSpec(spec, enableClearCoat: false);
                AssetDatabase.CreateAsset(mat, assetPath);
                result[kind] = mat;
            }

            return result;
        }

        private static RenderTexture EnsureMirrorRenderTextureAsset(CockpitTierProfile profile)
        {
            RenderTexture existing = AssetDatabase.LoadAssetAtPath<RenderTexture>(MirrorRenderTexturePath);
            if (existing != null)
            {
                return existing;
            }

            var rt = new RenderTexture(profile.MirrorWidth, profile.MirrorHeight, 16, RenderTextureFormat.Default)
            {
                name = "RT_DXR_RightSideMirror",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                antiAliasing = 1,
                useMipMap = false,
                autoGenerateMips = false
            };
            AssetDatabase.CreateAsset(rt, MirrorRenderTexturePath);
            return rt;
        }

        private static T LoadOrCreateAsset<T>(string assetPath) where T : ScriptableObject
        {
            T existing = AssetDatabase.LoadAssetAtPath<T>(assetPath);
            if (existing != null)
            {
                return existing;
            }

            T instance = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(instance, assetPath);
            return instance;
        }

        private static void EnsureFolderPath(string fullPath)
        {
            string[] segments = fullPath.Split('/');
            string current = segments[0];
            for (int i = 1; i < segments.Length; i++)
            {
                string next = current + "/" + segments[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, segments[i]);
                }
                current = next;
            }
        }
    }
}
