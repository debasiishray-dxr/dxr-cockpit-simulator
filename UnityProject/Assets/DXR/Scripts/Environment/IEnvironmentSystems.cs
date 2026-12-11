// DXR Cockpit Simulator — Phase 0 Environment, Day/Night & Weather Architectural Contracts

using System;
using DXR.Core;

namespace DXR.Environment
{
    public readonly struct EnvironmentStateSnapshot
    {
        public readonly float TimeOfDayHours;
        public readonly TimeOfDayPhase Phase;
        public readonly WeatherCondition Weather;
        public readonly float RoadWetness;
        public readonly float VisibilityMeters;
        public readonly float AmbientLuminance;

        public EnvironmentStateSnapshot(
            float timeOfDayHours,
            TimeOfDayPhase phase,
            WeatherCondition weather,
            float roadWetness,
            float visibilityMeters,
            float ambientLuminance)
        {
            TimeOfDayHours = timeOfDayHours;
            Phase = phase;
            Weather = weather;
            RoadWetness = roadWetness;
            VisibilityMeters = visibilityMeters;
            AmbientLuminance = ambientLuminance;
        }
    }

    public interface ITimeOfDayController
    {
        float CurrentHour24 { get; }
        TimeOfDayPhase CurrentPhase { get; }
        bool RecommendsAutoHeadlights { get; }
        void SetTimeOfDay(float hour24);
    }

    public interface IWeatherController
    {
        WeatherCondition ActiveWeather { get; }
        float RainIntensity { get; }
        float RoadWetness { get; }
        float FogDensity { get; }
        event Action<EnvironmentStateSnapshot> OnEnvironmentChanged;
        void TransitionToWeather(WeatherCondition targetWeather, float durationSeconds);
    }

    public interface IWorldStreamingService
    {
        RoadBiomeType ActiveBiome { get; }
        void UpdateStreamingAnchor(float worldZPosition);
    }
}
