// DXR Cockpit Simulator — Phase 0 Core Logging & Error Handling Standard
// Original DXR Studios Architecture

using System;
using UnityEngine;

namespace DXR.Core
{
    public enum DxrLogCategory
    {
        Core,
        Vehicle,
        Physics,
        Engine,
        Transmission,
        Cockpit,
        Dashboard,
        InstrumentCluster,
        Infotainment,
        Environment,
        Weather,
        Lighting,
        Input,
        Audio,
        AndroidBridge
    }

    /// <summary>
    /// Standardized structured logger for DXR Cockpit Simulator.
    /// Direct UnityEngine.Debug.Log calls are prohibited outside this utility.
    /// </summary>
    public static class DxrLogger
    {
        public static bool VerboseEnabled { get; set; } = true;

        public static void Info(DxrLogCategory category, string message)
        {
            if (!VerboseEnabled) return;
            Debug.Log($"[DXR/{category}] {message}");
        }

        public static void Warning(DxrLogCategory category, string message)
        {
            Debug.LogWarning($"[DXR/{category}] {message}");
        }

        public static void Error(DxrLogCategory category, string message, Exception exception = null)
        {
            if (exception != null)
            {
                Debug.LogError($"[DXR/{category}] {message}\n{exception}");
            }
            else
            {
                Debug.LogError($"[DXR/{category}] {message}");
            }
        }
    }

    /// <summary>
    /// Typed non-throwing result envelope used across JNI bridges, asset loaders, and file parsers.
    /// </summary>
    public readonly struct DxrResult<T>
    {
        public bool IsSuccess { get; }
        public T Value { get; }
        public string ErrorCode { get; }
        public string ErrorMessage { get; }

        private DxrResult(bool isSuccess, T value, string errorCode, string errorMessage)
        {
            IsSuccess = isSuccess;
            Value = value;
            ErrorCode = errorCode;
            ErrorMessage = errorMessage;
        }

        public static DxrResult<T> Success(T value) => new DxrResult<T>(true, value, string.Empty, string.Empty);

        public static DxrResult<T> Failure(string errorCode, string errorMessage) =>
            new DxrResult<T>(false, default, errorCode ?? "DXR_UNKNOWN", errorMessage ?? "Unknown error");
    }
}
