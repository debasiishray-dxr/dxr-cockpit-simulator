// DXR Cockpit Simulator — Phase 0 Core Telemetry & Domain Enums
// All instrument cluster needles, lamps, and audio layers MUST bind strictly to these real snapshots.

namespace DXR.Core
{
    public enum ManualGearPosition
    {
        Reverse = -1,
        Neutral = 0,
        First = 1,
        Second = 2,
        Third = 3,
        Fourth = 4,
        Fifth = 5
    }

    public enum IgnitionState
    {
        Off,
        Accessory,
        Cranking,
        Running,
        Stalled
    }

    public enum HeadlightMode
    {
        Off,
        Parking,
        LowBeam,
        HighBeam,
        Auto
    }

    public enum AmbientLightPreset
    {
        Blue,
        Purple,
        Red,
        White,
        Cyan,
        WarmAmber
    }

    public enum TimeOfDayPhase
    {
        Sunrise,
        Daytime,
        Sunset,
        Nighttime
    }

    public enum WeatherCondition
    {
        Clear,
        Cloudy,
        Rain,
        Fog,
        WetRoad
    }

    public enum RoadBiomeType
    {
        Highway,
        CountryRoad,
        MountainRoad,
        CoastalRoad,
        UrbanRoad,
        RuralLandscape,
        Bridge,
        Tunnel
    }

    /// <summary>
    /// Zero-allocation immutable telemetry frame published by VehicleController each physics step.
    /// </summary>
    public readonly struct VehicleTelemetrySnapshot
    {
        public readonly IgnitionState IgnitionState;
        public readonly ManualGearPosition CurrentGear;
        public readonly float EngineRpm;
        public readonly float MaxRpm;
        public readonly float SpeedKmh;
        public readonly float ThrottleInput;
        public readonly float BrakeInput;
        public readonly float ClutchPedalPosition;
        public readonly float SteeringWheelAngleDegrees;
        public readonly float FuelNormalized;
        public readonly float CoolantTemperatureCelsius;
        public readonly float OilPressureBar;
        public readonly float TripKilometers;
        public readonly float OdometerKilometers;
        public readonly HeadlightMode HeadlightMode;
        public readonly bool HandbrakeEngaged;
        public readonly bool AbsActive;

        public VehicleTelemetrySnapshot(
            IgnitionState ignitionState,
            ManualGearPosition currentGear,
            float engineRpm,
            float maxRpm,
            float speedKmh,
            float throttleInput,
            float brakeInput,
            float clutchPedalPosition,
            float steeringWheelAngleDegrees,
            float fuelNormalized,
            float coolantTemperatureCelsius,
            float oilPressureBar,
            float tripKilometers,
            float odometerKilometers,
            HeadlightMode headlightMode,
            bool handbrakeEngaged,
            bool absActive)
        {
            IgnitionState = ignitionState;
            CurrentGear = currentGear;
            EngineRpm = engineRpm;
            MaxRpm = maxRpm;
            SpeedKmh = speedKmh;
            ThrottleInput = throttleInput;
            BrakeInput = brakeInput;
            ClutchPedalPosition = clutchPedalPosition;
            SteeringWheelAngleDegrees = steeringWheelAngleDegrees;
            FuelNormalized = fuelNormalized;
            CoolantTemperatureCelsius = coolantTemperatureCelsius;
            OilPressureBar = oilPressureBar;
            TripKilometers = tripKilometers;
            OdometerKilometers = odometerKilometers;
            HeadlightMode = headlightMode;
            HandbrakeEngaged = handbrakeEngaged;
            AbsActive = absActive;
        }
    }
}
