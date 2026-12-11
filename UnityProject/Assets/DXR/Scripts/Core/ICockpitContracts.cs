// DXR Cockpit Simulator — Phase 1 Cockpit, Camera & Mirror Core Contracts
// Preserves zero circular dependencies across DXR.* assemblies.

using UnityEngine;

namespace DXR.Core
{
    /// <summary>
    /// Mobile Android ARM64 quality tiers aligned with DXR_Android_URP_Profile.json.
    /// </summary>
    public enum CockpitQualityTier
    {
        Low = 0,
        Medium = 1,
        High = 2
    }

    /// <summary>
    /// Standardized PBR material slots used across the original DXR 3D RHD cockpit and test highway.
    /// </summary>
    public enum CockpitMaterialKind
    {
        MatteObsidianLeather,
        PerforatedCognacLeather,
        BrushedDarkGunmetal,
        SatinMachinedSilver,
        GlossyPianoBlack,
        AntiGlareOledGlass,
        WindshieldGlass,
        RightMirrorSurface,
        ExteriorBodyTrim,
        RoadAsphalt,
        RoadMarking,
        HighwayGuardrail,
        ExteriorTerrain
    }

    /// <summary>
    /// Immutable camera pose configuration for the RHD driver eye point.
    /// </summary>
    public readonly struct DriverCameraPose
    {
        public readonly Vector3 LocalPosition;
        public readonly Vector3 LocalEulerAngles;
        public readonly float FieldOfView;

        public DriverCameraPose(Vector3 localPosition, Vector3 localEulerAngles, float fieldOfView)
        {
            LocalPosition = localPosition;
            LocalEulerAngles = localEulerAngles;
            FieldOfView = fieldOfView;
        }
    }

    /// <summary>
    /// Contract for the first-person right-hand-drive cockpit camera rig.
    /// Prepared for future head movement and G-force offsets without coupling to vehicle physics.
    /// </summary>
    public interface IDriverCameraRig
    {
        Camera DriverCamera { get; }
        DriverCameraPose CurrentPose { get; }
        float FieldOfView { get; }

        void SetFieldOfView(float verticalFovDegrees);
        void SetSeatAdjustment(Vector3 localPositionOffset, Vector3 localRotationOffsetDegrees);
        void ResetSeatAdjustment();
        void SetDynamicOffset(Vector3 additiveLocalPosition, Vector3 additiveLocalEulerDegrees);
        bool ValidateNoClipping();
    }

    /// <summary>
    /// Contract for genuine Camera + RenderTexture real-time wing mirrors.
    /// </summary>
    public interface IMirrorRenderer
    {
        Camera MirrorCamera { get; }
        RenderTexture TargetRenderTexture { get; }
        int ResolutionWidth { get; }
        int ResolutionHeight { get; }
        int TargetRefreshRateHz { get; }
        bool IsHorizontalFlipEnabled { get; }

        void ApplyQualityTier(CockpitQualityTier tier);
        void ConfigureMirror(int width, int height, int refreshRateHz, float farClipPlane);
        void RenderImmediate();
    }

    /// <summary>
    /// Visual-only steering wheel pivot contract ready for Phase 2 steering angle binding.
    /// </summary>
    public interface ISteeringWheelVisual
    {
        Transform SteeringPivot { get; }
        float MaxLockDegreesPerSide { get; }
        float CurrentVisualAngleDegrees { get; }
        void SetVisualAngleDegrees(float wheelAngleDegrees);
    }

    /// <summary>
    /// Visual-only H-pattern gear lever contract ready for Phase 2 manual gearbox binding.
    /// </summary>
    public interface IManualShifterVisual
    {
        Transform LeverPivot { get; }
        ManualGearPosition DisplayedGearSlot { get; }
        void SetDisplayedGearSlot(ManualGearPosition gearSlot);
    }
}
