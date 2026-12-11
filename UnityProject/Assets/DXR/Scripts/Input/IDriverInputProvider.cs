// DXR Cockpit Simulator — Phase 0 Mobile Driver Input Architectural Contracts

using DXR.Core;

namespace DXR.Input
{
    public readonly struct DriverInputFrame
    {
        public readonly float Steering;
        public readonly float Throttle;
        public readonly float Brake;
        public readonly float Clutch;
        public readonly ManualGearPosition? RequestedGear;
        public readonly bool HandbrakeHeld;

        public DriverInputFrame(
            float steering,
            float throttle,
            float brake,
            float clutch,
            ManualGearPosition? requestedGear,
            bool handbrakeHeld)
        {
            Steering = steering;
            Throttle = throttle;
            Brake = brake;
            Clutch = clutch;
            RequestedGear = requestedGear;
            HandbrakeHeld = handbrakeHeld;
        }
    }

    public interface IDriverInputProvider
    {
        DriverInputFrame SampleInput();
        void SetSteeringSensitivity(float sensitivity);
    }
}
