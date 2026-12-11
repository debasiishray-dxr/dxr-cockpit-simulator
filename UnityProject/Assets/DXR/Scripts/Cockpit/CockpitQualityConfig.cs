// DXR Cockpit Simulator — Phase 1 Android ARM64 Quality Tier Configuration
// Controls mirror resolution, refresh rate, shadow/clip budgets, and material polish per tier.

using System;
using UnityEngine;
using DXR.Core;

namespace DXR.Cockpit
{
    [Serializable]
    public struct CockpitTierProfile
    {
        public CockpitQualityTier Tier;
        public int TargetFrameRate;
        public int MirrorWidth;
        public int MirrorHeight;
        public int MirrorRefreshRateHz;
        public float MirrorFarClipMeters;
        public float DriverCameraFarClipMeters;
        public float LodBias;
        public bool EnablePianoBlackClearCoat;
        public int MaxRecommendedCockpitTriangles;
    }

    /// <summary>
    /// Configurable mobile quality profiles matching DXR_Android_URP_Profile.json.
    /// </summary>
    [CreateAssetMenu(fileName = "DXR_CockpitQualityConfig", menuName = "DXR/Cockpit/Quality Config")]
    public sealed class CockpitQualityConfig : ScriptableObject
    {
        [SerializeField] private CockpitTierProfile _lowProfile = new CockpitTierProfile
        {
            Tier = CockpitQualityTier.Low,
            TargetFrameRate = 30,
            MirrorWidth = 256,
            MirrorHeight = 128,
            MirrorRefreshRateHz = 15,
            MirrorFarClipMeters = 140f,
            DriverCameraFarClipMeters = 450f,
            LodBias = 0.75f,
            EnablePianoBlackClearCoat = false,
            MaxRecommendedCockpitTriangles = 35000
        };

        [SerializeField] private CockpitTierProfile _mediumProfile = new CockpitTierProfile
        {
            Tier = CockpitQualityTier.Medium,
            TargetFrameRate = 60,
            MirrorWidth = 384,
            MirrorHeight = 192,
            MirrorRefreshRateHz = 30,
            MirrorFarClipMeters = 220f,
            DriverCameraFarClipMeters = 750f,
            LodBias = 1.0f,
            EnablePianoBlackClearCoat = false,
            MaxRecommendedCockpitTriangles = 45000
        };

        [SerializeField] private CockpitTierProfile _highProfile = new CockpitTierProfile
        {
            Tier = CockpitQualityTier.High,
            TargetFrameRate = 60,
            MirrorWidth = 512,
            MirrorHeight = 256,
            MirrorRefreshRateHz = 60,
            MirrorFarClipMeters = 320f,
            DriverCameraFarClipMeters = 1000f,
            LodBias = 1.25f,
            EnablePianoBlackClearCoat = true,
            MaxRecommendedCockpitTriangles = 60000
        };

        /// <summary>
        /// Returns the configured profile for the specified Android quality tier.
        /// </summary>
        public CockpitTierProfile GetProfile(CockpitQualityTier tier)
        {
            switch (tier)
            {
                case CockpitQualityTier.Low:
                    return _lowProfile;
                case CockpitQualityTier.High:
                    return _highProfile;
                case CockpitQualityTier.Medium:
                default:
                    return _mediumProfile;
            }
        }

        /// <summary>
        /// Creates a runtime default instance when no ScriptableObject asset is assigned.
        /// </summary>
        public static CockpitQualityConfig CreateRuntimeDefaults()
        {
            return CreateInstance<CockpitQualityConfig>();
        }
    }
}
