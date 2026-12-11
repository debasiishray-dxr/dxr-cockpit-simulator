// DXR Cockpit Simulator — Phase 1 Root Cockpit Assembly & Integrity Validator
// Unifies Dashboard, Steering, Manual Shifter/Pedals, Seats/Doors, Driver Camera, Mirror, and Lighting.

using System.Text;
using UnityEngine;
using DXR.Core;

namespace DXR.Cockpit
{
    public readonly struct CockpitValidationReport
    {
        public readonly bool IsValid;
        public readonly int TotalTriangleCount;
        public readonly int MissingMaterialRenderers;
        public readonly string Summary;

        public CockpitValidationReport(bool isValid, int totalTriangleCount, int missingMaterialRenderers, string summary)
        {
            IsValid = isValid;
            TotalTriangleCount = totalTriangleCount;
            MissingMaterialRenderers = missingMaterialRenderers;
            Summary = summary;
        }
    }

    /// <summary>
    /// Root component for the original DXR Right-Hand-Drive 3D cockpit blockout.
    /// Phase 1 foundation only — exposes references and validation without vehicle physics.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CockpitRig : MonoBehaviour
    {
        [Header("Core Configuration Assets")]
        [SerializeField] private CockpitMaterialCatalog _materialCatalog;
        [SerializeField] private CockpitQualityConfig _qualityConfig;
        [SerializeField] private CockpitQualityTier _activeQualityTier = CockpitQualityTier.Medium;

        [Header("Structured RHD Cockpit Sub-Assemblies")]
        [SerializeField] private DashboardAssembly _dashboard;
        [SerializeField] private SteeringWheelVisual _steeringWheel;
        [SerializeField] private ManualShifterVisual _manualShifter;
        [SerializeField] private DriverCameraRig _driverCameraRig;
        [SerializeField] private RightSideMirrorRenderer _rightSideMirror;
        [SerializeField] private Transform _interiorSeatsAndDoors;
        [SerializeField] private Transform _windshieldAndGlass;
        [SerializeField] private Transform _cabinLightingRoot;

        public CockpitMaterialCatalog MaterialCatalog => _materialCatalog;
        public CockpitQualityConfig QualityConfig => _qualityConfig;
        public CockpitQualityTier ActiveQualityTier => _activeQualityTier;
        public DashboardAssembly Dashboard => _dashboard;
        public SteeringWheelVisual SteeringWheel => _steeringWheel;
        public ManualShifterVisual ManualShifter => _manualShifter;
        public DriverCameraRig DriverCameraRig => _driverCameraRig;
        public RightSideMirrorRenderer RightSideMirror => _rightSideMirror;
        public Transform InteriorSeatsAndDoors => _interiorSeatsAndDoors;
        public Transform WindshieldAndGlass => _windshieldAndGlass;
        public Transform CabinLightingRoot => _cabinLightingRoot;

        /// <summary>
        /// Binds all generated cockpit subsystems and applies the default mobile quality tier.
        /// </summary>
        public void Initialize(
            CockpitMaterialCatalog materialCatalog,
            CockpitQualityConfig qualityConfig,
            DashboardAssembly dashboard,
            SteeringWheelVisual steeringWheel,
            ManualShifterVisual manualShifter,
            DriverCameraRig driverCameraRig,
            RightSideMirrorRenderer rightSideMirror,
            Transform interiorSeatsAndDoors,
            Transform windshieldAndGlass,
            Transform cabinLightingRoot)
        {
            _materialCatalog = materialCatalog;
            _qualityConfig = qualityConfig;
            _dashboard = dashboard;
            _steeringWheel = steeringWheel;
            _manualShifter = manualShifter;
            _driverCameraRig = driverCameraRig;
            _rightSideMirror = rightSideMirror;
            _interiorSeatsAndDoors = interiorSeatsAndDoors;
            _windshieldAndGlass = windshieldAndGlass;
            _cabinLightingRoot = cabinLightingRoot;

            ApplyQualityTier(_activeQualityTier);
        }

        /// <summary>
        /// Applies Low/Medium/High Android ARM64 quality configuration across camera and mirror systems.
        /// </summary>
        public void ApplyQualityTier(CockpitQualityTier tier)
        {
            _activeQualityTier = tier;
            if (_qualityConfig == null)
            {
                _qualityConfig = CockpitQualityConfig.CreateRuntimeDefaults();
            }

            CockpitTierProfile profile = _qualityConfig.GetProfile(tier);
            if (_driverCameraRig != null)
            {
                _driverCameraRig.ApplyQualityProfile(profile);
            }
            if (_rightSideMirror != null)
            {
                _rightSideMirror.ApplyQualityTier(tier);
            }
        }

        /// <summary>
        /// Calculates the total triangle count across all cockpit MeshFilters for mobile polygon budget tracking.
        /// </summary>
        public int CalculateTriangleCount()
        {
            int totalTriangles = 0;
            MeshFilter[] filters = GetComponentsInChildren<MeshFilter>(true);
            for (int i = 0; i < filters.Length; i++)
            {
                Mesh mesh = filters[i].sharedMesh;
                if (mesh != null)
                {
                    totalTriangles += mesh.triangles.Length / 3;
                }
            }
            return totalTriangles;
        }

        /// <summary>
        /// Audits cockpit hierarchy, PBR material assignments, driver camera, and live RenderTexture mirror.
        /// </summary>
        public CockpitValidationReport ValidateIntegrity()
        {
            var sb = new StringBuilder();
            bool valid = true;

            if (_dashboard == null || !_dashboard.ValidateStructure())
            {
                valid = false;
                sb.AppendLine("FAIL: DashboardAssembly missing or incomplete.");
            }
            if (_steeringWheel == null || _steeringWheel.SteeringPivot == null)
            {
                valid = false;
                sb.AppendLine("FAIL: SteeringWheelVisual or pivot missing.");
            }
            if (_manualShifter == null || _manualShifter.LeverPivot == null || _manualShifter.GearSlotMarkers.Count < 7)
            {
                valid = false;
                sb.AppendLine("FAIL: ManualShifterVisual missing or fewer than 7 H-pattern gear slots.");
            }
            if (_manualShifter == null || _manualShifter.ClutchPedal == null || _manualShifter.BrakePedal == null || _manualShifter.AcceleratorPedal == null)
            {
                valid = false;
                sb.AppendLine("FAIL: Three-pedal RHD footwell assembly incomplete.");
            }
            if (_driverCameraRig == null || !_driverCameraRig.ValidateNoClipping())
            {
                valid = false;
                sb.AppendLine("FAIL: DriverCameraRig missing or failed anti-clipping/RHD check.");
            }
            if (_rightSideMirror == null || !_rightSideMirror.ValidateMirrorSetup())
            {
                valid = false;
                sb.AppendLine("FAIL: RightSideMirrorRenderer missing genuine Camera + RenderTexture assignment.");
            }

            int missingMatCount = 0;
            MeshRenderer[] renderers = GetComponentsInChildren<MeshRenderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i].sharedMaterial == null)
                {
                    missingMatCount++;
                }
            }
            if (missingMatCount > 0)
            {
                valid = false;
                sb.AppendLine($"FAIL: {missingMatCount} MeshRenderer(s) have no assigned material.");
            }

            int triangles = CalculateTriangleCount();
            CockpitTierProfile profile = (_qualityConfig != null ? _qualityConfig : CockpitQualityConfig.CreateRuntimeDefaults())
                .GetProfile(_activeQualityTier);
            if (triangles > profile.MaxRecommendedCockpitTriangles)
            {
                sb.AppendLine($"WARN: Triangle count ({triangles}) exceeds tier budget ({profile.MaxRecommendedCockpitTriangles}).");
            }

            if (valid)
            {
                sb.Append($"PASS: RHD Cockpit validated ({renderers.Length} renderers, {triangles} tris, mirror {_rightSideMirror.ResolutionWidth}x{_rightSideMirror.ResolutionHeight} @ {_rightSideMirror.TargetRefreshRateHz} Hz).");
            }

            return new CockpitValidationReport(valid, triangles, missingMatCount, sb.ToString());
        }
    }
}
