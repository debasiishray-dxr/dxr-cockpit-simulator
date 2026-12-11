// DXR Cockpit Simulator — Phase 0 Vehicle Subsystem Architectural Contracts
// Strictly interfaces only. Physics, gearbox, and cluster implementations begin in Phases 1-3.

using System;
using DXR.Core;

namespace DXR.Vehicle
{
    public enum ShiftAttemptResult
    {
        Accepted,
        RejectedClutchNotDepressed,
        RejectedInvalidTransition,
        RejectedReverseSpeedTooHigh
    }

    public interface IVehicleController
    {
        VehicleTelemetrySnapshot LatestTelemetry { get; }
        event Action<VehicleTelemetrySnapshot> OnTelemetryUpdated;
        void RequestIgnitionToggle();
    }

    public interface IVehiclePhysics
    {
        float ForwardSpeedMetersPerSecond { get; }
        float LongitudinalAcceleration { get; }
        float LateralAcceleration { get; }
        void StepPhysics(float fixedDeltaTime);
    }

    public interface IEngineSimulation
    {
        IgnitionState State { get; }
        float CurrentRpm { get; }
        float CoolantTempCelsius { get; }
        float OilPressureBar { get; }
        float FuelLevelNormalized { get; }
        float ComputeOutputTorqueNm(float throttle, float loadTorqueNm, float fixedDeltaTime);
    }

    public interface IClutchSystem
    {
        float PedalDepression { get; }
        float EngagementFactor { get; }
        bool IsDisengagedForShift { get; }
        void SetPedalInput(float normalizedPedal);
    }

    public interface IManualGearbox
    {
        ManualGearPosition ActiveGear { get; }
        float ActiveGearRatio { get; }
        event Action<ManualGearPosition> OnGearChanged;
        ShiftAttemptResult TryShiftTo(ManualGearPosition targetGear, float clutchDepression, float vehicleSpeedKmh);
    }

    public interface ITransmissionSystem
    {
        IManualGearbox Gearbox { get; }
        IClutchSystem Clutch { get; }
        float ComputeWheelDriveTorqueNm(float engineTorqueNm, float wheelRpm);
        float ComputeEngineBrakingTorqueNm(float wheelRpm);
    }

    public interface ISteeringSystem
    {
        float SteeringWheelAngleDegrees { get; }
        float FrontLeftWheelAngleDegrees { get; }
        float FrontRightWheelAngleDegrees { get; }
        void ApplySteeringInput(float normalizedSteer, float speedKmh, float fixedDeltaTime);
    }

    public interface IBrakeSystem
    {
        bool IsAbsEngaged { get; }
        bool IsHandbrakeEngaged { get; }
        float ComputeBrakingTorqueNm(float brakePedalInput, float wheelSlipRatio);
    }

    public interface IWheelSystem
    {
        float AverageDrivenWheelRpm { get; }
        float SurfaceFrictionMultiplier { get; set; }
        void StepSuspensionAndTires(float fixedDeltaTime);
    }

    public interface IDashboardController
    {
        void ApplyTelemetry(in VehicleTelemetrySnapshot telemetry);
        void SetWiperSpeedLevel(int level);
    }

    public interface IInstrumentCluster
    {
        void BindTelemetry(in VehicleTelemetrySnapshot telemetry);
    }

    public interface ILightingController
    {
        HeadlightMode CurrentHeadlightMode { get; }
        AmbientLightPreset CurrentAmbientPreset { get; }
        void SetHeadlightMode(HeadlightMode mode);
        void SetCabinAmbientPreset(AmbientLightPreset preset, float intensityNormalized);
    }
}
