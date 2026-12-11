// DXR Cockpit Simulator — Phase 1 First-Person Right-Hand-Drive Driver Camera Rig
// Authentic RHD eye position, configurable FOV, anti-clipping bounds, and future head-sway hook.

using UnityEngine;
using DXR.Core;

namespace DXR.Cockpit
{
    /// <summary>
    /// Manages the first-person right-hand-drive driver camera inside the 3D DXR cockpit.
    /// Does NOT implement vehicle physics; exposes a clean dynamic offset hook for Phase 2+.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DriverCameraRig : MonoBehaviour, IDriverCameraRig
    {
        [Header("Camera References")]
        [SerializeField] private Camera _driverCamera;
        [SerializeField] private Transform _cameraMount;

        [Header("Baseline RHD Eye-Point (Meters, Cabin Space)")]
        [SerializeField] private Vector3 _baseLocalPosition = new Vector3(0.36f, 1.13f, -0.14f);
        [SerializeField] private Vector3 _baseLocalEulerAngles = new Vector3(4.5f, -3.5f, 0f);
        [SerializeField, Range(45f, 75f)] private float _fieldOfView = 58f;

        [Header("Anti-Clipping & Safe Seat Adjustment Bounds")]
        [SerializeField] private float _nearClipPlane = 0.06f;
        [SerializeField] private float _farClipPlane = 750f;
        [SerializeField] private Vector3 _seatOffsetMin = new Vector3(-0.06f, -0.07f, -0.10f);
        [SerializeField] private Vector3 _seatOffsetMax = new Vector3(0.06f, 0.07f, 0.12f);
        [SerializeField] private Vector3 _rotationOffsetMin = new Vector3(-12f, -35f, -5f);
        [SerializeField] private Vector3 _rotationOffsetMax = new Vector3(14f, 35f, 5f);
        [SerializeField] private float _minimumClearanceRadiusMeters = 0.05f;

        [Header("Future Dynamic Head Motion Clamp (Phase 2+)")]
        [SerializeField] private float _maxDynamicPosOffset = 0.035f;
        [SerializeField] private float _maxDynamicRotOffset = 4.0f;

        private Vector3 _seatPositionOffset;
        private Vector3 _seatRotationOffset;
        private Vector3 _dynamicPositionOffset;
        private Vector3 _dynamicRotationOffset;
        private bool _poseDirty = true;

        public Camera DriverCamera => _driverCamera;
        public float FieldOfView => _fieldOfView;
        public float NearClipPlane => _nearClipPlane;
        public Vector3 BaseLocalPosition => _baseLocalPosition;
        public Vector3 SeatOffsetMin => _seatOffsetMin;
        public Vector3 SeatOffsetMax => _seatOffsetMax;

        public DriverCameraPose CurrentPose
        {
            get
            {
                Vector3 pos = _baseLocalPosition + _seatPositionOffset + _dynamicPositionOffset;
                Vector3 rot = _baseLocalEulerAngles + _seatRotationOffset + _dynamicRotationOffset;
                return new DriverCameraPose(pos, rot, _fieldOfView);
            }
        }

        /// <summary>
        /// Initializes camera references and applies calibrated RHD framing.
        /// </summary>
        public void Initialize(Camera driverCamera, Transform cameraMount)
        {
            _driverCamera = driverCamera;
            _cameraMount = cameraMount != null ? cameraMount : transform;
            ApplyCameraParametersImmediate();
            DxrLogger.Info(DxrLogCategory.Cockpit,
                $"DriverCameraRig initialized at RHD eye-point {_baseLocalPosition}, FOV {_fieldOfView:F1} deg.");
        }

        private void Awake()
        {
            if (_cameraMount == null)
            {
                _cameraMount = transform;
            }
            if (_driverCamera == null)
            {
                _driverCamera = GetComponentInChildren<Camera>();
            }
            ApplyCameraParametersImmediate();
        }

        private void LateUpdate()
        {
            if (_poseDirty)
            {
                ApplyPoseOnly();
                _poseDirty = false;
            }
        }

        /// <summary>
        /// Sets vertical FOV clamped to safe cockpit proportions [45, 75] degrees.
        /// </summary>
        public void SetFieldOfView(float verticalFovDegrees)
        {
            float clamped = Mathf.Clamp(verticalFovDegrees, 45f, 75f);
            if (!Mathf.Approximately(_fieldOfView, clamped))
            {
                _fieldOfView = clamped;
                if (_driverCamera != null)
                {
                    _driverCamera.fieldOfView = _fieldOfView;
                }
            }
        }

        /// <summary>
        /// Applies user seat height/fore-aft/look adjustment clamped within anti-clipping cabin limits.
        /// </summary>
        public void SetSeatAdjustment(Vector3 localPositionOffset, Vector3 localRotationOffsetDegrees)
        {
            _seatPositionOffset = new Vector3(
                Mathf.Clamp(localPositionOffset.x, _seatOffsetMin.x, _seatOffsetMax.x),
                Mathf.Clamp(localPositionOffset.y, _seatOffsetMin.y, _seatOffsetMax.y),
                Mathf.Clamp(localPositionOffset.z, _seatOffsetMin.z, _seatOffsetMax.z));

            _seatRotationOffset = new Vector3(
                Mathf.Clamp(localRotationOffsetDegrees.x, _rotationOffsetMin.x, _rotationOffsetMax.x),
                Mathf.Clamp(localRotationOffsetDegrees.y, _rotationOffsetMin.y, _rotationOffsetMax.y),
                Mathf.Clamp(localRotationOffsetDegrees.z, _rotationOffsetMin.z, _rotationOffsetMax.z));

            _poseDirty = true;
            ApplyPoseOnly();
        }

        /// <summary>
        /// Resets seat calibration back to the factory RHD driver eye point.
        /// </summary>
        public void ResetSeatAdjustment()
        {
            _seatPositionOffset = Vector3.zero;
            _seatRotationOffset = Vector3.zero;
            _poseDirty = true;
            ApplyPoseOnly();
        }

        /// <summary>
        /// Hook for Phase 2+ subtle G-force head sway or road vibration without per-frame allocation.
        /// </summary>
        public void SetDynamicOffset(Vector3 additiveLocalPosition, Vector3 additiveLocalEulerDegrees)
        {
            _dynamicPositionOffset = Vector3.ClampMagnitude(additiveLocalPosition, _maxDynamicPosOffset);
            _dynamicRotationOffset = new Vector3(
                Mathf.Clamp(additiveLocalEulerDegrees.x, -_maxDynamicRotOffset, _maxDynamicRotOffset),
                Mathf.Clamp(additiveLocalEulerDegrees.y, -_maxDynamicRotOffset, _maxDynamicRotOffset),
                Mathf.Clamp(additiveLocalEulerDegrees.z, -_maxDynamicRotOffset, _maxDynamicRotOffset));
            _poseDirty = true;
        }

        /// <summary>
        /// Applies mobile quality tier clip distance without altering FOV or RHD framing.
        /// </summary>
        public void ApplyQualityProfile(in CockpitTierProfile profile)
        {
            _farClipPlane = Mathf.Max(200f, profile.DriverCameraFarClipMeters);
            if (_driverCamera != null)
            {
                _driverCamera.farClipPlane = _farClipPlane;
            }
        }

        /// <summary>
        /// Verifies the driver eye-point has valid RHD placement, safe near clip plane, and no collider overlap.
        /// </summary>
        public bool ValidateNoClipping()
        {
            if (_driverCamera == null)
            {
                return false;
            }

            bool validRhdSide = _baseLocalPosition.x > 0.20f;
            bool validNearClip = _driverCamera.nearClipPlane >= 0.04f && _driverCamera.nearClipPlane <= 0.12f;
            bool validFov = _driverCamera.fieldOfView >= 45f && _driverCamera.fieldOfView <= 75f;

            if (!validRhdSide || !validNearClip || !validFov)
            {
                return false;
            }

            // Ensure no cockpit collider intersects the driver's eye clearance sphere.
            Collider[] overlaps = Physics.OverlapSphere(_driverCamera.transform.position, _minimumClearanceRadiusMeters);
            return overlaps == null || overlaps.Length == 0;
        }

        private void ApplyCameraParametersImmediate()
        {
            ApplyPoseOnly();
            if (_driverCamera != null)
            {
                _driverCamera.fieldOfView = _fieldOfView;
                _driverCamera.nearClipPlane = _nearClipPlane;
                _driverCamera.farClipPlane = _farClipPlane;
                _driverCamera.allowHDR = true;
                _driverCamera.allowMSAA = true;
                _driverCamera.depth = 0f;
            }
        }

        private void ApplyPoseOnly()
        {
            if (_cameraMount == null) return;
            DriverCameraPose pose = CurrentPose;
            _cameraMount.localPosition = pose.LocalPosition;
            _cameraMount.localEulerAngles = pose.LocalEulerAngles;
        }
    }
}
