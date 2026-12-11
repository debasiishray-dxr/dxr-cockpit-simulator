# DXR Cockpit Simulator — Visual References Directory

This directory preserves the mandatory Phase 0 visual reference assets for **DXR Cockpit Simulator** (DXR Studios).

> **Strict Usage Rule:** Reference images are design and art-direction specifications ONLY. They must NEVER be displayed as flat cockpit backgrounds or substituted for real 3D geometry, PBR materials, or live Unity URP lighting.

## Reference Asset Inventory

| Reference ID | Expected Filename | Status in Phase 0 | Role |
| :--- | :--- | :--- | :--- |
| **Reference Image 1** | `ref_01_rhd_cockpit_photo.png` | **NOT ATTACHED IN PROMPT PAYLOAD** — Awaiting manual upload | Primary interior geometry, proportions, and material authenticity reference (Right-Hand-Drive premium black & cognac leather cockpit photograph). |
| **Reference Image 2** | `ref_02_dxr_cockpit_concept.png` | **PRESERVED (2.2 MB PNG)** | Overall DXR visual concept reference: panoramic infotainment + dual-dial cluster layout, brushed metal & cognac leather palette, right mirror reflection, and coastal golden-hour exterior lighting. |

## Action Required to Complete Reference Archive

Only one image attachment (`file_00000000b494820b8ae0fd50d23c9b59_9c122fe4.png`, verified as Reference Image 2) was delivered in the Phase 0 prompt attachment payload. Before Phase 1 3D cockpit modeling begins:

1. Place the original uploaded right-hand-drive cockpit photograph at:
   `Documentation/References/ref_01_rhd_cockpit_photo.png`
2. Verify it is tracked by Git LFS (`.gitattributes` already covers `*.png`).
3. Update the status table above and cross-check steering column rake, dashboard curvature, and center console geometry against `Documentation/VISUAL_REFERENCE_GUIDE.md`.
