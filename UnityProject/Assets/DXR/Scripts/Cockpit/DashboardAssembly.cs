// DXR Cockpit Simulator — Phase 1 Dashboard & Interior Sub-Assembly Component
// Tracks dashboard cowl, gunmetal trim, panoramic infotainment housing, dual-dial cluster housing, and switch placeholders.

using System.Collections.Generic;
using UnityEngine;

namespace DXR.Cockpit
{
    /// <summary>
    /// Typed container for the 3D RHD dashboard geometry and physical switch placeholders.
    /// Ready for Phase 3 InstrumentCluster and Phase 5 DXR Smart Infotainment screen bindings.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DashboardAssembly : MonoBehaviour
    {
        [Header("Primary Dashboard Surfaces")]
        [SerializeField] private Transform _upperObsidianDash;
        [SerializeField] private Transform _gunmetalHorizontalTrim;
        [SerializeField] private Transform _infotainmentHousing;
        [SerializeField] private Transform _infotainmentDisplayGlass;
        [SerializeField] private Transform _instrumentClusterHousing;
        [SerializeField] private Transform _tachometerBezel;
        [SerializeField] private Transform _speedometerBezel;

        [Header("Functional Physical Switch Placeholders")]
        [SerializeField] private List<Transform> _physicalSwitchPlaceholders = new List<Transform>();

        public Transform UpperObsidianDash => _upperObsidianDash;
        public Transform GunmetalHorizontalTrim => _gunmetalHorizontalTrim;
        public Transform InfotainmentHousing => _infotainmentHousing;
        public Transform InfotainmentDisplayGlass => _infotainmentDisplayGlass;
        public Transform InstrumentClusterHousing => _instrumentClusterHousing;
        public Transform TachometerBezel => _tachometerBezel;
        public Transform SpeedometerBezel => _speedometerBezel;
        public IReadOnlyList<Transform> PhysicalSwitchPlaceholders => _physicalSwitchPlaceholders;

        /// <summary>
        /// Binds generated dashboard structural elements and physical switch placeholders.
        /// </summary>
        public void Initialize(
            Transform upperObsidianDash,
            Transform gunmetalHorizontalTrim,
            Transform infotainmentHousing,
            Transform infotainmentDisplayGlass,
            Transform instrumentClusterHousing,
            Transform tachometerBezel,
            Transform speedometerBezel,
            List<Transform> physicalSwitchPlaceholders)
        {
            _upperObsidianDash = upperObsidianDash;
            _gunmetalHorizontalTrim = gunmetalHorizontalTrim;
            _infotainmentHousing = infotainmentHousing;
            _infotainmentDisplayGlass = infotainmentDisplayGlass;
            _instrumentClusterHousing = instrumentClusterHousing;
            _tachometerBezel = tachometerBezel;
            _speedometerBezel = speedometerBezel;
            _physicalSwitchPlaceholders = physicalSwitchPlaceholders ?? new List<Transform>();
        }

        /// <summary>
        /// Verifies all mandatory dashboard visual structures and switch placeholders exist.
        /// </summary>
        public bool ValidateStructure()
        {
            return _upperObsidianDash != null
                && _gunmetalHorizontalTrim != null
                && _infotainmentHousing != null
                && _infotainmentDisplayGlass != null
                && _instrumentClusterHousing != null
                && _tachometerBezel != null
                && _speedometerBezel != null
                && _physicalSwitchPlaceholders != null
                && _physicalSwitchPlaceholders.Count >= 4;
        }
    }
}
