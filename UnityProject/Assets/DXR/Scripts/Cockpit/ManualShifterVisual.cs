// DXR Cockpit Simulator — Phase 1 Manual H-Pattern Shifter & 3-Pedal Footwell Visual Assembly
// Geometrically represents Reverse, Neutral, and 1st-5th gear slots + Clutch/Brake/Accelerator pedals.
// Purely visual/geometric in Phase 1 — manual transmission simulation begins in Phase 2.

using System.Collections.Generic;
using UnityEngine;
using DXR.Core;

namespace DXR.Cockpit
{
    /// <summary>
    /// Holds the center console manual H-pattern shifter geometry and RHD 3-pedal footwell references.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ManualShifterVisual : MonoBehaviour, IManualShifterVisual
    {
        [Header("Manual H-Pattern Shifter References")]
        [SerializeField] private Transform _leverPivot;
        [SerializeField] private Transform _hGatePlate;
        [SerializeField] private ManualGearPosition _displayedGearSlot = ManualGearPosition.Neutral;

        [Header("H-Gate Visual Slot Markers (R, N, 1-5)")]
        [SerializeField] private List<Transform> _gearSlotMarkers = new List<Transform>();

        [Header("RHD Three-Pedal Footwell (Left to Right: Clutch, Brake, Accelerator)")]
        [SerializeField] private Transform _clutchPedal;
        [SerializeField] private Transform _brakePedal;
        [SerializeField] private Transform _acceleratorPedal;

        public Transform LeverPivot => _leverPivot;
        public Transform HGatePlate => _hGatePlate;
        public ManualGearPosition DisplayedGearSlot => _displayedGearSlot;
        public IReadOnlyList<Transform> GearSlotMarkers => _gearSlotMarkers;
        public Transform ClutchPedal => _clutchPedal;
        public Transform BrakePedal => _brakePedal;
        public Transform AcceleratorPedal => _acceleratorPedal;

        /// <summary>
        /// Initializes H-pattern shifter pivot, geometric gear slot markers, and 3-pedal footwell transforms.
        /// </summary>
        public void Initialize(
            Transform leverPivot,
            Transform hGatePlate,
            List<Transform> gearSlotMarkers,
            Transform clutchPedal,
            Transform brakePedal,
            Transform acceleratorPedal)
        {
            _leverPivot = leverPivot;
            _hGatePlate = hGatePlate;
            _gearSlotMarkers = gearSlotMarkers ?? new List<Transform>();
            _clutchPedal = clutchPedal;
            _brakePedal = brakePedal;
            _acceleratorPedal = acceleratorPedal;
            SetDisplayedGearSlot(ManualGearPosition.Neutral);
        }

        /// <summary>
        /// Visually tilts the manual gear lever into the geometric H-pattern gate slot.
        /// </summary>
        public void SetDisplayedGearSlot(ManualGearPosition gearSlot)
        {
            _displayedGearSlot = gearSlot;
            if (_leverPivot == null)
            {
                return;
            }

            Vector2 pitchRoll = GetGateAnglesDegrees(gearSlot);
            _leverPivot.localRotation = Quaternion.Euler(pitchRoll.x, 0f, pitchRoll.y);
        }

        /// <summary>
        /// Maps each 5-speed + Reverse H-pattern position to deterministic lever pivot angles (pitch X, lateral roll Z).
        /// Gate layout:
        ///   1   3   5   (Forward)
        ///   +---N---+   (Center Neutral Rail)
        ///   2   4   R   (Rearward)
        /// </summary>
        public static Vector2 GetGateAnglesDegrees(ManualGearPosition gearSlot)
        {
            switch (gearSlot)
            {
                case ManualGearPosition.First:   return new Vector2(14f, 11f);
                case ManualGearPosition.Second:  return new Vector2(-14f, 11f);
                case ManualGearPosition.Third:   return new Vector2(14f, 0f);
                case ManualGearPosition.Fourth:  return new Vector2(-14f, 0f);
                case ManualGearPosition.Fifth:   return new Vector2(14f, -11f);
                case ManualGearPosition.Reverse: return new Vector2(-14f, -11f);
                case ManualGearPosition.Neutral:
                default:                         return Vector2.zero;
            }
        }
    }
}
