// DXR Cockpit Simulator — Phase 1 Right-Hand-Drive Steering Wheel Visual Component
// Clean rotation pivot around local Z axis ready for Phase 2 steering input binding (zero physics in Phase 1).

using UnityEngine;
using DXR.Core;

namespace DXR.Cockpit
{
    /// <summary>
    /// Controls visual rotation of the original DXR right-hand-drive steering wheel.
    /// Zero manufacturer emblems; clean unbranded central hub.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SteeringWheelVisual : MonoBehaviour, ISteeringWheelVisual
    {
        [Header("Steering Hierarchy")]
        [SerializeField] private Transform _steeringColumnPivot;
        [SerializeField] private Transform _steeringWheelPivot;
        [SerializeField] private Transform _centralHub;

        [Header("Visual Kinematics (Prepared for Phase 2)")]
        [SerializeField] private float _maxLockDegreesPerSide = 450f; // 900 deg lock-to-lock
        [SerializeField] private float _currentVisualAngleDegrees;

        public Transform SteeringColumnPivot => _steeringColumnPivot;
        public Transform SteeringPivot => _steeringWheelPivot;
        public Transform CentralHub => _centralHub;
        public float MaxLockDegreesPerSide => _maxLockDegreesPerSide;
        public float CurrentVisualAngleDegrees => _currentVisualAngleDegrees;

        /// <summary>
        /// Assigns steering column, wheel pivot, and unbranded center hub transforms.
        /// </summary>
        public void Initialize(Transform columnPivot, Transform wheelPivot, Transform centralHub)
        {
            _steeringColumnPivot = columnPivot;
            _steeringWheelPivot = wheelPivot;
            _centralHub = centralHub;
            SetVisualAngleDegrees(0f);
        }

        /// <summary>
        /// Rotates the steering wheel mesh around its calibrated local Z axis without affecting column rake.
        /// </summary>
        public void SetVisualAngleDegrees(float wheelAngleDegrees)
        {
            _currentVisualAngleDegrees = Mathf.Clamp(wheelAngleDegrees, -_maxLockDegreesPerSide, _maxLockDegreesPerSide);
            if (_steeringWheelPivot != null)
            {
                // Positive angle turns clockwise (right) from the driver's perspective.
                _steeringWheelPivot.localRotation = Quaternion.Euler(0f, 0f, -_currentVisualAngleDegrees);
            }
        }
    }
}
