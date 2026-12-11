// DXR Cockpit Simulator — Phase 0 Spatial Vehicle Audio Architectural Contracts

using DXR.Core;

namespace DXR.Audio
{
    public interface IVehicleAudioSystem
    {
        void UpdateFromTelemetry(in VehicleTelemetrySnapshot telemetry, float rainIntensity);
        void TriggerGearShiftFeedback(bool isSynchroGrind);
        void TriggerStarterCrank(bool active);
        void SetMasterVolume(float normalizedVolume);
    }
}
